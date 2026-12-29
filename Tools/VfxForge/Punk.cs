using ForgeCore;
using static VfxForge.Draw;

namespace VfxForge;

/// <summary>
/// Punk Rat and the dirty tricks Funky learns from him: ripped paper, stencils and scrap. Strokes have saw-tooth edges and lie on each other like torn posters (Rip), bursts are
/// crooked stars (Star), and nothing fades: it is torn up and the shreds drift apart (Tatter). Whatever flies is junk: nuts, cans, safety pins, studs, bricks (Junk).
/// His own effects are Riot Purple, Toxic and Ash. Funky's add magenta. Danger red is never used, the game keeps it for warnings. Offsets in the comments are pixels from the pivot, y up.
/// </summary>
public static class Punk
{
    static readonly Rgba Coal = Rgba.Hex("1A1A20"), Asphalt = Rgba.Hex("2B2B34"), Iron = Rgba.Hex("3D3D46"), Slate = Rgba.Hex("5C5C6A"), Fur = Rgba.Hex("7E7E8F"), Ash = Rgba.Hex("C7C7D1"), Paper = Rgba.Hex("F4F0FA"),
        Mohawk = Rgba.Hex("FF2E7A"), Riot = Rgba.Hex("A020F0"), Lilac = Rgba.Hex("CF85FF"), Bruise = Rgba.Hex("4E1380"), Toxic = Rgba.Hex("00FF7A"), Sludge = Rgba.Hex("0B9A55"), Bog = Rgba.Hex("0A4A35"), Straw = Rgba.Hex("F0E68C"), Rust = Rgba.Hex("B5532A"), Skin = Rgba.Hex("D98AA0");
    /// <summary>Torn layers from the bottom sheet to the bright core.</summary>
    static readonly Rgba[] Mine = [Magenta, Riot, Lilac, Paper], MineGreen = [Magenta, Sludge, Toxic, Paper], His = [Bruise, Riot, Lilac, Paper], HisGreen = [Bog, Sludge, Toxic, Paper], Hot = [Lilac, Paper, Paper, Paper];

    public static IEnumerable<Effect> All()
    {
        // His stamp: the rat of icon_punk over a circled A, sprayed on the air in front of you. It lands as a blot, dries, runs, and is ripped off. Size, beat and place as mark_mc_bamboo.
        yield return Effect.Make("mark_punk_rat", 88, 88, 6, 12, (c, i, _) =>
        {
            double k = new[] { 1.07, 1.02, 1, 1, 1, 1 }[i], deg = new[] { -10, -5, -4, -4, -4, -4 }[i]; Pt m = new(44, 44); var a = new PixelCanvas(88, 88);
            CircledA(a, m, 30 * k, 5.4 * k, deg, i == 0 ? Lilac : Riot, 3, i == 0 ? Paper : Lilac, 1.2);
            if (i > 0) foreach (int q in new[] { 0, 2, 3, 5 }) { Pt p = m + new Pt(29, 0).Rotate(24 + q * 26); double len = Math.Min(3 + Hash(q, 11) * 8, i * (1.5 + Hash(q, 12) * 4)); a.Limb(p, p + new Pt(0, len), 1.8, 1.1, Riot); a.Ellipse(p + new Pt(0, len), 1.7, 2, Riot); }
            Mist(a, m, 28, 40, i == 0 ? 70 : 44, i == 0 ? Lilac : Riot, 13); a.Outline(Coal, true); if (i is > 0 and < 5) a.Outline(Bruise);
            var h = new PixelCanvas(88, 88); Head(h, m + new Pt(1, 0), (i == 0 ? 56 : 52) * (i == 1 ? 1.04 : 1), deg, false); if (i == 0) h = h.Silhouette(Paper); h.Outline(Coal, true); h.Outline(i == 0 ? Lilac : Paper, true); h.Outline(Coal); a.Blit(h, 0, 0);
            if (i == 5) Tatter(a, .34, 14, 13, m, 3); c.Blit(a, 0, 0);
        }).With(reducedStart: 1);

        // Contact: a crooked ripped star. 46 px to each side.
        yield return Effect.Make("hit_punk", 120, 120, 7, 24, (c, i, t) =>
        {
            Pt m = new(60, 60); var a = new PixelCanvas(120, 120); double r = new[] { 40, 48, 50, 50, 50, 50, 50 }[i];
            Star(a, m, r, 11, .5, 21, i == 0 ? Lilac : Magenta); Star(a, m, r * .86, 11, .5, 21, i == 0 ? Paper : Riot); if (i > 0) Star(a, m, r * .62, 9, .55, 23, Toxic); if (i < 3) Star(a, m, r * (.5 - i * .08), 7, .5, 25, Paper);
            JagHole(a, m, new[] { 0, 0, 13, 23, 30, 34, 37 }[i], 26); Tatter(a, Math.Max(0, i - 2) * .17 - (i == 3 ? .08 : 0), 27, 12, m, i * 1.6); Print(c, a, i == 0 ? Riot : Bruise, i < 4 ? 2 : 1);
            if (i > 0) Throw(c, m, t, 11, 28, 26, 28, 14);
        }).With(unscaled: true, reducedStart: 2);

        // Cheap Shot, the dirt: a cone of grit into the face, x 0..77. Pivot left center.
        yield return Effect.Make("dirt_kick", 104, 88, 7, 26, (c, i, t) =>
        {
            Pt o = new(8, 48); double go = .8 + Out(t) * .2;
            foreach (int k in new[] { 0, 6, 1, 5, 2, 4, 3 }) // clods in the shape they were scraped off in
            {
                double g = (k - 3) * 11.5 - 5, len = (k == 3 ? 74 : k % 2 == 0 ? 66 : 54) * go; var a = new PixelCanvas(104, 88); Pt At(double q) => o + new Pt(len * q, 0).Rotate(g) + new Pt(0, q * q * t * 9);
                Rip(a, At, new[] { 0, .06, .3, .5, .66, .78, .88 }[i], 1, q => (1.2 + 6.2 * Math.Pow(q, .8)) * Math.Min(1, (1 - q) * 4 + .15) * (1 - i * .08), i == 0 ? [Ash, Paper] : k % 2 == 0 ? [Iron, Slate, Fur] : [Slate, Fur, Ash], 31 + k * 3, 6); Tatter(a, Math.Max(0, i - 1) * .13, 33 + k, 7, o, i * 1.2); Print(c, a, i < 3 ? Magenta : Coal, 1);
            }
            for (int k = 0; k < 17; k++) // the grains that sting: streaks out of the shoe
            {
                double end = .5 + Hash(k, 34) * .5; if (t > end) continue; double g = -38 + k * 4.2 + (Hash(k, 35) - .5) * 6, r = (30 + Hash(k, 36) * 40) * go, l = (13 - Hash(k, 37) * 6) * (1 - t); Pt u = new Pt(1, 0).Rotate(g), p = o + u * r + new Pt(0, t * t * 9);
                c.Limb(p - u * l, p, 1.4, 2.4, Coal); c.Limb(p - u * l, p, .6, 1.4, k % 4 == 0 ? Toxic : k % 4 == 1 ? Lilac : k % 4 == 2 ? Straw : Paper);
            }
        }, pivotX: 8, pivotY: 40).With(reducedStart: 1);

        // Cheap Shot, the knife from behind his back: a needle, and a star of thin rays swept back from its point. 45 to each side.
        yield return Effect.Make("sneak_stab", 112, 96, 6, 28, (c, i, _) => Stab(c, new(98, 48), 88, i, Mine, Magenta, 41)).With(reducedStart: 1);

        // Gnaw: scratches crossing each other faster than you can count, and two rows of teeth snapping. 42 to each side, open in the middle. Loops.
        yield return Effect.Make("gnaw_flurry", 104, 96, 6, 24, (c, i, _) => Flurry(c, new(52, 48), 41, 34, i, Mine, MineGreen, true, 51)).With(loop: true);

        // Dumpster Dive, the spin: a flat ragged saw blade, 122 wide, with junk caught in it. The middle stays open. Loops (a third of a turn).
        yield return Effect.Make("dive_whirl", 144, 72, 6, 22, (c, i, _) =>
        {
            Whirl(c, new(72, 36), 58, 19, 3, i * 20, 10, [Mine, MineGreen, Mine], 61);
            for (int k = 0; k < 6; k++) { double g = (k * 60 + i * 20 + 14) * Math.PI / 180; Pt p = new(72 + Math.Cos(g) * 60, 36 + Math.Sin(g) * 24); if (Math.Sin(g) > -.4) Junk(c, k % 2 == 0 ? 0 : 3, p, k * 50 + i * 60, 4.4); }
        }).With(loop: true);

        // Dumpster Dive, the landing: he comes down in scrap. 64 to each side, 84 up. Pivot on the floor.
        yield return Effect.Make("dive_crash", 176, 120, 10, 22, (c, i, t) =>
        {
            Pt m = new(88, 106); Dust(c, m, 60, i, t, 20, 71); Crown(c, m, 56, new[] { 60, 82, 84, 76, 62, 46, 30, 0, 0, 0 }[i], 11, i, Mine, null, 73); Heap(c, m, 58, i, 10, 11, 74, i == 0); FloorRip(c, m, 62, i, 10, Toxic, 75);
            if (i > 0) Fountain(c, m, t, 13, 58, 78, 77);
        }, pivotY: 14).With(reducedStart: 1);

        // Street Riot: the air torn open behind a dash, 160 long. a runs low and flat, b higher and bent upwards; 8 px below and above the pivot.
        yield return Effect.Make("riot_dash_a", 184, 72, 8, 26, (c, i, _) => Dash(c, q => new(10 + q * 160, 46 - Math.Sin(q * 3.14) * 3), i, 12, Mine, MineGreen, 81)).With(reducedStart: 1);
        yield return Effect.Make("riot_dash_b", 184, 72, 8, 26, (c, i, _) => Dash(c, q => new(10 + q * 160, 36 - Math.Sin(q * 3.14) * 13 + q * 3), i, 12, MineGreen, Mine, 91)).With(reducedStart: 1);

        // The dizzy spin: a scribble going round and round him, stars in it. 54 to each side.
        yield return Effect.Make("riot_spin", 128, 112, 8, 24, (c, i, t) =>
        {
            Pt m = new(64, 56); double[] from = [0, 0, .12, .3, .48, .64, .78, .88]; var a = new PixelCanvas(128, 112);
            Pt At(double q) { double g = -200 + q * 940, r = 26 + q * 28 + Math.Sin(q * 31) * 3; return m + new Pt(Math.Cos(g * Math.PI / 180) * r, Math.Sin(g * Math.PI / 180) * r * .8 + (q - .5) * 6); }
            foreach (int layer in new[] { 0, 1 }) { double w = layer == 0 ? 3.6 : 2.2, to = i == 0 ? .8 : 1; for (double q = from[i]; q < to; q += .0022) { double z = w * (.6 + .5 * Math.Abs(Math.Sin(q * 23))) * (1 - i * .06); a.Ellipse(At(q) + (layer == 0 ? new Pt(1.5, 2) : default), z, z, i == 0 ? layer == 0 ? Riot : Paper : layer == 0 ? Magenta : (int)(q * 9) % 3 == 0 ? Toxic : (int)(q * 9) % 3 == 1 ? Lilac : Riot); } }
            Tatter(a, Math.Max(0, i - 3) * .15, 101, 10, m, i); a.Outline(Coal, true); c.Blit(a, 0, 0);
            if (i is > 0 and < 7) for (int k = 0; k < 5; k++) { double g = (k * 72 + i * 26) * Math.PI / 180; ComicStar(c, m + new Pt(Math.Cos(g) * 46, Math.Sin(g) * 40), 8.5 - i * .7, k * 30 + i * 25, k % 2 == 0 ? Straw : Paper); }
        }).With(reducedStart: 1);

        // The headbutt: a star with a thick ring slammed out of it. 48 to each side.
        yield return Effect.Make("riot_butt", 136, 136, 9, 24, (c, i, t) =>
        {
            Pt m = new(68, 68); double r = new[] { 38, 43, 46, 48, 49, 49, 50, 50, 50 }[i], w = new[] { 12, 12, 10, 8.5, 7, 6, 5, 4, 3 }[i]; var a = new PixelCanvas(136, 136);
            JagRing(a, m, r, w, i == 0 ? Paper : Toxic, 111); if (i > 0) JagRing(a, m, r - w * .5, w * .4, Paper, 112); Tatter(a, Math.Max(0, i - 3) * .15, 113, 11, m, i * .8); Print(c, a, i == 0 ? Riot : Magenta, 2);
            if (i < 6) { var s = new PixelCanvas(136, 136); double z = new[] { 48, 38, 32, 29, 27, 26 }[i]; Star(s, m, z, 9, .42, 115, i == 0 ? Paper : Riot); if (i < 4) Star(s, m, z * .68, 9, .42, 115, i < 2 ? Paper : Lilac); JagHole(s, m, Math.Max(0, i - 1) * 6, 116); Tatter(s, Math.Max(0, i - 2) * .2, 117, 10, m, i); Print(c, s, i == 0 ? Riot : Magenta, 2); }
            if (i is > 0 and < 8) for (int k = 0; k < 6; k++) ComicStar(c, m + new Pt(34 + Out(t) * 18, 0).Rotate(k * 60 + 15) + new Pt(0, t * t * 14), 8 - t * 5, k * 40 + t * 200, k % 2 == 0 ? Straw : Paper);
        }).With(unscaled: true, reducedStart: 1);

        // Anarchy: his own straw hat, flat on its edge like the rat's lid, a lit cracker stuck on it. 45 wide. Loops (half a turn).
        yield return Effect.Make("hat_fuse", 64, 56, 4, 18, (c, i, _) => HatFuse(c, i)).With(loop: true);

        // Anarchy goes off. 112 to each side, 128 up, all of it on the first frame. A green blast ripped open from the inside, purple behind it, a street's worth of junk in the air. Pivot on the floor.
        yield return Effect.Make("hat_blast", 272, 168, 13, 22, (c, i, t) => Blast(c, i, t), pivotY: 16).With(reducedStart: 2);

        // Scurry: a low blur behind him, x -96..0. Pivot right center.
        yield return Effect.Make("scurry_blur", 112, 48, 7, 28, (c, i, _) =>
        {
            double[] from = [0, 0, .16, .36, .55, .7, .84]; var cols = new[] { Mine, MineGreen, Mine, Mine, MineGreen };
            for (int k = 0; k < 5; k++)
            {
                double y = 10 + k * 7, len = new[] { 58, 78, 96, 84, 62 }[k], w = new[] { 2.6, 3.8, 5.6, 4.2, 2.8 }[k] * (1 - i * .09); var a = new PixelCanvas(112, 48); Pt At(double q) => new(108 - Math.Abs(k - 2) * 7 - len * (1 - q), y + Math.Sin(q * 5 + k + i * .9) * 1.6);
                Rip(a, At, from[i], 1 - Math.Max(0, i - 3) * .12, q => w * Math.Pow(q, .7) * Math.Min(1, (1 - q) * 5), i == 0 ? Hot : cols[k], 121 + k + i * 7, 6); Tatter(a, Math.Max(0, i - 3) * .2, 122 + k, 9, new(150, 24), i); Print(c, a, i == 0 ? Riot : Bruise, 1);
            }
            if (i is > 0 and < 6) for (int k = 0; k < 5; k++) Speck(c, new(92 - k * 17 - i * 5, 42 - Math.Sin(Math.Min(3.1, i * .6 + k * .3)) * (5 + k * 2)), k % 2 == 0 ? Toxic : Ash, 2);
        }, pivotX: 104, pivotY: 24).With(reducedStart: 1);

        // A charge of Scurry is back: a tiny spark. 11 to each side.
        yield return Effect.Make("scurry_ready", 32, 32, 6, 24, (c, i, t) =>
        {
            Pt m = new(16, 16); var a = new PixelCanvas(32, 32); if (i < 4) { Star(a, m, new[] { 9, 12, 11, 8 }[i], 4, .3, 131, i == 0 ? Paper : Toxic, 0); Star(a, m, new[] { 5, 8, 6, 3 }[i], 4, .3, 131, Paper, 0); JagHole(a, m, i == 3 ? 4 : 0, 132); }
            a.Outline(i < 2 ? Riot : Coal); a.Outline(Coal); c.Blit(a, 0, 0); if (i > 1) for (int k = 0; k < 4; k++) Speck(c, m + new Pt(8 + i * 1.4, 0).Rotate(k * 90 + 45), k % 2 == 0 ? Toxic : Magenta, i > 4 ? 1 : 2);
        });

        // Cheap Shot took a flask: it is yanked up and away to the right (towards him) on a scribbled trail. 64 long.
        yield return Effect.Make("flask_stolen", 136, 120, 9, 20, (c, i, _) =>
        {
            double[] at = [0, .22, .46, .66, .8, .9, .96, 1, 1]; Pt At(double q) => new(68 + q * 48 + Math.Sin(q * 13) * 5 * (1 - q), 60 - q * 38 + Math.Cos(q * 13) * 8 * Math.Sin(q * 3.14)); double head = at[i];
            if (i < 4) { var s = new PixelCanvas(136, 120); Star(s, At(0), 17 - i, 8, .45, 141, i == 0 ? Paper : Riot); if (i > 0) Star(s, At(0), 11, 8, .45, 141, Lilac); JagHole(s, At(0), i * 5, 142); Print(c, s, Bruise, 1); }
            Scrawl(c, At, Math.Max(0, head - .75 + i * .02), head, 2.2, Riot, Lilac, i < 6 ? 0 : (i - 5) * .24, 143); if (i < 8) Flask(c, At(head), -20 + i * 34, i < 6 ? 1.5 : 1.5 - (i - 5) * .35, Orange, Gold, i == 0);
            if (i is > 4 and < 9) for (int k = 0; k < 3; k++) { Pt u = new Pt(1, 0).Rotate(-100 + k * 48); c.Limb(At(1) + u * 13, At(1) + u * (19 - (i - 5) * 1.5), 1.7, 1.7, Coal); c.Limb(At(1) + u * 13, At(1) + u * (19 - (i - 5) * 1.5), .8, .8, Ash); }
        });

        // And it comes back: from the upper right home to Funky, straw and green. The trail points at him. 64 long.
        yield return Effect.Make("flask_back", 128, 112, 10, 22, (c, i, t) =>
        {
            double[] at = [.1, .34, .6, .84, 1, 1, 1, 1, 1, 1]; Pt At(double q) => new(110 - q * 46, 18 + q * 38 - Math.Sin(q * 3.14) * 9); double head = at[i]; Pt home = At(1);
            if (i >= 4) { var r = new PixelCanvas(128, 112); double z = new[] { 16, 21, 24, 25, 26, 26 }[i - 4]; Star(r, home, z, 10, .62, 151, i == 4 ? Paper : Toxic); if (i > 4) Star(r, home, z * .84, 10, .62, 151, Straw); JagHole(r, home, i == 4 ? 0 : z * .5 + (i - 5) * 2, 152); Tatter(r, Math.Max(0, i - 6) * .24, 153, 9, home, i - 5); Print(c, r, Sludge, 1); }
            if (i < 8) { var a = new PixelCanvas(128, 112); Rip(a, At, Math.Max(0, head - .75 + Math.Max(0, i - 4) * .2), head, q => .8 + q * 4.6, [Sludge, Toxic, Straw, Paper], 154 + i, 5); Print(c, a, Bog, 1); }
            if (i < 8) Flask(c, home + (At(head) - home), 200 - Math.Min(4, i) * 50, 1.6, Orange, Gold, i == 4); if (i > 4) for (int k = 0; k < 6; k++) Speck(c, home + new Pt(22 + (i - 4) * 3, 0).Rotate(k * 60 + 20), k % 2 == 0 ? Straw : Toxic, i > 7 ? 1 : 2);
        }).With(reducedStart: 0);

        // The lid hits a wall: sparks out of a bent ring. 26 to each side.
        yield return Effect.Make("lid_clang", 80, 80, 6, 26, (c, i, t) =>
        {
            Pt m = new(40, 40); var a = new PixelCanvas(80, 80); Star(a, m, new[] { 24, 28, 28, 28, 28, 28 }[i], 10, .36, 161, i == 0 ? Paper : Riot); if (i is > 0 and < 4) Star(a, m, 21, 10, .36, 161, Paper); JagHole(a, m, new[] { 0, 4, 11, 16, 19, 22 }[i], 162); Tatter(a, Math.Max(0, i - 2) * .22, 163, 8, m, i); Print(c, a, i == 0 ? Riot : Bruise, 1);
            if (i > 0) for (int k = 0; k < 9; k++) { double end = .55 + Hash(k, 164) * .45; if (t > end) continue; double g = k * 40 + Hash(k, 165) * 20; Pt u = new Pt(1, 0).Rotate(g), p = m + u * (14 + Out(t) * 18) + new Pt(0, t * t * 8); c.Limb(p - u * (7 * (1 - t)), p, 1.8, 1.8, Coal); c.Limb(p - u * (7 * (1 - t)), p, .7, .9, k % 3 == 0 ? Toxic : Ash); }
        }).With(unscaled: true, reducedStart: 1);

        // A bin throws up: trash in a fan. 48 to each side, 92 up. Pivot on the floor.
        yield return Effect.Make("bin_burst", 128, 120, 10, 22, (c, i, t) =>
        {
            Pt m = new(64, 106); Crown(c, m, 40, new[] { 62, 80, 76, 62, 44, 26, 0, 0, 0, 0 }[i], 7, i, His, null, 171); Dust(c, m, 42, i, t, 14, 172); Fountain(c, m + new Pt(0, -22), t, 17, 48, 72, 173);
        }, pivotY: 14).With(reducedStart: 1);

        // The last bin takes the street with it: 144 px to each side, all of it on the first frame. The bin itself goes up through the middle, its lid ahead of it. Pivot on the floor.
        yield return Effect.Make("bin_blowout", 304, 240, 15, 20, (c, i, t) => Blowout(c, i, t), pivotY: 18).With(reducedStart: 2);

        // Got him: a comic smack, stars flying off. 48 to each side.
        yield return Effect.Make("caught_burst", 144, 144, 10, 22, (c, i, t) =>
        {
            Pt m = new(72, 72); double r = new[] { 40, 50, 48, 49, 50, 50, 50, 50, 50, 50 }[i]; var a = new PixelCanvas(144, 144); Star(a, m, r, 13, .68, 181, i == 0 ? Lilac : Riot); Star(a, m, r * .88, 13, .68, 181, i == 0 ? Paper : Toxic); if (i > 0) Star(a, m, r * .7, 13, .68, 181, Paper);
            if (i is > 0 and < 4) for (int y = 0; y < 144; y++) for (int x = 0; x < 144; x++) if (a.Get(x, y) == Paper && Mod(x + y, 6) < 3 && Mod(x - y, 6) < 3) a.Set(x, y, Ash); // the dots of a cheap print
            JagHole(a, m, new[] { 0, 0, 18, 27, 33, 37, 40, 42, 44, 45 }[i], 182); Tatter(a, Math.Max(0, i - 4) * .18, 183, 12, m, (i - 3) * 1.2); Print(c, a, i == 0 ? Riot : Bruise, i < 5 ? 3 : 2);
            if (i > 0) for (int k = 0; k < 8; k++) { if (t > .65 + Hash(k, 184) * .35) continue; ComicStar(c, m + new Pt(26 + Out(t) * 32, 0).Rotate(k * 45 + 10) + new Pt(0, t * t * 16), (k % 2 == 0 ? 10 : 7) * (1 - t * .6), k * 33 + t * 260, k % 3 == 0 ? Toxic : k % 3 == 1 ? Straw : Paper); }
        }).With(unscaled: true, reducedStart: 1);

        // His cut with the notched sword: a saw-toothed crescent, 54 to each side.
        yield return Effect.Make("rat_slash", 144, 128, 8, 26, (c, i, _) =>
        {
            Pt At(double q) { double g = (-140 + q * 192) * Math.PI / 180; return new(62 + Math.Cos(g) * 52, 64 + Math.Sin(g) * 40); }
            double[] from = [0, 0, .12, .3, .48, .62, .74, .84]; double thin = 1 - i * .09; var a = new PixelCanvas(144, 128);
            Rip(a, At, from[i], i == 0 ? .86 : 1, q => 13 * thin * Math.Pow(q, .75) * Math.Min(1, (1 - q) * 5 + .12), i == 0 ? Hot : His, 191 + i / 2, 8, 1); Tatter(a, Math.Max(0, i - 2) * .15, 192, 10, new(62, 64), i * .8); Print(c, a, i == 0 ? Riot : Bruise, 2);
            if (i is > 0 and < 6) Strands(c, At, from[i], .95, 14, 2, Toxic, 193 + i);
            if (i > 0) for (int k = 0; k < 8; k++) { double q = .3 + k * .09, age = i / 7.0; if (age > .4 + Hash(k, 194) * .6) continue; Pt p = At(q), u = p - new Pt(62, 64); Speck(c, p + u * (.12 + age * .3) + new Pt(0, age * age * 16), k % 3 == 0 ? Rust : k % 3 == 1 ? Ash : Toxic, age < .5 ? 3 : 2); }
        }).With(reducedStart: 1);

        // His scramble: the same scratches in his colors. 48 to each side, open in the middle. Loops.
        yield return Effect.Make("rat_flurry", 120, 104, 6, 24, (c, i, _) => Flurry(c, new(60, 52), 47, 38, i, His, HisGreen, true, 201)).With(loop: true);

        // He lands: slabs, dust and a crown of torn purple. 70 to each side, 80 up. Pivot on the floor.
        yield return Effect.Make("rat_slam", 176, 112, 11, 22, (c, i, t) =>
        {
            Pt m = new(88, 96); Dust(c, m, 66, i, t, 24, 211); Crown(c, m, 62, new[] { 58, 80, 84, 76, 62, 46, 32, 20, 0, 0, 0 }[i], 13, i, His, null, 213); Heap(c, m, 66, i, 11, 11, 214, i == 0, true); FloorRip(c, m, 69, i, 11, Toxic, 215);
            if (i > 0) Fountain(c, m, t, 11, 66, 74, 217);
        }, pivotY: 16).With(reducedStart: 1);

        // His bubble gum bursts. Grape, not pink: pink is Funky's. 16 to each side.
        yield return Effect.Make("gum_pop", 40, 40, 6, 24, (c, i, t) =>
        {
            Pt m = new(20, 20); var a = new PixelCanvas(40, 40);
            if (i == 0) { a.Ellipse(m, 12, 12, Lilac); a.Ellipse(m + new Pt(2, 3), 9, 8, Rgba.Lerp(Riot, Lilac, .6)); a.Ellipse(new(15, 14), 3.4, 2.6, Paper); }
            else { Star(a, m, 13 + Math.Min(i, 3), 8, .62, 221, i == 1 ? Paper : Lilac); JagHole(a, m, new[] { 0, 3, 6, 9, 11, 12 }[i], 222); Tatter(a, Math.Max(0, i - 2) * .26, 223, 7, m, i * .5); }
            a.Outline(Bruise); a.Outline(Coal); c.Blit(a, 0, 0); if (i > 0) for (int k = 0; k < 5; k++) if (t < .5 + k * .1) Speck(c, m + new Pt(12 + t * 7, 0).Rotate(k * 72 + 8) + new Pt(0, t * t * 6), k % 2 == 0 ? Lilac : Paper, 2);
        });

        // Something falls into the sludge. 48 to each side, 64 up. Pivot on the surface.
        yield return Effect.Make("sludge_splash", 128, 88, 9, 22, (c, i, t) => Splash(c, new(64, 76), i, t), pivotY: 12).With(reducedStart: 1);

        // Underdog: the lower his health, the higher this climbs round Funky. A ragged rim of torn purple, 77 wide, 84 up, nothing in the middle. Loops. Pivot on the floor.
        yield return Effect.Make("underdog_aura", 96, 104, 8, 12, (c, i, _) => Aura(c, i), pivotY: 10).With(loop: true);

        // The street caves in, and later goes up through the manhole. Use and size as wreck_glass: solid for y 120..560 over the full width, taller than the screen, broken pieces at both ends.
        yield return Effect.Make("wreck_street", 704, 680, 1, 1, (c, _, _) => Street(c));
    }

    // ---- bigger pictures ----

    static void Stab(PixelCanvas c, Pt tip, double len, int i, Rgba[] cols, Rgba side, int seed)
    {
        double[] from = [0, 0, .2, .46, .68, .84]; var a = new PixelCanvas(c.Width, c.Height);
        if (i < 5) for (int k = 0; k < 9; k++) // rays swept back from the point, longest at the sides
        {
            double g = 180 + (k - 4) * 16.5, l = (k == 4 ? 20 : k % 2 == 0 ? 40 - Math.Abs(k - 4) * 2 : 25) * (i == 0 ? .8 : 1), hollow = Math.Max(0, i - 1) * 9 + 3; if (hollow > l - 5) continue; Pt u = new Pt(1, 0).Rotate(g);
            Pt n = new(-u.Y, u.X); double w = (k % 2 == 0 ? 2.6 : 1.8) * (1 - i * .12); a.Poly([tip + u * hollow - n * w, tip + u * l, tip + u * hollow + n * w], i == 0 ? Paper : k % 2 == 0 ? cols[1] : cols[2]);
        }
        Rip(a, q => new(tip.X - len * (1 - q), tip.Y + (1 - q) * 3), from[i], 1, q => (i == 0 ? 5 : 6.4 - i * .8) * Math.Pow(q, .55) * Math.Min(1, (1 - q) * 5), i == 0 ? Hot : cols, seed + i, 7);
        Tatter(a, Math.Max(0, i - 2) * .2, seed + 9, 9, tip, 2); Print(c, a, i == 0 ? Riot : side, 1);
        if (i is 1 or 2) { var s = new PixelCanvas(c.Width, c.Height); Star(s, tip - new Pt(3, 0), 13 - i * 3, 4, .28, seed + 3, Paper, 0); s.Outline(Riot); c.Blit(s, 0, 0); }
        if (i > 0) for (int k = 0; k < 6; k++) Speck(c, tip + new Pt(-10 - Hash(k, seed + 5) * 34, (k - 2.5) * (5 + i * 2.2)), k % 2 == 0 ? Toxic : cols[2], i < 4 ? 2 : 1);
    }

    /// <summary>Six torn scratches, one new one per frame, each gone three frames later; a row of teeth above or below snaps shut in between.</summary>
    static void Flurry(PixelCanvas c, Pt m, double rx, double ry, int i, Rgba[] one, Rgba[] two, bool teeth, int seed)
    {
        double[] deg = [-38, 28, -68, 52, -14, 76], off = [-.42, .4, .5, -.46, -.5, .44];
        foreach (int k in Enumerable.Range(0, 6).OrderByDescending(k => (i - k + 6) % 6))
        {
            int age = (i - k + 6) % 6; if (age > 2) continue; Pt u = new Pt(1, 0).Rotate(deg[k]), n = new(-u.Y, u.X); double half = 1.0 - Math.Abs(off[k]) * .3; Pt mid = new(n.X * off[k], n.Y * off[k]);
            for (int s = 0; s < 2; s++) // claws come in pairs, like his front teeth
            {
                double w = new[] { 4.6, 4, 2.6 }[age] * (s == 0 ? 1 : .6); var a = new PixelCanvas(c.Width, c.Height); Pt At(double q) { double z = (q * 2 - 1) * half, bow = (1 - z * z) * .12 * Math.Sign(off[k]); Pt p = mid + u * z + n * (bow + s * .24 * Math.Sign(off[k])); return new(m.X + p.X * rx, m.Y + p.Y * ry); }
                Rip(a, At, age * .22 + s * .06, 1 - s * .1, q => w * Math.Pow(Math.Sin(Math.Clamp(q, .02, .98) * 3.14), .8), age == 0 ? Hot : k % 3 == 1 ? two : one, seed + k * 5 + s, 6); Tatter(a, age == 2 ? .3 : 0, seed + k, 8, m, 2); Print(c, a, age == 0 ? one[1] : one[0], 1);
            }
        }
        if (teeth && i % 3 != 2) foreach (int row in new[] { -1, 1 }) // two rows of teeth: open, shut
        {
            double y = m.Y + row * ry * (i % 3 == 0 ? .98 : .8); var a = new PixelCanvas(c.Width, c.Height); for (int k = -2; k <= 2; k++) { double x = m.X + k * 8.4 + (i < 3 ? 3 : -4), top = y + row * k * k * -.7, tall = k == 0 ? 10 : 7; a.Poly([new(x - 3.6, top), new(x + 3.6, top), new(x + 2, top - row * tall), new(x - 1.4, top - row * tall)], k == 0 ? Paper : Ash); }
            a.Outline(Coal); c.Blit(a, 0, 0);
        }
    }

    /// <summary>Ragged blades chasing each other on a flat ellipse, the far half behind and thinner.</summary>
    static void Whirl(PixelCanvas c, Pt m, double rx, double ry, int n, double turn, double w, Rgba[][] cols, int seed)
    {
        double span = 360.0 / n * .86; foreach (int k in Enumerable.Range(0, n).OrderBy(k => Math.Sin((k * 360.0 / n + turn + span * .6) * Math.PI / 180)))
        {
            double g0 = k * 360.0 / n + turn; Pt At(double q) { double g = (g0 + q * span) * Math.PI / 180; return new(m.X + Math.Cos(g) * rx, m.Y + Math.Sin(g) * ry); } double Near(double q) => .55 + .45 * (Math.Sin((g0 + q * span) * Math.PI / 180) * .5 + .5);
            var a = new PixelCanvas(c.Width, c.Height); Rip(a, At, 0, 1, q => (.8 + w * Math.Pow(q, .8)) * Near(q) * Math.Min(1, (1 - q) * 7 + .15), cols[k % cols.Length], seed + k * 3, 7, 1); Print(c, a, Bruise, 2);
        }
    }

    static void Dash(PixelCanvas c, Func<double, Pt> at, int i, double w, Rgba[] main, Rgba[] second, int seed)
    {
        double[] from = [0, 0, .1, .28, .46, .62, .76, .87]; double thin = 1 - i * .085;
        foreach (int s in new[] { -1, 1 }) { var b = new PixelCanvas(c.Width, c.Height); double lag = .16 + (s + 1) * .06; Rip(b, q => at(q) + new Pt(0, s * (w * .95 + i * .8)), Math.Min(.95, from[i] + .05), Math.Max(from[i], 1 - lag), q => w * .34 * thin * Math.Sin(Math.Clamp(q, .03, .97) * 3.14), i == 0 ? Hot : second, seed + s + 5 + i, 7); Tatter(b, Math.Max(0, i - 3) * .17, seed + 2, 10, at(1.5), 2); Print(c, b, second[0], 1); }
        var a = new PixelCanvas(c.Width, c.Height); Rip(a, at, from[i], 1, q => w * thin * Math.Pow(q, .6) * Math.Min(1, (1 - q) * 4 + .05), i == 0 ? Hot : main, seed + i / 2, 9); Tatter(a, Math.Max(0, i - 2) * .14, seed + 3, 12, at(1.5), i * .7); Print(c, a, i == 0 ? Riot : main[0], 2);
        if (i > 0) for (int k = 0; k < 9; k++) { double q = .1 + k * .1, age = i / 7.0; if (age > .35 + Hash(k, seed + 6) * .65) continue; Speck(c, at(q) + new Pt(-age * 18, (Hash(k, seed + 7) - .5) * 38 + age * age * 10), k % 3 == 0 ? Toxic : k % 3 == 1 ? Magenta : Ash, age < .5 ? 3 : 2); }
    }

    static void HatFuse(PixelCanvas c, int i)
    {
        Rgba dark = Rgba.Hex("93632F"), straw = Rgba.Hex("CB9A4A"), light = Rgba.Hex("EFCB82"); Pt m = new(32, 36); var a = new PixelCanvas(64, 56); double tilt = i * 45, wob = Math.Sin(i * Math.PI / 2) * 1.2;
        foreach (int s in new[] { 0, 1 }) { double g0 = i * 45 + s * 180; var w = new PixelCanvas(64, 56); Rip(w, q => { double g = (g0 + q * 120) * Math.PI / 180; return new(m.X + Math.Cos(g) * 25, m.Y + Math.Sin(g) * 9); }, 0, 1, q => 2.6 * Math.Sin(Math.Clamp(q, .05, .95) * 3.14), s == 0 ? Mine : MineGreen, 231 + s, 5); w.Outline(Coal); c.Blit(w, 0, 0); } // the air it cuts
        a.Ellipse(m, 21, 7.5 + wob * .3, (u, v) => { double g = Mod(Math.Atan2(v, u) * 180 / Math.PI + tilt, 45); return v > .62 ? dark : g < 9 ? dark : g < 20 ? light : straw; });
        a.Poly([new(20, 35), new(28, 20), new(36, 20), new(44, 35), new(38, 38), new(26, 38)], (x, y) => Mod(x + i * 2.5, 6) < 1.5 ? dark : x < 31 ? light : straw); a.Poly([new(22, 31), new(32, 33.5), new(42, 31), new(44, 35), new(38, 37.6), new(32, 38), new(26, 37.6), new(20, 35)], Magenta); a.Outline(Coal); c.Blit(a, 0, 0);
        var b = new PixelCanvas(64, 56); b.Limb(new(29, 22), new(34, 12), 3.4, 3.4, (t, _) => (int)(t * 5) % 2 == 0 ? Riot : Lilac); b.Outline(Coal); c.Blit(b, 0, 0); // the cracker
        Pt f = new(37 + (i % 2), 8 + i % 2); c.Line(new(34, 12), f, Ash); var s2 = new PixelCanvas(64, 56); Star(s2, f, 7 + i % 2 * 1.5, 6, .4, 233 + i, Toxic); Star(s2, f, 4, 6, .5, 233 + i, Paper); s2.Outline(Coal); c.Blit(s2, 0, 0);
        for (int k = 0; k < 4; k++) Speck(c, f + new Pt(-4 - k * 5 - i, -2 + Math.Sin(k * 2 + i * 1.57) * 3), k == 0 ? Straw : k == 1 ? Toxic : Slate, k > 2 ? 1 : 2);
    }

    static void Blast(PixelCanvas c, int i, double t)
    {
        Pt m = new(136, 152); double go = Out(t); double open = new[] { 0, 24, 42, 57, 69, 79, 87, 94, 99, 103, 106, 108, 110 }[i];
        void Half(int seed, double rx, double ry, int n, double inner, Rgba[] cols, double tear) // half a crooked star standing on the floor
        {
            var a = new PixelCanvas(272, 168); for (int L = 0; L < cols.Length; L++) { double s = 1 - L * .15; a.Poly(Rays(m, rx * s, ry * s, n, inner, seed), cols[L]); }
            for (int y = 0; y < 168; y++) for (int x = 0; x < 272; x++) { double dx = (x + .5 - m.X) / rx, dy = (y + .5 - m.Y) / ry, r = Math.Sqrt(dx * dx + dy * dy), g = Math.Atan2(dy, dx) * 180 / Math.PI; if (r < open / 112 * (.82 + .3 * Saw(g / 17, seed + 1))) a.Erase(x, y); }
            Tatter(a, tear, seed + 2, 17, m, i * 1.4); Floor(a, m.Y + 2); Print(c, a, i == 0 ? Riot : cols[0] == Magenta ? Bruise : Bog, 3, m.Y + 5);
        }
        double grow = i == 0 ? .96 : 1, late = Math.Max(0, i - 4) * .125;
        if (i < 12) Half(241, 116 * grow, 144 * grow, 17, .64, i == 0 ? [Lilac, Paper] : [Magenta, Riot, Lilac], late);
        if (i < 10) Half(245, 100 * grow, 116 * grow, 15, .58, i == 0 ? [Paper] : i < 3 ? [Sludge, Toxic, Toxic, Paper] : [Bog, Sludge, Toxic], i < 3 ? 0 : late + .06);
        if (i is > 1 and < 11) // smoke rolling out along the floor and up the sides, never in the middle
        {
            var d = new PixelCanvas(272, 168); var balls = new List<(double, double, double)>(); for (int k = 0; k < 26; k++) { double s = k % 2 == 0 ? -1 : 1, v = k / 25.0, x = m.X + s * (58 + v * 40 + go * 10), y = m.Y - 5 - Hash(k, 251) * (8 + go * 30 * (1 - v * .5)); balls.Add((x, y, (5 + Hash(k, 252) * 8) * (1 - Math.Max(0, t - .3) * 1.25))); }
            Cloud(d, balls, i < 5 ? Toxic : Fur, i < 5 ? Sludge : Slate, i < 5 ? Bog : Iron); Tatter(d, Math.Max(0, i - 6) * .16, 253, 9, m, 2); d.Outline(Coal, true); Floor(d, m.Y + 5); c.Blit(d, 0, 0);
        }
        FloorRip(c, m, 113, i, 13, Toxic, 255);
        if (i > 0) for (int k = 0; k < 26; k++) // everything he found in the street
        {
            double end = .7 + Hash(k, 261) * .3; if (t > end) continue; double q = k / 25.0 * 2 - 1, far = q * (70 + Hash(k, 262) * 54) , h = (62 + Hash(k, 263) * 74) * (1 - q * q * .35), u = Math.Min(1, t * 1.18 + .16); Pt p = new(m.X + far * (.35 + .65 * Out(u)), m.Y - 6 - Math.Sin(u * 2.75) * h); if (p.Y < 7 || p.Y > m.Y) continue;
            Junk(c, k % 8, p, k * 57 + t * (k % 2 == 0 ? 420 : -420), (k % 3 == 0 ? 9.5 : 7) * (1 - Math.Max(0, t - .5) * .7));
        }
        if (i is > 2 and < 11) for (int k = 0; k < 9; k++) { double s = k % 2 == 0 ? -1 : 1; Pt p = new(m.X + s * (30 + k * 9), m.Y - 118 + k % 3 * 22 + (i - 2) * 5 + Math.Sin(i + k) * 3); Shred(c, p, k * 40 + i * 33, 5.5 - (i - 2) * .4, k % 3 == 0 ? Magenta : k % 3 == 1 ? Riot : Toxic, k); } // paper raining down
    }

    static void Blowout(PixelCanvas c, int i, double t)
    {
        Pt m = new(152, 222); double go = Out(t), late = Math.Max(0, i - 5) * .115; double[] up = [.92, 1, 1, .97, .9, .8, .68, .56, .44, .33, .23, .15, .08, 0, 0];
        // A crooked star behind it all, hollow from the third frame on, so nobody is hidden for long.
        if (i < 10)
        {
            double open = new[] { 0, 0, .3, .52, .66, .76, .84, .9, .95, 1 }[i]; var a = new PixelCanvas(304, 240); Rgba[] cols = i == 0 ? [Lilac, Paper] : [Riot, Magenta, Lilac];
            for (int L = 0; L < cols.Length; L++) a.Poly(Rays(m, 142 * (1 - L * .13), 200 * (1 - L * .13), 19, .66, 301), cols[L]);
            for (int y = 0; y < 240; y++) for (int x = 0; x < 304; x++) { double dx = (x + .5 - m.X) / 142, dy = (y + .5 - m.Y) / 200, r = Math.Sqrt(dx * dx + dy * dy), g = Math.Atan2(dy, dx) * 180 / Math.PI; if (r < open * (.82 + .3 * Saw(g / 17, 302))) a.Erase(x, y); }
            Tatter(a, Math.Max(0, i - 3) * .13, 303, 17, m, i * 1.6); Floor(a, m.Y + 2); Print(c, a, i == 0 ? Riot : Bruise, 3, m.Y + 5);
        }
        Crown(c, m, 134, 168 * up[i], 13, i, [Riot, Lilac, Magenta, Paper], [Sludge, Toxic, Toxic, Paper], 305);
        Heap(c, m, 126, i, 15, 12, 311, i == 0, true);
        if (i is > 1 and < 14) // green smoke, thick at the sides, that climbs and goes grey
        {
            var d = new PixelCanvas(304, 240); var balls = new List<(double, double, double)>(); for (int k = 0; k < 34; k++) { double s = k % 2 == 0 ? -1 : 1, v = k / 33.0; balls.Add((m.X + s * (50 + v * 66 + go * 10), m.Y - 5 - Hash(k, 321) * (10 + go * 62 * (1 - v * .4)), (6 + Hash(k, 322) * 9) * (1 - Math.Max(0, t - .3) * 1.3))); }
            Cloud(d, balls, i < 6 ? Toxic : Fur, i < 6 ? Sludge : Slate, i < 6 ? Bog : Iron); Tatter(d, Math.Max(0, i - 8) * .15, 323, 9, m, 2); d.Outline(Coal, true); Floor(d, m.Y + 5); c.Blit(d, 0, 0);
        }
        FloorRip(c, m, 142, i, 15, Toxic, 325); Fountain(c, m, t, 34, 136, 196, 331, .35);
        if (i < 12) // the bin and its lid
        {
            double h = Math.Sin(Math.Min(1, .24 + t * 1.05) * 2.5); var body = new PixelCanvas(PunkBin.Width, PunkBin.Height); PunkBin.Body(body, 0, 0); body.Outline(Coal, true); if (i > 9) Tatter(body, (i - 9) * .28, 341, 9, new(32, 40), 3); Spin(c, body, new(m.X - 6 - t * 34, m.Y - 28 - h * 118), i * -23, i == 0);
            var lid = new PixelCanvas(PunkBin.Width, PunkBin.Width); PunkBin.Lid(lid, PunkBin.Width / 2.0, PunkBin.Width / 2.0); lid.Outline(Coal, true); if (i > 9) Tatter(lid, (i - 9) * .28, 343, 9, new(32, 32), 3); Spin(c, lid, new(m.X + 14 + t * 74, m.Y - 62 - h * 132), i * 41, i == 0);
        }
        if (i is > 2 and < 14) for (int k = 0; k < 13; k++) { double s = k % 2 == 0 ? -1 : 1; Pt p = new(m.X + s * (22 + k * 9), m.Y - 170 + k % 4 * 26 + (i - 2) * 8 + Math.Sin(i + k) * 3); Shred(c, p, k * 40 + i * 33, 6.5 - (i - 2) * .4, k % 3 == 0 ? Magenta : k % 3 == 1 ? Riot : Toxic, k); }
    }

    /// <summary>A picture turned round its middle.</summary>
    static void Spin(PixelCanvas c, PixelCanvas a, Pt at, double deg, bool flash)
    {
        if (flash) a = a.Silhouette(Paper); int r = a.Width + a.Height; Pt mid = new(a.Width / 2.0, a.Height / 2.0);
        for (int y = -r / 2; y < r / 2; y++) for (int x = -r / 2; x < r / 2; x++) { Pt q = new Pt(x + .5, y + .5).Rotate(-deg) + mid; Rgba p = a.Get((int)Math.Floor(q.X), (int)Math.Floor(q.Y)); int py = (int)at.Y + y; if (p.A > 0 && py > 0 && py < c.Height - 14) c.Set((int)at.X + x, py, p); }
    }

    static void Splash(PixelCanvas c, Pt m, int i, double t)
    {
        double tall = new[] { 48, 62, 64, 56, 44, 30, 18, 9, 4 }[i]; var a = new PixelCanvas(128, 88);
        for (int row = 0; row < 2; row++) for (int k = 0; k < 9 - row; k++) { double q = k / (8.0 - row) * 2 - 1, h = tall * (row == 0 ? 1 : .66) * (1 - q * q * .5) * (.55 + Hash(k, 271 + row) * .45); if (Math.Abs(q) < .3) h *= .62; Pt f = new(m.X + q * 28, m.Y), e = new(m.X + q * (40 + t * 7), m.Y - h); Rgba k2 = i == 0 ? Paper : row == 0 ? Sludge : Toxic; a.Limb(f, f + (e - f) * .7 + new Pt(0, -2), 5.4 - row, 2.2, k2); a.Limb(f + (e - f) * .65, e, 2.4, 1.2, k2); if (i < 6) a.Ellipse(e, 2.6, 3, k2); }
        a.Ellipse(m, 36 + t * 10, Math.Max(2, 6 - t * 3), i == 0 ? Paper : Sludge); if (i > 0) { a.Ellipse(m - new Pt(0, 1), 30 + t * 10, Math.Max(1.4, 3.6 - t * 2), Toxic); a.Ellipse(m - new Pt(0, 1), 18, 1.6, Ash); } if (i > 2) a.Ellipse(m, 22 + t * 16, Math.Max(1, 3.4 - t * 2), Sludge); Tatter(a, Math.Max(0, i - 4) * .15, 273, 9, m, 1); Print(c, a, i == 0 ? Sludge : Bog, 2, m.Y + 7);
        if (i > 0) for (int k = 0; k < 11; k++) { double end = .6 + Hash(k, 274) * .4, u = t / end; if (u > 1) continue; double q = k / 5.0 - 1; Pt p = new(m.X + q * (24 + u * 24), m.Y - 8 - Math.Sin(.4 + u * 2.7) * (34 + Hash(k, 275) * 30)); double r = 2.8 - u * 1.2; if (p.Y < 4) continue; c.Ellipse(p, r + 1, r + 1.4, Coal); c.Ellipse(p, r, r + .4, k % 3 == 0 ? Ash : Toxic); }
    }

    static void Aura(PixelCanvas c, int i)
    {
        Pt m = new(48, 94); foreach (int layer in new[] { 0, 1, 2 })
        {
            // Seven tongues a side. Everything about a tongue follows from its height v and the frame, so after eight frames each stands exactly where the next one stood.
            var a = new PixelCanvas(96, 104); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++)
            {
                double v = (k + i / 8.0 + (s > 0 ? .5 : 0)) / 7.5; if (v > 1) continue; double up = v * 72 - 4, wide = 31 - Math.Pow(Math.Max(0, v - .4), 1.5) * 30, size = Math.Sin(Math.Clamp(v * .86 + .14, 0, 1) * 3.14), part = new[] { 1, .5, .26 }[layer], lick = Math.Sin((i / 8.0 + v * 1.7) * 2 * Math.PI) * 2;
                double l = (13 + 13 * size) * part, w = (4.4 * size + 1) * part; Pt f = new(m.X + s * wide, m.Y - up), tip = f + new Pt(s * (8.5 - v * 10) * part + lick, -l);
                a.Poly([f + new Pt(-w * .7, 3), f + new Pt(-w, -l * .22), f + new Pt(-w * .4 + (tip.X - f.X) * .3, -l * .5), tip, f + new Pt(w * .4 + (tip.X - f.X) * .3, -l * .42), f + new Pt(w, -l * .16), f + new Pt(w * .7, 3)], layer == 0 ? Riot : layer == 1 ? Lilac : Magenta);
            }
            if (layer < 2) for (int k = 0; k < 8; k++) { double x = m.X - 31 + k * 9, h = (3 + 4 * Math.Abs(Math.Sin((i / 8.0 + k * .31) * Math.PI))) * (layer == 0 ? 1 : .5); a.Poly([new(x - 4, m.Y + 2), new(x + (k % 2 == 0 ? 1 : -1), m.Y - h), new(x + 4, m.Y + 2)], layer == 0 ? Riot : Lilac); }
            Floor(a, m.Y + 2); if (layer == 0) { a.Outline(Bruise); a.Outline(Coal); } c.Blit(a, 0, 0);
        }
        for (int k = 0; k < 6; k++) { double v = Mod(k * .19 + i / 8.0, 1), s = k % 2 == 0 ? -1 : 1; Shred(c, new(m.X + s * (39 - v * 12 + Math.Sin(v * 9 + k) * 2), m.Y - 14 - v * 70), k * 50 + v * 200, 3.6 * (1 - v * .5), k % 3 == 0 ? Toxic : k % 3 == 1 ? Magenta : Lilac, k); }
    }

    /// <summary>The street in pieces: paving stones, pipes, bins, a manhole cover, posters and what was running underneath.</summary>
    static void Street(PixelCanvas c)
    {
        void Piece(Pt at, double reach, Action<PixelCanvas, Pt> draw, bool light = false) { int r = (int)reach + 4, ox = (int)at.X - r, oy = (int)at.Y - r; var b = new PixelCanvas(r * 2, r * 2); draw(b, new(at.X - ox, at.Y - oy)); b.Outline(Coal, true); if (light) b.Outline(Coal, true); c.Blit(b, ox, oy); }
        void Stone(Pt at, double deg, double w, double h, int seed, double dim) => Piece(at, Math.Max(w, h) * .8 + 12, (b, o) => // a slab with a thick broken side
        {
            Pt P(double x, double y) => o + new Pt(x * w / 2, y * h / 2).Rotate(deg); double J(int k) => (Hash(k, seed) - .5) * .34; Rgba T(Rgba k) => Rgba.Lerp(k, Coal, dim); Pt[] top = [P(-1 + J(0), -1), P(-.2, -1 + J(1) * .4), P(1, -1 + J(2)), P(1 + J(3) * .5, .1), P(1 + J(4), 1), P(.1, 1 + J(5) * .5), P(-1, 1 + J(6))]; double thick = 9;
            for (int d = (int)thick; d > 0; d--) b.Poly(top.Select(p => p + new Pt(d * .35, d)).ToList(), T(d > 6 ? Asphalt : Iron)); Rgba face = seed % 4 == 0 ? Fur : seed % 4 == 1 ? Rgba.Lerp(Slate, Rust, .16) : Slate;
            b.Poly(top, (x, y) => T(Hash(x / 2 + y * 7, seed + y / 2) < .06 ? Iron : Hash(x + y * 13, seed + 1) < .025 ? Fur : face)); for (int k = 0; k < 7; k++) { Pt a = top[k], e = top[(k + 1) % 7]; if (e.X - a.X > 1 && a.Y + e.Y < o.Y * 2) b.Limb(a, e, .9, .9, T(Ash)); }
            Pt q = P(-.7, Hash(seed, 3) - .5); for (int k = 0; k < 5; k++) { Pt n = P(-.7 + k * .34, (Hash(k + 9, seed) - .5) * .9); b.Limb(q, n, .9, .7, T(Asphalt)); q = n; }
        });
        void Pipe(Pt at, double deg, double len, double r, int seed, Rgba leak) => Piece(at, len / 2 + r * 2 + 6, (b, o) =>
        {
            Pt P(double x, double y) => o + new Pt(x, y).Rotate(deg); Rgba metal = seed % 2 == 0 ? Fur : Rgba.Lerp(Rust, Slate, .3), lo = Rgba.Lerp(metal, Coal, .5), hi = Rgba.Lerp(metal, Paper, .55); double h = len / 2;
            void Tube(double x0, double x1, double z) { b.Poly([P(x0, -z), P(x1, -z), P(x1, z), P(x0, z)], metal); b.Poly([P(x0, z * .3), P(x1, z * .3), P(x1, z), P(x0, z)], lo); b.Poly([P(x0, -z * .72), P(x1, -z * .72), P(x1, -z * .4), P(x0, -z * .4)], hi); }
            Tube(-h, h, r); foreach (double x in new[] { -h, -h * .15, h - 9 }) { Tube(x, x + 9, r + 4); b.Limb(P(x + 9.5, -r - 4), P(x + 9.5, r + 4), .8, .8, Coal); foreach (int s in new[] { -1, 1 }) b.Ellipse(P(x + 4.5, s * r * .8), 1.7, 1.7, Coal); }
            b.Ellipse(P(h, 0), r * .5, r + 3, lo, deg); b.Ellipse(P(h, 0), r * .36, r - 1, leak.A > 0 ? Bog : Coal, deg);
        });
        void Bin(Pt at, double deg, double s, int seed) => Piece(at, s * .95, (b, o) => // the bins of the alley: ribbed, dented, a circled A sprayed on
        {
            Pt P(double x, double y) => o + new Pt(x * s, y * s).Rotate(deg); Rgba lo = Iron, mid = Slate, hi = Fur; Pt[] body = [P(-.36, -.46), P(.36, -.46), P(.33, -.05), P(.29, .06), P(.3, .5), P(-.29, .5), P(-.33, .05)];
            b.Poly(body, (x, y) => { double u = (new Pt(x + .5, y + .5) - o).Rotate(-deg).X / s; return Mod(u * 100 + 50, 13) < 3 ? lo : u < -.18 ? hi : u > .16 ? lo : mid; }); foreach (double y in new[] { -.42, .02, .46 }) { b.Limb(P(-.36, y), P(.36, y), s * .032, s * .032, hi); b.Limb(P(-.36, y + .045), P(.36, y + .045), 1, 1, Coal); }
            b.Ellipse(P(0, -.47), .37 * s, .1 * s, Coal, deg); CircledA(b, P(0, .22), s * .2, s * .036, deg - 6, Riot, seed); for (int k = 0; k < 5; k++) Shred(b, P(-.3 + k * .15, -.54 - Hash(k, seed) * .14), k * 70, s * .09, k % 3 == 0 ? Straw : k % 3 == 1 ? Toxic : Ash, k);
        });
        void Lid(Pt at, double r, double deg) => Piece(at, r + 6, (b, o) => { b.Ellipse(o, r, r * .8, (u, v) => { double q = Math.Sqrt(u * u + v * v); return q > .9 ? Ash : q > .8 ? Iron : Mod(q * 10, 3) < .6 ? Iron : u + v < -.3 ? Fur : Slate; }, deg); CircledA(b, o, r * .52, 3, deg, Riot, 5); });
        void Manhole(Pt at, double r) => Piece(at, r + 10, (b, o) => { b.Ellipse(o + new Pt(3, 7), r, r * .86, Coal); b.Ellipse(o, r, r * .86, (u, v) => { double q = Math.Sqrt(u * u + v * v); return q > .93 ? Ash : q > .84 ? Iron : q > .8 ? Coal : (int)Math.Floor(u * 9 + 50) % 2 == (int)Math.Floor(v * 9 + 50) % 2 ? Slate : Iron; }); b.Ellipse(o, r * .2, r * .17, Coal); foreach (int s in new[] { -1, 1 }) b.Limb(o + new Pt(s * r * .6 - 5, 0), o + new Pt(s * r * .6 + 5, 0), 2.6, 2.6, Coal); }, true);
        void Poster(Pt at, double deg, double s, int seed) => Piece(at, s * .8, (b, o) => // ripped off a wall, copied too often
        {
            Pt P(double x, double y) => o + new Pt(x * s, y * s).Rotate(deg); var e = new List<Pt>(); for (int k = 0; k < 9; k++) e.Add(P(-.36 + k * .09, -.5 + (k % 2) * .05)); for (int k = 0; k < 9; k++) e.Add(P(.36 - (k % 2) * .07, -.5 + k * .12)); for (int k = 0; k < 9; k++) e.Add(P(.36 - k * .09, .5 - (k % 2) * .09)); b.Poly(e, (x, y) => Hash(x * 3 + y, seed) < .08 ? Ash : seed % 2 == 0 ? Paper : Straw); CircledA(b, P(0, -.08), s * .23, s * .05, deg, seed % 2 == 0 ? Riot : Coal, seed); for (int k = 0; k < 4; k++) b.Limb(P(-.24, .25 + k * .05), P(.05 + Hash(k, seed) * .2, .25 + k * .05), 1, 1, Slate);
        });
        void Goo(double x, double y0, double y1, double w, int seed) { for (int y = (int)y0; y < y1; y++) { double v = (y - y0) / (y1 - y0), half = w / 2 * (.6 + .4 * Math.Sin(v * 3.14)) + Saw(y / 17.0, seed) * 5, mid = x + Math.Sin(y / 40.0 + seed) * 7; if (v < .06 || v > .94) half *= Math.Min(v, 1 - v) / .06; for (int px = (int)(mid - half); px < mid + half; px++) { double q = Math.Abs(px - mid) / Math.Max(1, half); c.Set(px, y, q > .88 ? Coal : q > .7 ? Bog : Hash(px / 4, seed + y / 26) < .3 ? Toxic : Hash(px / 4, seed + y / 26) > .9 ? Paper : Sludge); } } }

        for (int x = 0; x < 704; x++) { int up = (int)(116 - Hash(x / 13, 301) * 30), down = (int)(564 + Hash(x / 13, 302) * 30); c.Rect(x, up, 1, down - up, Coal); } for (int y = 116; y < 564; y++) for (int x = 0; x < 704; x++) if (Hash(x / 9 + y / 7 * 97, 303) < .22) c.Set(x, y, Asphalt); // earth under the road
        for (int end = 0; end < 2; end++) for (int k = 0; k < 30; k++) { double x = k * 24.5 + Hash(k, 304 + end) * 14, y = end == 0 ? 122 - Hash(k, 306) * 52 : 558 + Hash(k, 307) * 46; Stone(new(x, y), Hash(k, 308 + end) * 180, 44 + Hash(k, 310) * 34, 26 + Hash(k, 311) * 16, k + end * 50, .28); }
        for (int k = 0; k < 74; k++) Stone(new(k * 97 % 704 + Hash(k, 312) * 20, 136 + k * 61 % 410), Hash(k, 313) * 90 - 45, 74 + Hash(k, 314) * 46, 46 + Hash(k, 315) * 28, k + 120, .34);
        foreach (var (x, a, b, w) in new[] { (150, 60, 470, 40), (432, 190, 640, 46), (612, 90, 420, 30) }) Goo(x, a, b, w, 320 + x);
        Pipe(new(170, 212), 24, 300, 17, 1, Toxic); Pipe(new(560, 268), -38, 290, 15, 2, default); Pipe(new(300, 470), -14, 330, 18, 3, Toxic); Pipe(new(620, 510), 62, 230, 13, 4, default); Pipe(new(60, 420), 78, 220, 13, 5, default);
        for (int k = 0; k < 24; k++) Stone(new(k * 131 % 700 + 6, 128 + k * 83 % 430), Hash(k, 331) * 60 - 30, 80 + Hash(k, 332) * 44, 50 + Hash(k, 333) * 22, k + 300, 0);
        Bin(new(96, 292), -24, 118, 7); Bin(new(398, 226), 31, 124, 9); Bin(new(566, 404), -148, 116, 11); Bin(new(232, 566), 64, 104, 13); Lid(new(262, 330), 40, -18); Lid(new(650, 168), 34, 24); Lid(new(480, 540), 36, 10); Manhole(new(330, 118), 50); Manhole(new(120, 508), 46);
        Poster(new(484, 318), 17, 92, 2); Poster(new(196, 410), -21, 84, 3); Poster(new(622, 306), -9, 76, 4); Poster(new(316, 400), 34, 70, 5); Poster(new(40, 190), 12, 74, 6);
        for (int k = 0; k < 90; k++) Junk(c, k % 8, new(Hash(k, 341) * 704, 16 + Hash(k, 342) * 648), Hash(k, 343) * 360, 8 + Hash(k, 344) * 8); for (int k = 0; k < 90; k++) Speck(c, new(Hash(k, 345) * 700, 8 + Hash(k, 346) * 664), k % 4 == 0 ? Toxic : k % 4 == 1 ? Fur : k % 4 == 2 ? Ash : Slate, 3);
    }

    // ---- The vocabulary ----

    static double Saw(double x, int seed) { int k = (int)Math.Floor(x); double f = x - k; return Hash(k, seed) * (1 - f) + Hash(k + 1, seed) * f; }

    /// <summary>
    /// A torn stroke along a path. Several sheets lie on each other, each narrower and closer to the leading edge (side 1: the outside of a path that turns right on screen), every edge a saw with its own teeth.
    /// w is the half width in pixels over the visible part (0..1), tooth the length of a tooth.
    /// </summary>
    static void Rip(PixelCanvas c, Func<double, Pt> at, double from, double to, Func<double, double> w, Rgba[] cols, int seed, double tooth, int side = 1)
    {
        if (to - from < .02) return; double len = 0; for (int k = 0; k < 24; k++) len += (at(from + (to - from) * (k + 1) / 24) - at(from + (to - from) * k / 24)).Length; int n = Math.Max(4, (int)(len / tooth * 2));
        for (int L = 0; L < cols.Length; L++)
        {
            double fat = 1 - L * .26, lean = L * .16; Pt pu = default, pd = default;
            for (int k = 0; k <= n; k++)
            {
                double v = k / (double)n; if (L > 0 && (v < L * .07 || v > 1 - L * .012)) continue; double q = from + (to - from) * v; Pt p = at(q), d = at(q + .004) - at(q - .004); double l = Math.Max(1e-6, d.Length); Pt nrm = new Pt(d.Y / l, -d.X / l) * side; double z = w(v);
                double up = z * (lean + fat * (k % 2 == 0 ? 1 : .58 + Hash(k, seed + L) * .3)), down = z * (-lean + fat * (k % 2 == 1 ? 1 : .5 + Hash(k, seed + L + 40) * .36)); Pt u = p + nrm * up + d * (k % 2 == 0 ? -tooth * .3 / l : 0), b = p - nrm * down;
                if (pu != default) { c.Poly([pu, u, b, pd], cols[L]); if (z < 1.6) c.Line(pu, u, cols[L]); } pu = u; pd = b;
            }
        }
    }

    /// <summary>Loose fibres beside a stroke.</summary>
    static void Strands(PixelCanvas c, Func<double, Pt> at, double from, double to, double off, int n, Rgba col, int seed)
    {
        for (int k = 0; k < n; k++) { double a = from + (to - from) * (.1 + Hash(k, seed) * .4), b = a + (to - from) * (.2 + Hash(k, seed + 1) * .2); Pt last = default; for (double q = a; q < Math.Min(b, to); q += .02) { Pt d = at(q + .01) - at(q - .01); double l = Math.Max(1e-6, d.Length); Pt p = at(q) + new Pt(d.Y / l, -d.X / l) * (off + k * 3 + Saw(q * 30, seed + k) * 3); if (last != default) { c.Limb(last, p, 1.7, 1.7, Coal); } last = p; } last = default; for (double q = a; q < Math.Min(b, to); q += .02) { Pt d = at(q + .01) - at(q - .01); double l = Math.Max(1e-6, d.Length); Pt p = at(q) + new Pt(d.Y / l, -d.X / l) * (off + k * 3 + Saw(q * 30, seed + k) * 3); if (last != default) c.Limb(last, p, .7, .7, col); last = p; } }
    }

    static List<Pt> Rays(Pt m, double rx, double ry, int n, double inner, int seed) // upper half only
    {
        var o = new List<Pt> { new(m.X + rx * .8, m.Y + 6), new(m.X - rx * .8, m.Y + 6) }; for (int k = 0; k <= n * 2; k++) { double g = (-180 + 180.0 * (k + (k % 2 == 0 ? 0 : (Hash(k, seed) - .5) * .9)) / (n * 2)) * Math.PI / 180, r = k % 2 == 0 ? inner * (.86 + Hash(k, seed) * .24) : .78 + Hash(k, seed + 1) * .22; o.Add(new(m.X + Math.Cos(g) * rx * r, m.Y + Math.Sin(g) * ry * r)); } return o;
    }

    static void Star(PixelCanvas c, Pt m, double r, int points, double inner, int seed, Rgba col, double crooked = 1) => c.Poly(Enumerable.Range(0, points * 2).Select(k => m + new Pt(r * (k % 2 == 0 ? 1 - crooked * Hash(k, seed) * .26 : inner * (1 - crooked * Hash(k, seed) * .25)), 0).Rotate((k + crooked * (Hash(k, seed + 1) - .5) * .8) * 180.0 / points - 90)).ToList(), col);
    static void ComicStar(PixelCanvas c, Pt p, double r, double deg, Rgba col) { if (r < 2) return; Small(c, p, r + 3, (b, o) => { b.Poly(Enumerable.Range(0, 10).Select(k => o + new Pt(k % 2 == 0 ? r : r * .46, 0).Rotate(k * 36 + deg)).ToList(), col); b.Rim(0, 1, Rgba.Lerp(col, Riot, .4)); b.Outline(Coal, true); }); }

    static void JagHole(PixelCanvas c, Pt m, double r, int seed) { if (r <= 0) return; for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - m; if (d.Length < r * (.74 + .4 * Saw(Mod(Math.Atan2(d.Y, d.X) / Math.PI * 9, 18) % 18, seed))) c.Erase(x, y); } }
    static void JagRing(PixelCanvas c, Pt m, double r, double w, Rgba col, int seed) { for (int y = 0; y < c.Height; y++) for (int x = 0; x < c.Width; x++) { Pt d = new Pt(x + .5, y + .5) - m; double g = Mod(Math.Atan2(d.Y, d.X) / Math.PI * 14, 28), o = r - Saw(g, seed) * w * .5, i = r - w * (.8 + Saw(g * 1.3, seed + 1) * .5); if (d.Length < o && d.Length > i) c.Set(x, y, col); } }

    /// <summary>How everything here ends: the picture is ripped into angular shreds, some are gone, the rest drift away from a point. amount 0..1.</summary>
    static void Tatter(PixelCanvas c, double amount, int seed, double cell, Pt away, double drift)
    {
        if (amount <= 0) return; int W = c.Width, H = c.Height; var o = new Rgba[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            Rgba p = c.Px[y * W + x]; if (p.A == 0) continue; int ix = (int)(x / cell), iy = (int)(y / cell), bx = 0, by = 0; double best = 1e9, second = 1e9;
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { double u = (ix + a + Hash(ix + a, (iy + b) * 53 + seed)) * cell - x, v = (iy + b + Hash(ix + a, (iy + b) * 53 + seed + 7)) * cell - y, d = Math.Abs(u) + Math.Abs(v) * 1.2; if (d < best) { second = best; best = d; bx = ix + a; by = iy + b; } else if (d < second) second = d; }
            if (Hash(bx, by * 53 + seed + 19) < amount || second - best < amount * 5) continue; Pt go = new Pt((bx + .5) * cell, (by + .5) * cell) - away; double l = Math.Max(1, go.Length), far = drift * (.5 + Hash(bx, by * 53 + seed + 23)); int nx = x + (int)Math.Round(go.X / l * far), ny = y + (int)Math.Round(go.Y / l * far); if (nx >= 0 && ny >= 0 && nx < W && ny < H) o[ny * W + nx] = p;
        }
        Array.Copy(o, c.Px, o.Length);
    }

    /// <summary>A cheap print: the second color slipped down and right, a pale torn lip at the upper left, a coal line round it all.</summary>
    static void Print(PixelCanvas c, PixelCanvas a, Rgba side, int slip, double floor = 9999)
    {
        int w = a.Width, h = a.Height; var o = new PixelCanvas(w, h); bool M(int x, int y) => a.Get(x, y).A > 127;
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (M(x, y)) for (int d = 1; d <= slip; d++) o.Set(x + d, y + d, side);
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (M(x, y)) { Rgba k = a.Px[y * w + x]; o.Px[y * w + x] = !M(x - 1, y - 1) && !M(x, y - 1) && M(x + 1, y + 2) ? Rgba.Lerp(k, Paper, .6) : k; }
        o.Outline(Coal, true); Floor(o, floor); c.Blit(o, 0, 0);
    }

    static void Floor(PixelCanvas c, double y0) { for (int y = Math.Max(0, (int)y0); y < c.Height; y++) for (int x = 0; x < c.Width; x++) c.Erase(x, y); }
    static void Speck(PixelCanvas c, Pt p, Rgba col, int s) { int x = (int)p.X, y = (int)p.Y; c.Rect(x - 1, y - 1, s + 2, s + 2, Coal); c.Rect(x, y, s, s, col); }
    static void Mist(PixelCanvas c, Pt m, double r0, double r1, int n, Rgba col, int seed) { for (int k = 0; k < n; k++) { Pt p = m + new Pt(r0 + Math.Pow(Hash(k, seed), 1.5) * (r1 - r0), 0).Rotate(Hash(k, seed + 1) * 360); int s = k % 5 == 0 ? 2 : 1; c.Rect((int)p.X, (int)p.Y, s, s, col); } }
    static void Small(PixelCanvas c, Pt at, double reach, Action<PixelCanvas, Pt> draw) { int r = (int)reach + 3, ox = (int)at.X - r, oy = (int)at.Y - r; var b = new PixelCanvas(r * 2, r * 2); draw(b, new(at.X - ox, at.Y - oy)); c.Blit(b, ox, oy); }

    static void Shred(PixelCanvas c, Pt p, double deg, double s, Rgba col, int seed) { if (s < 1.4) return; Small(c, p, s * 1.3, (b, o) => { b.Poly([.. Enumerable.Range(0, 5).Select(k => o + new Pt(s * (.6 + Hash(k, seed) * .6), 0).Rotate(k * 72 + deg))], col); b.Rim(0, -1, Rgba.Lerp(col, Paper, .6)); b.Outline(Coal); }); }

    /// <summary>Street junk: 0 nut, 1 can, 2 safety pin, 3 stud, 4 brick, 5 bottle neck, 6 plank, 7 poster shred. s is half its length.</summary>
    static void Junk(PixelCanvas c, int kind, Pt at, double deg, double s)
    {
        if (s < 2.4) { Speck(c, at, Ash, 1); return; }
        Small(c, at, s * 1.5, (b, o) =>
        {
            Pt P(double x, double y) => o + new Pt(x * s, y * s).Rotate(deg);
            switch (kind)
            {
                case 0: b.Poly([.. Enumerable.Range(0, 6).Select(k => o + new Pt(s * .8, 0).Rotate(k * 60 + deg))], Ash); b.Rim(0, 1, Slate); b.Ellipse(o, s * .32, s * .32, Coal); break;
                case 1: b.Poly([P(-.9, -.5), P(.9, -.5), P(.9, .5), P(-.9, .5)], Fur); b.Poly([P(-.5, -.5), P(.5, -.5), P(.5, .5), P(-.5, .5)], Riot); b.Poly([P(-.9, -.4), P(.9, -.4), P(.9, -.1), P(-.9, -.1)], Ash); b.Ellipse(P(.9, 0), s * .2, s * .5, Slate, deg); break;
                case 2: { double r = Math.Max(.8, s * .11); b.Limb(P(-.8, -.3), P(.7, -.3), r, r, Straw); b.Limb(P(-.8, .3), P(.6, .3), r, r, Ash); b.Limb(P(-.8, -.3), P(-1.05, 0), r, r, Straw); b.Limb(P(-1.05, 0), P(-.8, .3), r, r, Straw); b.Limb(P(.75, -.32), P(.75, .32), r * 2, r * 2, Straw); break; }
                case 3: b.Poly([P(-.6, .55), P(0, -1), P(.6, .55)], Ash); b.Poly([P(0, -1), P(.6, .55), P(.1, .55)], Slate); break;
                case 4: b.Poly([P(-1, -.5), P(.7, -.6), P(1, .1), P(.8, .6), P(-.9, .5)], Rust); b.Poly([P(-1, -.5), P(.7, -.6), P(.8, -.2), P(-.95, -.1)], Rgba.Lerp(Rust, Straw, .4)); break;
                case 5: b.Limb(P(-1, 0), P(0, 0), s * .2, s * .24, Toxic); b.Poly([P(-.1, -.3), P(.5, -.6), P(.6, -.1), P(1, .1), P(.5, .6), P(-.1, .3)], Sludge); b.Limb(P(-.9, -.1), P(.4, -.3), .7, .7, Paper); break;
                case 6: b.Poly([P(-1.3, -.2), P(1.1, -.28), P(.9, 0), P(1.3, .22), P(-1.1, .26), P(-1, 0)], Rgba.Lerp(Rust, Slate, .35)); b.Limb(P(-1, -.12), P(.9, -.16), .7, .7, Straw); break;
                default: b.Poly([P(-.9, -.6), P(-.2, -.8), P(.4, -.5), P(1, -.7), P(.8, .5), P(.2, .4), P(-.3, .8), P(-1, .5)], Paper); b.Limb(P(-.5, -.1), P(.5, -.2), Math.Max(.7, s * .1), Math.Max(.7, s * .1), Riot); b.Limb(P(-.4, .3), P(.3, .15), .7, .7, Slate); break;
            }
            b.Outline(Coal, true);
        });
    }

    static void Throw(PixelCanvas c, Pt m, double t, int n, double start, double run, int seed, double fall) { for (int k = 0; k < n; k++) { if (t > .55 + Hash(k, seed) * .45) continue; Pt p = m + new Pt(start + Out(t) * run * (.6 + Hash(k, seed + 1) * .4), 0).Rotate(k * 360.0 / n + Hash(k, seed + 2) * 22) + new Pt(0, t * t * fall); if (k % 3 == 2) Speck(c, p, k % 2 == 0 ? Toxic : Magenta, t < .6 ? 3 : 2); else Junk(c, new[] { 3, 2, 0, 3, 7, 0 }[k % 6], p, k * 47 + t * 300, 6 - t * 3); } }

    /// <summary>Junk thrown up from the floor and falling back in arcs.</summary>
    static void Fountain(PixelCanvas c, Pt m, double t, int n, double wide, double high, int seed, double lead = 0) { for (int k = 0; k < n; k++) { double end = .7 + Hash(k, seed) * .3, u = Math.Min(1, t / end + lead * .3); if (t > end) continue; double q = n == 1 ? 0 : k * 2.0 / (n - 1) - 1; Pt p = new(m.X + q * wide * (.6 + .4 * Out(u)), m.Y - 5 - Math.Sin(.3 + u * 2.6) * high * (.55 + Hash(k, seed + 1) * .45) * (1 - q * q * .3)); if (p.Y < 6) p = new(p.X, 6); Junk(c, new[] { 0, 1, 6, 4, 3, 7, 5, 0, 1, 4, 2 }[k * 7 % 11], p, k * 61 + t * (k % 2 == 0 ? 380 : -380), (5.4 + Hash(k, seed + 3) * 3.2) * (1 - t * .45)); } }

    static void Dust(PixelCanvas c, Pt m, double half, int i, double t, int n, int seed)
    {
        if (t > .92) return; var d = new PixelCanvas(c.Width, c.Height); var balls = new List<(double, double, double)>(); for (int k = 0; k < n; k++) { double s = k % 2 == 0 ? -1 : 1, v = k / (n - 1.0); balls.Add((m.X + s * half * (.3 + v * .5 + Out(t) * .16), m.Y - 3 - Hash(k, seed) * (6 + Out(t) * 14), (4.5 + Hash(k, seed + 1) * 5.5) * (i == 0 ? .85 : 1) * (1 - t * .85))); }
        Cloud(d, balls, i == 0 ? Paper : Ash, i == 0 ? Ash : Fur, Slate); Tatter(d, Math.Max(0, t - .35) * .7, seed + 2, 9, m, t * 4); d.Outline(Coal, true); Floor(d, m.Y + 5); c.Blit(d, 0, 0);
    }

    /// <summary>Torn paper jumping off the floor: jagged blades leaning outwards, lower in the middle so whoever landed there can be seen.</summary>
    static void Crown(PixelCanvas c, Pt m, double half, double tall, int n, int i, Rgba[] back, Rgba[] front, int seed)
    {
        if (tall < 6) return; for (int row = 0; row < (front == null ? 1 : 2); row++)
        {
            var a = new PixelCanvas(c.Width, c.Height); int count = n - row; for (int k = 0; k < count; k++)
            {
                double q = k * 2.0 / (count - 1) - 1, dip = Math.Abs(q) < .34 ? .5 : 1, h = tall * (row == 0 ? 1 : .6) * (1 - q * q * .34) * dip * (.72 + Hash(k, seed + row) * .28), w = half / n * (row == 0 ? 1.15 : 1); Pt f = new(m.X + q * half * .7, m.Y + 2), e = new(m.X + q * half * (1 + row * .04), m.Y - h);
                Rgba[] cols = i == 0 ? Hot : row == 0 ? back : front; Rip(a, z => f + (e - f) * z + new Pt(Math.Sin(z * 3.14) * -q * 5, 0), 0, 1, z => w * (1.02 - z) + .5, cols[..^1], seed + k * 3 + row, 9, q > 0 ? -1 : 1);
            }
            Tatter(a, Math.Max(0, i - 3) * .13, seed + 9 + row, 11, m, i * .7); Print(c, a, i == 0 ? Riot : row == 0 ? back[0] == Magenta ? Bruise : Coal : front[0] == Magenta ? Magenta : Bog, 2, m.Y + 5);
        }
    }

    /// <summary>What was lying there is knocked upright and falls back: sheet metal, planks and bent tin for him who dives into scrap, slabs of the road where stone is true.</summary>
    static void Heap(PixelCanvas c, Pt m, double half, int i, int n, int count, int seed, bool flash, bool stone = false)
    {
        double[] rise = [.8, 1, 1, .92, .8, .64, .48, .32, .18, .08, 0, 0]; double up = rise[Math.Min(11, i * 11 / n)]; if (up < .1) return;
        foreach (int k in Enumerable.Range(0, count).OrderByDescending(k => Math.Abs(k - (count - 1) / 2.0)))
        {
            double q = k * 2.0 / (count - 1) - 1, tall = (18 + Hash(k, seed) * 18) * (Math.Abs(q) < .3 ? .55 : 1) * up, wide = 6 + Hash(k, seed + 1) * (stone ? 6 : 3), lean = q * 52 + (Hash(k, seed + 2) - .5) * 26 + Math.Sign(q) * i * 3; Pt f = new(m.X + q * half * .74, m.Y + 3); Pt P(double x, double y) => f + new Pt(x * wide, -y * tall).Rotate(lean);
            Rgba body = stone ? k % 3 == 0 ? Slate : Iron : (k % 4) switch { 0 => Fur, 1 => Rust, 2 => Slate, _ => Rgba.Lerp(Rust, Slate, .5) }, hi = stone ? Ash : body == Rust ? Straw : Paper; var a = new PixelCanvas(c.Width, c.Height); Pt[] o = [P(-1, 0), P(-.9, .8 + Hash(k, seed + 3) * .2), P(-.1, .84), P(.2, 1), P(.9, .72 + Hash(k, seed + 4) * .2), P(1, 0)];
            a.Poly(o, body); a.Poly([P(.35, 0), P(.35, .86), P(.9, .72), P(1, 0)], Rgba.Lerp(body, Coal, .4)); if (!stone && k % 2 == 0) for (int z = 1; z < 4; z++) a.Limb(P(-.8, z * .22), P(.8, z * .2), .8, .8, Rgba.Lerp(body, Coal, .4)); for (int z = 1; z < 4; z++) a.Limb(o[z], o[z + 1], .9, .9, hi);
            if (flash) a = a.Silhouette(Paper); Print(c, a, flash ? Riot : Bruise, 1, m.Y + 5);
        }
    }

    /// <summary>The floor rips open: a flat zigzag crack to both sides.</summary>
    static void FloorRip(PixelCanvas c, Pt m, double reach, int i, int n, Rgba glow, int seed)
    {
        if (i > n - 3) return; double go = i == 0 ? .8 : 1, thin = 1 - i / (double)n; foreach (int s in new[] { -1, 1 }) foreach (int pass in new[] { 0, 1 }) { Pt at = m; for (int k = 1; k <= 8; k++) { Pt to = new(m.X + s * reach * go * k / 8, m.Y + (k % 2 == 0 ? 0 : 3 + Hash(k, seed) * 3)); double w = 3.2 * thin * (1 - k / 9.5); c.Limb(at, to, w + (pass == 0 ? 1.4 : 0), w * .8 + (pass == 0 ? 1.4 : 0), pass == 0 ? Coal : i < 2 ? Paper : glow); at = to; } }
    }

    static void Scrawl(PixelCanvas c, Func<double, Pt> at, double from, double to, double w, Rgba col, Rgba light, double gone, int seed)
    {
        if (to <= from) return; var a = new PixelCanvas(c.Width, c.Height); for (double q = from; q < to; q += .006) { double z = w * (.5 + .7 * (q - from) / Math.Max(.01, to - from)); a.Ellipse(at(q) + new Pt(2, 2), z, z, col); } for (double q = from; q < to; q += .006) a.Ellipse(at(q), 1.1, 1.1, light); Tatter(a, gone, seed, 8, at(0), 2); a.Outline(Coal, true); c.Blit(a, 0, 0);
    }

    /// <summary>The flask of the battle HUD. s 1 is 13 px high.</summary>
    static void Flask(PixelCanvas c, Pt at, double deg, double s, Rgba top, Rgba low, bool flash)
    {
        if (s < .6) return; Small(c, at, 13 * s, (b, o) =>
        {
            Pt P(double x, double y) => o + new Pt(x * s, y * s).Rotate(deg); b.Limb(P(0, -6), P(0, -1), 1.7 * s, 1.7 * s, Cream); b.Ellipse(P(0, 2.4), 5.2 * s, 5 * s, (_, _) => top); b.Poly([P(-5, 2.6), P(5, 2.6), P(3.2, 6.6), P(-3.2, 6.6)], low); b.Limb(P(-2.6, .6), P(-1.8, -.6), .8 * s, .8 * s, Paper); b.Limb(P(-1.6, -7), P(1.6, -7), 1.3 * s, 1.3 * s, Gold); if (flash) { var w = b.Silhouette(Paper); b.Blit(w, 0, 0); } b.Outline(Coal, true);
        });
    }

    /// <summary>A, sprayed with one arm movement, breaking out of its circle.</summary>
    static void CircledA(PixelCanvas c, Pt m, double r, double w, double deg, Rgba col, int seed, Rgba? letter = null, double tall = 1.08)
    {
        Pt P(double x, double y) => m + new Pt(x * r, y * r).Rotate(deg); double z = w / 2; Pt last = default;
        for (int k = 0; k <= 40; k++) { double g = (-70 + k * 9.4) * Math.PI / 180, wob = 1 + (Saw(k * .3, seed) - .5) * .09; Pt p = P(Math.Cos(g) * wob * .94, Math.Sin(g) * wob * .94); if (k > 0) c.Limb(last, p, z * (.75 + Saw(k * .5, seed + 1) * .5), z, col); last = p; }
        if (letter is { } over) { col = over; z *= 1.25; for (int k = 0; k < 2; k++) foreach (var (p, q) in new[] { (P(-.8, tall), P(0, -tall)), (P(0, -tall), P(.76, tall)), (P(-1.22, .34), P(1.2, .22)) }) c.Limb(p, q, z * .7 + (k == 0 ? 1.4 : 0), z * 1.1 + (k == 0 ? 1.4 : 0), k == 0 ? Bruise : over); return; }
        c.Limb(P(-.68, 1.02), P(.04, -1.12), z * .8, z * 1.15, col); c.Limb(P(.04, -1.12), P(.62, 1.06), z * 1.15, z * .8, col); c.Limb(P(-1.14, .3), P(1.12, .2), z * .75, z, col);
    }

    /// <summary>The face of icon_punk (Tools/UiForge/Icons.cs): torn ear with a safety pin, mohawk, a scar over a narrowed eye, long snout, buck teeth, spiked collar.</summary>
    static void Head(PixelCanvas c, Pt m, double s, double deg, bool collar = true)
    {
        Pt P(double x, double y) => m + new Pt((x - .5) * s, (y - .5) * s).Rotate(deg); void Dot(double x, double y, double rx, double ry, Rgba k, double d = 0) => c.Ellipse(P(x, y), rx * s, ry * s, k, d + deg); void Bar(double x, double y, double x2, double y2, double a, double b, Rgba k) => c.Limb(P(x, y), P(x2, y2), Math.Max(.7, a * s), Math.Max(.7, b * s), k); void Shape(Rgba k, params double[] v) { var o = new List<Pt>(); for (int i = 0; i < v.Length; i += 2) o.Add(P(v[i], v[i + 1])); c.Poly(o, k); }
        Rgba wine = Rgba.Hex("A8124E"), light = Rgba.Hex("9A9AAA");
        double[] sx = [.16, .24, .36, .5, .63], sy = [.2, .05, -.03, 0, .12], bx = [.26, .31, .4, .5, .58]; for (int k = 0; k < 5; k++) { Shape(wine, bx[k] - .09, .42, sx[k], sy[k], bx[k] + .1, .4); Shape(Mohawk, bx[k] - .05, .42, sx[k] + .012, sy[k] + .03, bx[k] + .09, .4); }
        if (collar) Bar(.3, .83, .6, .86, .075, .065, Coal); if (collar) for (int k = 0; k < 4; k++) Shape(Ash, .26 + k * .1, .84, .28 + k * .105, .99, .35 + k * .1, .85);
        Dot(.42, .55, .25, .23, Slate); Dot(.45, .52, .24, .2, Fur); Bar(.58, .56, .87, .63, .15, .055, Fur); Bar(.54, .74, .76, .77, .07, .035, Slate); Shape(Coal, .56, .69, .9, .685, .78, .75, .58, .74); Bar(.6, .48, .86, .585, .03, .02, light);
        Shape(Paper, .765, .68, .815, .68, .805, .78, .77, .78); Shape(Paper, .825, .68, .875, .675, .86, .77, .828, .775); Shape(Ash, .62, .69, .665, .69, .64, .735); Dot(.915, .6, .045, .04, Skin); // teeth, nose
        Dot(.24, .42, .155, .165, Slate, -20); Dot(.24, .43, .1, .115, Skin, -20); Shape(Coal, .07, .3, .17, .37, .09, .42); Bar(.13, .5, .2, .6, .016, .016, Straw); Bar(.2, .6, .15, .62, .016, .016, Straw); Bar(.15, .62, .1, .52, .012, .012, Straw); // torn ear, pin
        Shape(Coal, .47, .43, .72, .53, .66, .59, .5, .55); Shape(Paper, .53, .485, .69, .54, .645, .57, .54, .545); Dot(.625, .537, .026, .03, Mohawk); Bar(.46, .4, .73, .51, .026, .018, Coal); Bar(.6, .37, .54, .62, .011, .011, Skin); // brow, eye, scar
    }
}

public static partial class Mock
{
    /// <summary>The punk set at game scale on a dark street and on a lit wall, with Funky for size (punk*.png), every frame of each effect (sheet_*.png), all emblems side by side (marks.png), and a check that wreck_street has no holes.</summary>
    public static void Punk(string root, string outDir, List<Effect> all, string only)
    {
        var fx = all.ToDictionary(e => e.Name); const int floor = 190; Directory.CreateDirectory(outDir);
        Rgba Street(int x, int y) => y > floor ? Rgba.Hex(y < floor + 3 ? "5C5C6A" : Mod(x + y / 9 * 17, 34) < 1 || y % 9 == 0 ? "15151A" : "202027") : Rgba.Hex(y % 14 < 1 || Mod(x + y / 14 % 2 * 15, 30) < 1 ? "1D1922" : y < 60 ? "261F30" : "2E2638");
        Rgba Lit(int x, int y) => y > floor ? Rgba.Hex(y < floor + 3 ? "C7C7D1" : "5C5C6A") : Rgba.Hex(y % 14 < 1 || Mod(x + y / 14 % 2 * 15, 30) < 1 ? "7A6E66" : "9A8C80"); double Mod(double a, double b) => Draw.Mod(a, b);
        void Put(PixelCanvas c, string name, int frame, double x, double y) { Effect e = fx[name]; PixelCanvas f = e.Frames[Math.Min(frame, e.Frames.Count - 1)]; c.Blit(f, (int)x - e.PivotX, (int)y - (f.Height - e.PivotY)); }
        void Who(PixelCanvas c, string clip, int frame, int x, int up = 0, bool flip = false) { PixelCanvas s = Load(Path.Combine(root, "Assets", "Art", "Characters", "funky", $"funky_{clip}.png")); int h = s.Height, w = h * 4 / 3; var o = new PixelCanvas(w, h); for (int y = 0; y < h; y++) for (int q = 0; q < w; q++) o.Px[y * w + q] = s.Get(Math.Min(frame, s.Width / w - 1) * w + q, y); c.Blit(o, x - w / 2, floor - h + 8 - up, flip); }
        void Row(PixelCanvas c, string name, int[] frames, int x0, int step, double up, string clip, int pose, double dx = 0) { for (int k = 0; k < frames.Length; k++) { int x = x0 + k * step; Who(c, clip, pose, x); Put(c, name, frames[k], x + dx, floor - up); } }
        Action<PixelCanvas>[] scenes =
        [
            c => { Put(c, "mark_punk_rat", 2, 44, floor - 80); Who(c, "quick_draw", 3, 70); Put(c, "dirt_kick", 1, 84, floor - 24); Who(c, "quick_draw", 3, 220); Put(c, "sneak_stab", 1, 270, floor - 30); Put(c, "hit_punk", 1, 390, floor - 40); Put(c, "hit_punk", 3, 500, floor - 40); Put(c, "sneak_stab", 3, 590, floor - 30); },
            c => { Row(c, "gnaw_flurry", [0, 1, 2], 60, 110, 30, "rake", 3, 10); Row(c, "dive_whirl", [0, 3], 410, 150, 32, "cyclone", 4); },
            c => { Row(c, "dive_crash", [0, 1, 4], 90, 170, 0, "land", 0); Put(c, "hat_fuse", 0, 520, floor - 40); Put(c, "hat_fuse", 1, 590, floor - 40); },
            c => { Who(c, "dodge", 2, 190); Put(c, "riot_dash_a", 1, 105, floor - 28); Who(c, "dodge", 2, 400); Put(c, "riot_dash_b", 1, 315, floor - 34); Who(c, "cyclone", 3, 550); Put(c, "riot_spin", 1, 550, floor - 34); },
            c => { Row(c, "hat_blast", [0, 1], 150, 300, 0, "idle", 0); },
            c => { Row(c, "hat_blast", [3, 6], 150, 300, 0, "idle", 0); },
            c => { Who(c, "rake", 3, 60); Put(c, "riot_butt", 1, 90, floor - 38); Who(c, "dodge", 2, 260); Put(c, "scurry_blur", 1, 262, floor - 22); Put(c, "scurry_ready", 1, 330, floor - 50); Who(c, "hurt", 0, 390); Put(c, "flask_stolen", 3, 400, floor - 44); Who(c, "idle", 0, 500); Put(c, "flask_back", 3, 510, floor - 44); Put(c, "flask_back", 5, 590, floor - 44); },
            c => { Put(c, "lid_clang", 1, 40, floor - 24); Who(c, "idle", 0, 140); Put(c, "bin_burst", 2, 140, floor); Put(c, "caught_burst", 1, 270, floor - 60); Put(c, "caught_burst", 3, 390, floor - 60); Who(c, "rake", 3, 520); Put(c, "rat_slash", 1, 530, floor - 40); },
            c => { Row(c, "rat_flurry", [1, 4], 70, 130, 36, "rake", 3); Who(c, "land", 0, 340); Put(c, "rat_slam", 1, 340, floor); Put(c, "gum_pop", 0, 440, floor - 60); Put(c, "gum_pop", 2, 480, floor - 60); Put(c, "sludge_splash", 1, 570, floor); },
            c => { Row(c, "underdog_aura", [0, 2, 4, 6], 70, 110, 0, "idle", 0); Put(c, "rat_slam", 4, 550, floor); }
        ];
        if (only == "" || only == "scenes") for (int i = 0; i < scenes.Length; i++) { var sheet = new PixelCanvas(640, 440); int row = 0; foreach (var back in new Func<int, int, Rgba>[] { Street, Lit }) { var c = new PixelCanvas(640, 220); for (int y = 0; y < 220; y++) for (int x = 0; x < 640; x++) c.Px[y * 640 + x] = back(x, y); scenes[i](c); sheet.Blit(c, 0, row); row += 220; } sheet.Upscale(2).SavePng(Path.Combine(outDir, $"punk{i}.png")); }
        foreach (Effect e in all)
        {
            if (only is not ("" or "scenes") && !e.Name.Contains(only)) continue; int w = e.Frames[0].Width + 4, h = e.Frames[0].Height + 4, per = Math.Clamp(960 / w, 1, e.Frames.Count), rows = (e.Frames.Count + per - 1) / per; var o = new PixelCanvas(per * w, rows * h); o.Fill(CorePalette.Ink);
            for (int i = 0; i < e.Frames.Count; i++) { int x = i % per * w, y = i / per * h; o.Rect(x, y, w - 4, h - 4, Rgba.Hex("2E2638")); o.Blit(e.Frames[i], x, y); } o.Upscale(w > 640 ? 1 : 2).SavePng(Path.Combine(outDir, $"sheet_{e.Name}.png"));
        }
        var marks = new PixelCanvas(7 * 92, 92); marks.Fill(Rgba.Hex("2E2638")); int at = 0; foreach (string n in new[] { "funky", "metal_goat", "synth_hawk", "kurt_crowbain", "bass_peacock", "mc_bamboo" }) { PixelCanvas s = Load(Path.Combine(root, "Assets", "Art", "VFX", $"mark_{n}.png")); for (int y = 0; y < 88; y++) for (int x = 0; x < 88; x++) marks.Set(at * 92 + x + 2, y + 2, s.Get(2 * 88 + x, y)); at++; } marks.Blit(fx["mark_punk_rat"].Frames[2], at * 92 + 2, 2); marks.Upscale(2).SavePng(Path.Combine(outDir, "marks.png"));
        PixelCanvas f = fx["wreck_street"].Frames[0]; int holes = 0; for (int y = 120; y < 560; y++) for (int x = 0; x < 704; x++) if (f.Get(x, y).A < 255) holes++; Console.WriteLine($"wreck_street: {holes} holes in the part that must cover the screen");
        foreach (Effect e in all) for (int i = 0; i < e.Frames.Count; i++) { PixelCanvas p = e.Frames[i]; int x0 = 999, x1 = -1, y0 = 999, y1 = -1; for (int y = 0; y < p.Height; y++) for (int x = 0; x < p.Width; x++) if (p.Get(x, y).A > 0) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); } bool cut = x0 == 0 || y0 == 0 || x1 == p.Width - 1 || y1 == p.Height - 1; if (i == 1 || cut) Console.WriteLine($"{e.Name} {i}: {x1 - x0 + 1}x{y1 - y0 + 1} in {p.Width}x{p.Height}, x {x0 - e.PivotX}..{x1 - e.PivotX + 1}, up {p.Height - e.PivotY - y0}{(cut ? "  TOUCHES THE EDGE" : "")}"); }
    }
}

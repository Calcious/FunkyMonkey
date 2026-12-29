using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>Punk Rat. The bin rattles, the bin explodes, and there he is with his foot on it and his tongue out.</summary>
public sealed class IntroPunk : Intro
{
    static readonly Rgba Nk = Rgba.Hex("0B0B10"), Coal = Rgba.Hex("1A1A20"), Iron = Rgba.Hex("3D3D46"), Slate = Rgba.Hex("5C5C6A"), FurC = Rgba.Hex("7E7E8F"), Ash = Rgba.Hex("C7C7D1"), Pink = Rgba.Hex("FF2E7A"), Riot = Rgba.Hex("A020F0"), RiotHi = Rgba.Hex("CE8CFF"), RiotLo = Rgba.Hex("5A1890"), Toxic = Rgba.Hex("00FF7A"), ToxicLo = Rgba.Hex("0A8A4C"), Straw = Rgba.Hex("F0E68C"), RustC = Rgba.Hex("B5532A"), RustLo = Rgba.Hex("6E3020"), White = Rgba.Hex("FFFFFF"), Bone = Rgba.Hex("FFF8E0");
    static readonly Ramp Fur = Ramp.Of("1C1C26", "565664", "8A8A9B", "B9B9C6", "E6E6EE"), FurFar = Ramp.Of("14141C", "3A3A46", "5C5C6A", "7E7E8F", "A0A0AE"), Pale = Ramp.Of("2B2B34", "8E8E9C", "B8B8C4", "DCDCE4", "FFFFFF"), Leather = Ramp.Of("07070B", "14141A", "26262F", "454552", "8A8A9B"), LeatherFar = Ramp.Of("07070B", "0E0E13", "1A1A20", "2B2B34", "5C5C6A"), Lining = Ramp.Of("1E0834", "4A1478", "8A22D8", "B44CFF", "DCA8FF"), Jeans = Ramp.Of("08080E", "22242F", "3B3E50", "5E6278", "8E92A8"), JeansFar = Ramp.Of("08080E", "17181F", "282A36", "3D4052", "5C5C6A"),
        Skin = Ramp.Of("3A1C28", "8E5662", "C98890", "EEB4B0", "FFDCD4"), SkinFar = Ramp.Of("2A141E", "6A3E4A", "95606A", "C08088", "E0A8A4"), Mohawk = Ramp.Of("4A0A28", "AE145C", "FF2E7A", "FF74A8", "FFC2D8"), Tin = Ramp.Of("0C0C12", "3D3D46", "74748A", "B4B4C2", "FFFFFF"), Shoe = Ramp.Of("07070B", "2A1240", "4A1E74", "6E34A8", "A060E0"), Sole = Ramp.Of("1A1A20", "8E8E9C", "DCDCE4", "F0F0F6", "FFFFFF"), Tongue = Ramp.Of("5A1028", "C03A64", "F0688E", "FF9CB4", "FFD0DC"), Bin = Ramp.Of("0C0C12", "34343E", "585866", "8C8C9C", "D0D0DA");

    sealed class Rat : Boss
    {
        public const double K = 2.85, S = 1.4; public Pt Hip = new(150, 230), HeadD = new(0, 0), FootN = new(112, 304), FootF = new(196, 304), HandN = new(110, 170), HandF = new(214, 180), LidAt = new(-1, 0);
        public double Lean = 6, HeadRot = 0, EN = 1, EF = 1, TiltN = 0, TiltF = 0, Blade = 230, LidS = .86, LidA = 0, LidT = 0, HairA = 0, Drag = 0, Lift = 0, TailA = 170, Curl = 90, Wave = 24, TailP = 0, TailL = 1, Drop = 0; public int Mouth = 0, Eye = 1; public bool HasLid = true, HasSword = true, OpenN, OpenF, BladeBehind;
        Boss Bd() => At(Hip, Lean, K); public Pt T(double x, double y) { Bd(); return X(x, y); } Pt M(double x, double y) => T(x, y) + P(-Drag, -Lift) * K; Pt Neck => T(2, -20) + HeadD; Pt ShN => T(-3.4, -16.5); Pt ShF => T(7, -15.5);
        public void Tail()
        {
            var c = new List<Pt> { T(-6, 1) }; const int n = 26; for (int i = 1; i <= n; i++) { double t = i / (double)n, d = TailA + Curl * Math.Pow(t, 1.25) + Wave * Math.Sin((TailP - t * .95) * 6.283) * (.15 + t); Pt q = c[^1] + Dir(d, 7.4 * TailL); if (q.Y > Ground - 7) q = P(c[^1].X + (Math.Cos(d / 57.3) >= 0 ? 7 : -7) * TailL, Ground - 7); q = P(Math.Clamp(q.X, 6, 312), Math.Max(6, q.Y)); c.Add(q); }
            Add(Mat.Skin, Skin.Line, t => { t.Ribbon(c, 9, 8.6, 7.4, 6, 4.4, 2.2).Vol(Skin, 5); for (int i = 1; i < n; i++) foreach (double z in new[] { 0.0, .5 }) { Pt u = Unit(c[i + 1] - c[i - 1]), v = Norm(u), m = Mix(c[i], c[i + 1], z); t.Bend(Skin.Dark, m - v * 9, m + u * 1.6, m + v * 9); } });
        }
        public void Leg(bool far)
        {
            Ramp r = far ? JeansFar : Jeans, f = far ? FurFar : Fur; Pt hip = T(far ? 3 : -3, 1), foot = far ? FootF : FootN; double rot = far ? TiltF : TiltN; Pt ank = foot + (P(-2, -6) * K).Rotate(rot); var (kn, _) = Ik(hip, ank, 15 * K, 14 * K, -1);
            At(foot, rot, K); Is = Mat.Skin; Ball(far ? SkinFar : Skin, 3, 8.6, -2, 2.4, 2.1).Ball(far ? SkinFar : Skin, 3, 7.4, -3.4, 1.8, 1.6); Is = Mat.Cloth; Hard(far ? LeatherFar : Shoe, 6, -5.4, -1, -5.6, -8, -2, -8.6, .6, -8, 5, -5, 7.4, -4, 7, -1); Hard(far ? Tin.Down : Sole, 3, -6.2, -2, 8.6, -2, 9, .2, -6, .2); Hard(far ? Tin.Down : Sole, 3, 4.4, -5.6, 8.4, -4.2, 8.8, -1.4, 4.6, -1.4); Line(Slate, -6, -.8, 8.6, -.8); foreach (double x in new[] { .2, 1.8, 3.4 }) Band(far ? Slate : White, .3, x - 1, -7.2 + x * .7, x + .8, -6 + x * .8); Spot(far ? Slate : White, -2.4, -4.8, 1.3, 1.3).Spot(far ? Coal : Riot, -2.4, -4.8, .6, .6);
            Pt u = Unit(ank - kn), n = Norm(u), a0 = Unit(kn - hip), an = Norm(a0);
            Add(Mat.Fur, f.Line, t => t.Ribbon([kn, ank], 9, 7).Vol(f, 5));
            Add(Mat.Pants, r.Line, t =>
            {
                t.Ribbon([hip, Mix(hip, kn, .5), kn + a0 * 2, Mix(kn, ank, .34)], 17, 15, 12.6, 10); t.Shape([Mix(kn, ank, .3) - n * 10, Mix(kn, ank, .3) + n * 10, Mix(kn, ank, .52) + n * 9, Mix(kn, ank, .4) + n * 4, Mix(kn, ank, .56), Mix(kn, ank, .42) - n * 4, Mix(kn, ank, .5) - n * 9]).Vol(r, 8);
                Pt h = kn - n * 1; t.Paint([h - n * 11 - u * 7, h - n * 3 - u * 10, h + n * 6 - u * 8, h + n * 8 + u * 4, h + n * 1 + u * 8, h - n * 9 + u * 6], f.Mid); t.Paint([h - n * 8 - u * 3, h - n * 1 - u * 6, h + n * 4 - u * 4, h + n * 1 + u * 2], f.Light); for (int i = 0; i < 4; i++) t.Bend(far ? Slate : Ash, h - n * 11 + u * (i * 4 - 6), h + u * (i * 4 - 4.6), h + n * 8 + u * (i * 4 - 7));
                t.Bend(r.Dark, Mix(hip, kn, .2) + an * 4, Mix(hip, kn, .6) + an * 6, Mix(hip, kn, .85) + an * 3); t.Bend(r.Light, Mix(hip, kn, .15) - an * 7, Mix(hip, kn, .5) - an * 7, Mix(hip, kn, .8) - an * 6); foreach (double k in new[] { .34, .46 }) { Pt m = Mix(hip, kn, k); t.Bend(far ? Slate : Ash, m - an * 5, m + a0 * 2, m + an * 1); }
            });
            // cloth strips wound round the shin
            for (int i = 0; i < 4; i++) { Pt m = Mix(kn, ank, .54 + i * .14); Add(Mat.Cloth, Nk, t => t.Ribbon([m - n * 8 - u * 2, m + u * 1, m + n * 8 + u * 2], 3.4, 3.6, 3.4).Vol(far ? Tin.Down : Pale, 2)); }
        }
        public void Trunk()
        {
            Add(Mat.Cloth, Lining.Line, t => t.Shape([T(-9, -8), T(-2, -4), M(-3, 10), M(-5, 7), M(-8, 13), M(-10, 7), M(-15, 9), T(-10, -2)]).Vol(Lining, 6));
            Add(Mat.Fur, Fur.Line, t => { t.Shape([T(-3, -21), T(-9, -15), T(-9, -5), T(-6, 3), T(5, 4), T(8, -4), T(9.6, -12), T(6, -20)], true).Vol(Fur, 10); t.Paint([T(3, -22), T(10, -21), T(13, -4), T(6, 4), T(1, 3), T(3, -4), T(1, -7), T(4, -10), T(2, -13), T(4, -16)], Pale.Mid); foreach (var (x, y) in new[] { (6.0, -14.0), (6, -10.4), (5.4, -7) }) t.Bend(Pale.Dark, T(x - 2, y - .6), T(x, y + .8), T(x + 2.4, y + .6)); t.Bend(Pale.Light, T(5, -17), T(6.6, -15.6), T(8, -16)); });
            Bd(); Is = Mat.Pants; Hard(Jeans, 6, -8.4, -1.4, 7.6, -.6, 7.4, 6, .4, 9, -7.4, 6.4); Is = Mat.Cloth; Hard(Leather, 3, -8.8, -2.2, 7.8, -1.2, 7.8, 1.6, -8.8, .8); for (int i = 0; i < 6; i++) Spot(Ash, -7 + i * 1.9, -.6 + i * .12, .62, .62); Is = Mat.Gold; Hard(Tin, 2, 4, -1.8, 8, -1.6, 8, 2, 4, 1.8); Spot(Coal, 6, .1, .9, .9);
            Add(Mat.Cloth, Leather.Line, t => { t.Shape([T(6, -20.4), T(10.6, -15), T(11, -5), M(12, 4), M(10, 3), M(8.6, 6.4), T(8, -5), T(7, -14)]).Vol(Leather, 5); t.Band(Lining.Mid, 1.4, T(6.8, -19), T(7.8, -13), T(8.6, -4), M(9, 4)); });
            Add(Mat.Cloth, Leather.Line, t =>
            {
                Pt[] lap = [T(3, -21), T(3.6, -14), T(2.4, -7), T(1, -1), M(.4, 8)]; t.Shape([T(3, -21.5), T(-4, -21.5), T(-10, -16), T(-11, -7), T(-10.4, 0), M(-14, 8), M(-10, 6), M(-8, 11), M(-5, 7), M(-2.6, 11), lap[4], lap[3], lap[2], lap[1]]).Vol(Leather, 8); t.Bend(Leather.Light, T(-6, -14), T(-7, -6), M(-7.6, 5)).Bend(Leather.Dark, T(-3, -10), T(-4, -2), M(-4.6, 6));
                t.Band(Lining.Mid, 1.9, [.. lap.Select(q => q - P(1.6, 0))]); t.Bend(Lining.Light, [.. lap.Select(q => q - P(.8, 0))]); var c = Curve(lap, 5); for (int i = 1; i < c.Count - 1; i += 3) { Pt q = c[i] - P(7, 0); t.Spot(q, 2, 2, Slate); t.Dot(q - P(1, 1), White, 2); }
                foreach (var (x, y) in new[] { (-8.6, -5.0), (-6.2, -4.2), (-8.4, -2), (-6, -1.4), (-8.6, 1.2), (-6.2, 1.8) }) { t.Spot(T(x, y), 2, 2, Slate); t.Dot(T(x, y) - P(1, 1), White, 2); } t.Band(Toxic, 1, T(-5, -9.4), T(-3.6, -7.2), T(-2, -10.4)); t.Band(Riot, 1.2, T(-9, -10), T(-5.6, -8.6));
            });
            // chain
            Pt a = T(-7, 3), b = T(4, 3), m = Mix(a, b, .5) + P(-Drag * 3, 26); Add(Mat.Metal, default, t => { var c = Curve([a, m, b], 8); for (int i = 0; i < c.Count - 1; i++) { Pt u = Unit(c[Math.Min(i + 1, c.Count - 1)] - c[Math.Max(0, i - 1)]); t.Ribbon([c[i] - u * 2, c[i] + u * 2], i % 2 == 0 ? 2.6 : 1.5, i % 2 == 0 ? 2.6 : 1.5); } t.Vol(Tin, 2); });
            // spiked collar
            foreach (var (x, y, dx, dy) in new[] { (-5.4, -20.6, -5.4, -3.0), (-2.6, -19, -3.6, 4.4), (.8, -18, -.8, 6), (4.2, -18, 1.4, 6), (7.4, -19.4, 4.4, 4.6) }) Add(Mat.Metal, Nk, t => t.Shape([T(x - 1.5, y), T(x + dx, y + dy), T(x + 1.5, y)]).Vol(Tin, 2)); Bd(); Is = Mat.Cloth; Tube(Leather, 4, [2.1, 2.3, 2], -6.6, -21.4, 1, -19, 8.8, -20.8); foreach (double x in new[] { -4.4, -.8, 2.8, 6.2 }) Spot(Ash, x, -19.6 - Math.Abs(x - 1) * .2, .8, .8).Dots(White, 1, x - .2, -20 - Math.Abs(x - 1) * .2);
        }
        public void HeadPart()
        {
            Boss Hd() => At(Neck, HeadRot, S, new(34, 69)); Hd(); Is = Mat.Fur;
            Ball(FurFar, 6, 62, 21, 8, 11, 18).Spot(SkinFar.Dark, 63, 22, 4.8, 7.6);
            foreach (var (x, y, a0, len, w) in new[] { (57.0, 34.0, -52.0, 30.0, 6.0), (50, 30, -70, 44, 7), (12, 52, -172, 26, 6), (16, 42, -148, 38, 7), (24, 33, -125, 46, 7.6), (33, 30, -105, 54, 8), (42, 29, -88, 54, 8) })
            { double a = HeadRot + a0 + HairA * .6; Hd(); Pt b = X(x, y + 4), m = b + Dir(a, len * .5 * S), e = m + Dir(a + HairA * .7, len * .56 * S); Pt v = Dir(a + 90); double q = w * S; Add(Mat.Skin, Mohawk.Line, t => { t.Shape([b - v * q, m - v * q * .62, e, m + v * q * .62, b + v * q]).Vol(Mohawk, 6); t.Bend(Mohawk.Dark, b + v * q * .3, Mix(b, m, .8) + v * q * .3, Mix(m, e, .5) + v * q * .06).Bend(Mohawk.Hi, b - v * q * .45, m - v * q * .3, Mix(m, e, .6) - v * q * .04); }); }
            Hd(); double d = Drop; Is = Mat.Fur;
            // jaw, and everything that hangs out of it
            Soft(Fur, 7, 42, 58, 48, 69 + d * .4, 60, 74 + d, 74, 72 + d, 80, 65 + d * .8, 72, 57); Flat(Rgba.Hex("4A0E20"), 46, 60, 51, 67 + d * .3, 62, 71 + d * .9, 74, 69 + d * .9, 80, 59); if (Mouth != 2) Blob(Rgba.Hex("D8486A"), 54, 68 + d * .4, 62, 65 + d * .5, 71, 66 + d * .7, 69, 70 + d * .9, 62, 71 + d * .9); foreach (var (x, y) in new[] { (55.0, 68.6 + d * .5), (61, 71 + d * .9), (67, 71 + d * .9), (73, 69 + d * .9) }) Flat(Bone, x - 1.8, y + 1, x, y - 4, x + 2, y + 1);
            if (Mouth == 2) { Is = Mat.Skin; Pt r0 = X(60, 66 + d * .5), r1 = X(70, 68 + d * .9), r2 = X(78, 80 + d), r3 = X(77, 98 + d); Add(Mat.Skin, Nk, t => { t.Ribbon([r0, r1, r2, r3], 7, 8.4, 9.4, 6.4).Vol(Tongue, 5); t.Band(Tongue.Dark, .9, Mix(r0, r1, .4), r1, r2 - P(1, 0), Mix(r2, r3, .6)); t.Bend(Tongue.Hi, r1 + P(-3, 7), r2 + P(-6, 0), Mix(r2, r3, .7) + P(-4, 0)); t.Spot(Mix(r2, r3, .5), 2.6, 2.6, Nk).Spot(Mix(r2, r3, .5), 1.8, 1.8, Ash); }); }
            Hd(); Is = Mat.Fur; Hard(Fur, 6, 15, 46, 7, 58, 14, 58, 9, 67, 19, 66, 20, 75, 32, 70); Soft(Fur, 12, 14, 50, 20, 36, 34, 27, 50, 26, 63, 34, 76, 43, 89, 47, 93, 53, 88, 60, 72, 62, 58, 64, 44, 69, 26, 69);
            Blob(Fur.Light, 62, 51, 74, 47, 87, 50, 88, 55, 72, 58, 58, 60).Flat(Fur.Mid, 60, 58, 88, 55, 87, 59, 70, 61, 57, 63); foreach (var (x, y) in new[] { (26, 58), (31, 63), (39, 62), (33, 54), (43, 57), (22, 62) }) Bend(Fur.Dark, x, y, x - 1, y + 3, x - 3.4, y + 5); foreach (var (x, y) in new[] { (69, 43), (73, 44), (77, 46) }) Bend(Fur.Dark, x, y, x + 2, y + 1, x + 4, y + 3); Band(Fur.Hi, .5, 36, 31, 44, 28.6, 54, 29.4);
            Pt[] n1 = Q(-4, 20, 14, 32, -2, 36), n2 = Q(19, 12, 23.4, 29, 31, 14); Pt[] rim = Q(14, 38, 15, 31, 21, 28); Add(Mat.Fur, Fur.Line, t => { t.Disc(X(21, 38), 14 * S, 16.5 * S, HeadRot - 20).Vol(Fur, 8); t.Spot(X(22.4, 39.4), 10 * S, 12.6 * S, Skin.Dark, HeadRot - 20).Spot(X(21.6, 38.6), 8.8 * S, 11.2 * S, Skin.Mid, HeadRot - 20).Spot(X(25, 43), 5 * S, 6.6 * S, Skin.Dark, HeadRot - 20).Bend(Skin.Light, rim); t.Cut(n1).Cut(n2); });
            // two tears in the ear, a pin, a stud
             Band(Straw, .7, 5, 44, 11, 50, 14, 52).Band(Straw, .5, 5, 46.4, 10, 52, 14, 52).Spot(Straw, 6, 45, 2.4, 2.4).Spot(Nk, 6, 45, 1, 1).Spot(Tin.Hi, 10, 40, 1.6, 1.6);
            // eye and brow
            if (Eye == 1) Flat(Nk, 45, 37, 64, 45, 62, 52, 53, 53.4, 46, 47).Flat(Bone, 47, 40, 62, 46, 60, 50.6, 53, 51.4, 48, 46).Spot(Pink, 56.4, 46.8, 3.5, 3.9).Spot(Nk, 57, 47, 1.4, 2.7).Dots(White, 2, 54.4, 45).Flat(Nk, 41, 31, 65, 41, 65.4, 46, 44, 38.4).Line(Fur.Light, 43, 31, 64, 40);
            else if (Eye == 2) Spot(Nk, 55, 45, 9.6, 9.6).Spot(Bone, 55, 45, 8, 8).Spot(Pink, 57, 45, 3.2, 3.2).Spot(Nk, 57.4, 45, 1.5, 1.5).Dots(White, 2, 54, 42).Band(Nk, 1.2, 44, 31, 54, 29, 63, 32);
            else Band(Nk, 1.2, 45, 48, 50, 42.4, 56, 42, 62, 47.6).Band(Fur.Dark, .6, 47, 50, 53, 52, 60, 50).Band(Nk, 1.4, 43, 36, 52, 34.4, 62, 38);
            Band(Fur.Dark, .5, 49, 55.4, 54, 56.6, 60, 55); Band(Skin.Light, .8, 52, 27, 50, 34).Line(Skin.Dark, 53.4, 27, 51.4, 34).Band(Skin.Light, .8, 47, 50, 44, 60).Line(Skin.Dark, 48.4, 51, 45.4, 61).Line(Skin.Dark, 49, 55, 43, 53);
            Is = Mat.Skin; Ball(Skin, 4, 91, 49, 4.6, 4.2).Spot(Nk, 92.6, 50.6, 1.5, 1.2).Dots(White, 2, 88.6, 46.6); Band(Nk, .8, 87, 59.6, 72, 62.4, 58, 64.6, 48, 62.6, 43, 56.4); foreach (var (x, y) in new[] { (53.0, 64.6), (60, 65), (67, 64) }) Flat(Bone, x - 2, y, x + 2, y, x, y + 5);
            Is = Mat.Metal; Hard(Ramp.Of("0B0B10", "D8CDB0", "FFF8E0", "FFFFFF", "FFFFFF"), 3, 76, 60, 87.4, 58, 87, 72, 77.4, 73); Band(Slate, .5, 82, 60, 82, 72); Line(Pale.Dark, 86, 61, 85.6, 71); foreach (var (x, y, x1, y1) in new[] { (70, 55, 60, 50), (72, 57, 59, 57), (74, 58, 63, 64) }) Line(Pale.Light, x, y, x1, y1); Dots(Fur.Dark, 2, 70, 54, 74, 55, 78, 53);
            if (Mouth == 3) { Pt c = X(91, 72); Add(Mat.Glow, Rgba.Hex("AE145C"), t => { t.Disc(c + P(12, 0), 21, 21).Vol(Ramp.Of("AE145C", "FF6AA8", "FF8CC0", "FFB0D4", "FFE0EE"), 9); t.Spot(c + P(4, -9), 5, 3.4, White, -40); t.Dot(c + P(20, 10), White, 2); }); }
        }
        public void Arm(bool far)
        {
            Ramp r = far ? FurFar : Fur, k = far ? SkinFar : Skin; Pt s = far ? ShF : ShN, h = far ? HandF : HandN; Pt e; (e, h) = Ik(s, h, 13.4 * K, 13 * K, far ? EF : EN); if (far) HandF = h; else HandN = h; Pt u = Unit(h - e), n = Norm(u); double a = Ang(default, u); Pt F(double x, double y) => h + (P(x, y) * K).Rotate(a);
            Add(Mat.Fur, r.Line, t => t.Ribbon([s, Mix(s, e, .5), e], 11, 11.6, 8.4).Vol(r, 7)); Add(Mat.Fur, r.Line, t => { t.Ribbon([e, Mix(e, h, .4), h], 8.6, 9.6, 6.8).Vol(r, 6); foreach (double q in new[] { .2, .42, .6 }) { Pt m = Mix(e, h, q); t.Bend(r.Dark, m - n * 3, m + u * 3 - n * 1, m + u * 6 - n * 3); } });
            if (!far && HasSword && !BladeBehind) Katana();
            bool open = far ? OpenF : OpenN; if (open) foreach (double q in new[] { -52.0, -20, 14, 48 }) Add(Mat.Skin, Nk, t => t.Ribbon([F(1.4, 0), F(1.4, 0) + Dir(a + q, 13), F(1.4, 0) + Dir(a + q * .7, 23)], 3.8, 3.4, 1.6).Vol(k, 2));
            Add(Mat.Skin, Nk, t => t.Disc(F(1.4, 0), 10.6, 10).Vol(k, 5)); if (!open) foreach (double q in new[] { -3.0, -1, 1, 3 }) Add(Mat.Skin, k.Line, t => t.Disc(F(4 - Math.Abs(q) * .2, q), 4, 3, a).Vol(k, 2));
            Pt w = h - u * 12; Add(Mat.Cloth, Nk, t => { t.Shape([w - n * 10 - u * 6, w + n * 10 - u * 6, w + n * 10 + u * 5, w - n * 10 + u * 5]).Vol(Leather, 4); }); foreach (double q in new[] { -6.0, 0, 6 }) Add(Mat.Metal, Nk, t => t.Disc(w + n * q, 2.6, 2.6).Vol(Tin, 1));
            if (far && HasLid) Lid(LidAt.X < 0 ? Mix(e, h, .8) : LidAt, 38, LidS, LidA, LidT);
        }
        public void Pad()
        {
            Pt c = ShN; foreach (double k in new[] { 176.0, 208, 240, 272, 304, 336 }) Add(Mat.Metal, Nk, t => t.Shape([c + Dir(Lean + k - 15, 15), c + Dir(Lean + k, 33), c + Dir(Lean + k + 15, 15)]).Vol(Tin, 3));
            Add(Mat.Metal, Nk, t => { t.Disc(c, 19, 18).Vol(Tin, 8); t.Spot(c, 13.4, 12.6, Iron).Spot(c - P(1, 1), 12, 11, FurC); for (int i = 0; i < 8; i++) t.Spot(c + Dir(i * 45 + 12, 9), 2, 2, Iron); t.Spot(c, 5.4, 5.2, RiotLo).Spot(c, 4.4, 4.2, Riot).Spot(c - P(1, 1), 1.8, 1.8, RiotHi); t.Bend(RustC, c + P(6, 9), c + P(9, 6), c + P(12, 7)); });
        }
        public void Katana()
        {
            Pt h = HandN, u = Dir(Blade), n = Norm(u); if (n.X + n.Y > 0) n *= -1; Pt F(double x, double y) => h + (u * x + n * y) * K; const double L = 40;
            Add(Mat.Metal, Nk, t =>
            {
                t.Shape([F(3, -2.3), F(9, -2.3), F(10, -1.4), F(11, -2.3), F(17, -2.4), F(18, -1), F(19.4, -2.4), F(28, -2.4), F(29, -1.5), F(30, -2.4), F(L - 3, -2.2), F(L, .4), F(L - 5, 2.3), F(3, 2.3)]);
                t.Tint((x, y, _) => { Pt q = P(x + .5, y + .5) - h; double a = (q.X * u.X + q.Y * u.Y) / K, s = (q.X * n.X + q.Y * n.Y) / K; double rust = Fbm(x * .16, y * .16, 7) + (16 - a) * .022; Rgba c = s > 1.5 ? White : s > .5 ? Ash : s > .1 ? Slate : s > -1.3 ? Ash : White; return rust > .72 ? RustLo : rust > .6 ? RustC : rust > .55 && s < .5 ? Rgba.Hex("D8763C") : c; });
            });
            Add(Mat.Cloth, Nk, t => { t.Shape([F(-9, -1.7), F(3, -1.7), F(3, 1.7), F(-9, 1.7)]).Vol(Lining, 3); for (int i = 0; i < 6; i++) t.Bend(i % 2 == 0 ? Nk : RiotHi, F(-8.6 + i * 2, -2), F(-7.6 + i * 2, 0), F(-6.6 + i * 2, 2)); }); Add(Mat.Gold, Nk, t => t.Ribbon([F(3, -4.2), F(3.2, 0), F(3, 4.2)], 2.8, 3, 2.8).Vol(Ramp.Of("2E1608", "8A6A20", "D8B83C", "F0E68C", "FFFFE0"), 2));
        }
        /// <summary>The lid of a trash can with nails through the rim, claw marks of paint across it.</summary>
        public void Lid(Pt c, double r, double squash, double tilt, double turn)
        {
            Pt E(double d, double q) { Pt p = Dir(d, q); return c + P(p.X * squash, p.Y).Rotate(tilt); }
            for (int i = 0; i < 9; i++) { double a = turn + i * 40 + 16; Add(Mat.Metal, Nk, t => t.Shape([E(a - 10, r - 2), E(a, r * 1.42), E(a + 10, r - 2)]).Vol(Tin, 3)); }
            Add(Mat.Metal, Nk, t =>
            {
                t.Shape([.. Enumerable.Range(0, 48).Select(i => E(i * 7.5, r))]); t.Tint((x, y, _) =>
                {
                    Pt q = (P(x + .5, y + .5) - c).Rotate(-tilt); double a = q.X / squash / r, b = q.Y / r, d = Math.Sqrt(a * a + b * b), l = -(a + b) * .5; Pt w = P(a, b).Rotate(-turn); double dent = Math.Sqrt(Math.Pow(w.X - .46, 2) + Math.Pow(w.Y + .3, 2));
                    Rgba k = d > .88 ? (l > -.1 ? White : l > -.4 ? Ash : FurC) : d > .8 ? Iron : d > .74 ? (l > 0 ? FurC : Iron) : l > .3 ? Rgba.Hex("7A7A8C") : l > .02 ? Rgba.Hex("5E5E6E") : l > -.24 ? Rgba.Hex("484856") : Rgba.Hex("34343E"); if (d < .72 && dent < .2) k = dent < .13 ? Iron : FurC; if (d < .8 && w.X < -.34 && w.Y > .26 && Fbm(x * .2, y * .2, 3) > .45) k = RustC;
                    double ring = Math.Abs(d - .56); double an = Math.Atan2(w.Y, w.X) * 57.3; if (ring < .075 + Math.Sin(an * .21) * .02 && an is not (> -80 and < -52)) k = ring < .03 ? RiotHi : Riot;
                    for (int j = -1; j <= 1; j++) { double m = w.X - j * .25 + w.Y * .36 - .02, e = .068 * (1 - Math.Pow(w.Y / (.74 - Math.Abs(j) * .16), 2)); if (Math.Abs(m) < e && Math.Abs(w.Y) < .74) k = Math.Abs(m) < e * .5 ? Toxic : ToxicLo; } return k;
                });
            });
        }
        /// <summary>The trash can. d turns it, open shows the dark inside.</summary>
        public void Can(Pt foot, double d, bool open = true, double s = 1)
        {
            At(foot, d, s); Is = Mat.Prop; double w0 = 43, w1 = 52, h = 116; Hard(Bin, 16, -w0, 0, w0, 0, w1, -h, -w1, -h); for (int i = 0; i < 9; i++) { double q = -.88 + i * .22, m = Math.Sin(q * 1.35); Band(Bin.Dark, .9, m * w0, -5, m * (w0 + 8), -h + 7); Line(Bin.Light, m * w0 + 3, -5, m * (w0 + 8) + 3, -h + 7); }
            foreach (double y in new[] { -5.0, -58, -h + 5 }) { double w = w0 + (w1 - w0) * (-y / h) + 1.6; Hard(Bin, 3, -w, y - 4, w, y - 4, w, y + 3, -w, y + 3); Line(Bin.Hi, -w + 4, y - 2, w * .3, y - 2); }
            foreach (var (x, y, l) in new[] { (-30.0, -50.0, 22.0), (-20, -50, 12), (24, -100, 26), (33, -100, 14), (12, -2, -14) }) Band(RustC, 1.4, x, y, x + .6, y + l); Blob(Riot, -30, -92, -16, -100, -4, -94, 10, -99, 16, -88, 6, -78, -10, -82, -24, -76).Blob(RiotHi, -24, -92, -14, -97, -6, -92, -16, -88).Band(Riot, 1.6, -18, -84, -18, -56).Band(Riot, 1.2, -4, -84, -4, -68).Band(Riot, 1.5, 8, -84, 8, -48).Spot(Riot, -18, -56, 2.4, 3).Spot(Riot, 8, -48, 2.2, 3); if (open) Ball(Bin, 5, 0, -h, w1 + 2, 11).Spot(Bin.Dark, 0, -h, w1 - 1, 8.6).Spot(Nk, 0, -h + 1, w1 - 3, 7);
        }
    }

    static void Junk(PixelCanvas o, Pt c, int n, double r0, double r1, int seed, double from = 190, double to = 350)
    {
        for (int i = 0; i < n; i++)
        {
            double a = from + (to - from) * (i + Rnd(i, seed)) / n, l = r0 + (r1 - r0) * Rnd(i, seed + 1); Pt p = c + Dir(a, l); p = P(Math.Clamp(p.X, 12, 306), Math.Clamp(p.Y, 12, 296)); double t = Rnd(i, seed + 2) * 360, z = 5 + Rnd(i, seed + 3) * 5; Pt F(double x, double y) => p + P(x, y).Rotate(t);
            switch (i % 4)
            {
                case 0: o.Poly([F(-z - 1.6, -z * .7 - 1.6), F(z + 1.6, -z * .5 - 1.6), F(z + 1.6, z * .7 + 1.6), F(-z - 1.6, z * .5 + 1.6)], Nk); o.Poly([F(-z, -z * .7), F(z * .3, -z * .2), F(z, -z * .5), F(z, z * .7), F(-z * .2, z * .3), F(-z, z * .5)], Bone); break;
                case 1: o.Limb(F(-z, 0), F(z * .3, 0), 5, 5, Nk); o.Limb(F(z * .3, 0), F(z * 1.5, 0), 3.4, 3.4, Nk); o.Limb(F(-z, 0), F(z * .3, 0), 3.4, 3.4, ToxicLo); o.Limb(F(z * .3, 0), F(z * 1.5, 0), 1.8, 1.8, Rgba.Hex("18C870")); o.Limb(F(-z, -1), F(0, -1), 1, 1, Rgba.Hex("B8FFD8")); break;
                case 2: o.Limb(F(-z * .7, 0), F(z * .7, 0), 5.6, 5.6, Nk); o.Limb(F(-z * .7, 0), F(z * .7, 0), 4, 4, Slate); o.Limb(F(-z * .7, 0), F(-z * .5, 0), 4, 4, Ash); o.Limb(F(z * .3, 0), F(z * .5, 0), 4, 4, Riot); break;
                default: o.Ellipse(p, 3.4, 3.4, Nk); o.Ellipse(p, 2, 2, i % 8 == 3 ? Straw : RiotHi); break;
            }
        }
    }
    static void Dust(PixelCanvas o, double x, double w, int seed) { for (int pass = 0; pass < 3; pass++) for (int i = 0; i < 18; i++) { double r = 9 + Rnd(i, seed) * 9; Pt p = P(x + (i / 17.0 - .5) * w, Ground - r * .4); o.Ellipse(p - P(pass, pass * 1.6), r + 1.6 - pass * 1.8, r + 1.6 - pass * 2, pass == 0 ? Nk : pass == 1 ? Slate : FurC); } }
    static void Swipe(PixelCanvas o, Pt c, double r0, double r1, double from, double sweep, Rgba a, Rgba b) { for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) { double dx = x + .5 - c.X, dy = y + .5 - c.Y, r = Math.Sqrt(dx * dx + dy * dy * 7.6); if (r < r0 || r > r1) continue; double v = ((from - Math.Atan2(dy * 2.757, dx) * 57.2958) % 360 + 360) % 360 / sweep; if (v > 1) continue; double q = (r - r0) / (r1 - r0), rip = Rnd((int)(v * 22), 4) * .5; if (q < (1 - v) * .8 + rip * (1 - v)) continue; o.Set(x, y, q > .8 ? White : q > .45 ? a : b); } }

    public override PixelCanvas Frame(int i)
    {
        var g = new Rat { Light = Unit(P(-.5, -.8)) }; Action<PixelCanvas> back = null, front = null;
        void Body(bool swordBack = false) { g.Tail(); g.BladeBehind = swordBack; if (swordBack && g.HasSword) { g.Katana(); } if (!g.HasLid) g.Arm(true); g.Leg(true); g.Leg(false); g.Trunk(); g.HeadPart(); if (g.HasLid) g.Arm(true); g.Arm(false); g.Pad(); }
        switch (i)
        {
            case 0: // a trash can. it is looking at you
                { Pt[] tl = [P(204, 196), P(226, 176), P(240, 206), P(232, 244), P(252, 262), P(268, 246)]; g.Can(P(158, 304), -4); g.Spot(Pink, -12, -111, 5.6, 4).Spot(Pink, 12, -111, 5.6, 4).Spot(Nk, -11, -111, 1.8, 3).Spot(Nk, 13, -111, 1.8, 3); g.Add(Mat.Skin, Skin.Line, t => { t.Ribbon(tl, 8, 7, 6, 5, 3.6, 2).Vol(Skin, 4); var c = Curve(tl, 7); for (int k = 1; k < c.Count - 1; k++) { Pt v = Norm(Unit(c[k + 1] - c[k - 1])); t.Bend(Skin.Dark, c[k] - v * 8, c[k], c[k] + v * 8); } });
                  g.Lid(P(150, 172), 60, .2, 82, 30); front = o => { foreach (var (x, y, d) in new[] { (84.0, 200.0, 200.0), (78, 232, 184), (232, 150, 330), (96, 150, 220) }) { o.Limb(P(x, y), P(x, y) + Dir(d, 12), 2.4, 1.6, Nk); o.Limb(P(x, y), P(x, y) + Dir(d, 11), 1.2, .8, Straw); } }; }
                break;
            case 1: // boom: out he comes, half of him still inside
                g.Hip = P(158, 192); g.Lean = -4; g.HeadRot = -12; g.Mouth = 1; g.Drop = 12; g.Eye = 2; g.HairA = 0; g.HasLid = false; g.OpenF = true; g.HandF = P(236, 120); g.EF = 1; g.HandN = P(88, 124); g.EN = -1; g.Blade = 246; g.Lift = 3; g.Trunk(); g.HeadPart(); g.Arm(true); g.Arm(false); g.Pad(); g.Can(P(158, 304), 3, false); back = o => { Junk(o, P(160, 190), 15, 100, 158, 5); }; break;
            case 2: // over the edge, the can goes the other way
                g.Can(P(104, 296), -34, true, .92); g.Hip = P(180, 176); g.Lean = 14; g.HeadRot = 4; g.HeadD = P(0, 2); g.FootN = P(128, 214); g.TiltN = 40; g.FootF = P(214, 236); g.TiltF = 24; g.HandN = P(122, 112); g.EN = -1; g.Blade = 226; g.HandF = P(246, 158); g.EF = 1; g.HasLid = false; g.OpenF = true; g.Mouth = 1; g.Drop = 10; g.HairA = -26; g.TailA = 200; g.Curl = 60; g.TailL = .8; g.Lift = 5; g.Drag = 2; Body(); g.Lid(P(284, 42), 26, .62, 30, 40); back = o => Junk(o, P(150, 220), 10, 70, 140, 11, 150, 380); break;
            case 3: // lands like something thrown
                g.Hip = P(136, 252); g.Lean = 46; g.HeadRot = 8; g.HeadD = P(6, 10); g.FootN = P(92, 304); g.FootF = P(158, 304); g.HandN = P(102, 194); g.EN = -1; g.Blade = 226; g.HandF = P(224, 292); g.EF = -1; g.OpenF = true; g.HasLid = false; g.HairA = 14; g.TailA = 200; g.Curl = 110; g.TailL = .72; g.Lift = 4; g.Drag = 1; Body(); back = o => { Dust(o, 160, 250, 3); Junk(o, P(160, 280), 7, 90, 140, 21, 200, 340); }; break;
            case 4: // the lid comes down onto his arm as if it were trained
                g.Hip = P(146, 238); g.Lean = 18; g.HeadRot = -8; g.FootN = P(106, 304); g.FootF = P(186, 304); g.HandN = P(110, 226); g.EN = 1; g.Blade = 212; g.HandF = P(236, 214); g.EF = -1; g.LidAt = P(252, 216); g.LidS = .7; g.LidA = 20; g.LidT = 60; g.HairA = -6; g.TailA = 190; g.Curl = 120; g.TailL = .74; Body(); front = o => { foreach (double d in new[] { -80.0, -50, -20, 12 }) { Pt p = P(252, 216) + Dir(d, 60); if (p.X < 306) { o.Limb(p, p + Dir(d, 11), 2.6, 1.8, Nk); o.Limb(p, p + Dir(d, 10), 1.3, .9, White); } } }; break;
            case 5: // one wide cut to clear the room
                g.Hip = P(150, 246); g.Lean = 28; g.HeadRot = 12; g.HeadD = P(4, 6); g.FootN = P(100, 304); g.FootF = P(202, 304); g.HandN = P(200, 220); g.EN = 1; g.Blade = 350; g.HandF = P(186, 224); g.EF = 1; g.HasLid = true; g.LidAt = P(120, 214); g.LidS = .5; g.LidA = -10; g.LidT = 20; g.HairA = -12; g.TailA = 186; g.Curl = 80; g.TailL = .8; g.Drag = 2; Body(); front = o => Swipe(o, P(168, 226), 104, 148, 196, 200, RiotHi, Riot); break;
            default:
                bool b = i == 7; g.Can(P(292, 267), -90, true, .72); // can on its side under his foot
                g.Hip = P(146, 211); g.Lean = b ? 2 : -7; g.HeadRot = b ? 2 : -14; g.HeadD = P(b ? 2 : -3, b ? 0 : -5); g.FootN = P(104, 304); g.FootF = P(208, 229); g.HandN = b ? P(118, 178) : P(114, 172); g.EN = 1; g.Blade = b ? 214 : 222; g.HandF = P(240, b ? 192 : 186); g.EF = -1; g.LidAt = P(268, b ? 196 : 190); g.LidS = .9; g.LidA = b ? 4 : 0; g.LidT = b ? 6 : 0; g.HairA = b ? 5 : -5; g.Mouth = b ? 3 : 2; g.Drop = b ? 0 : 9; g.Eye = b ? 0 : 1; g.TailA = b ? 172 : 164; g.Curl = b ? 96 : 116; g.TailP = b ? .3 : 0; g.TailL = .72; g.Drag = b ? .4 : 2; g.Lift = b ? 0 : 2; Body(); break;
        }
        if (i > 0) g.Floor(); g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 190) / 150.0, 0, 1); return c.To(Rgba.Hex("180C2A"), u * .24); });
        g.Rim(-1, 0, Rgba.Hex("8CF0B8"), 1); g.Rim(1, 0, Riot, 2); g.Rim(0, -1, Rgba.Hex("E8F0F0"), 1); g.Ink(Nk); g.Floor(); if (back != null) g.After(back); if (front != null) { var o = new PixelCanvas(320, 320); front(o); g.C.Blit(o, 0, 0); } g.Floor(); return g.C;
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Br = Stage.Pal("08080C", "121219", "1E1C28", "302A3C", "4A3E56", "6E5C78", "9A88A0"); var Sm = Stage.Pal("0E0818", "2A0E4A", "5A1890", "A020F0", "CE8CFF", "F0DCFF"); var Gr = Stage.Pal("08080B", "14141A", "22222C", "363642", "565664", "8A8A9B", "C7C7D1"); var Gn = Stage.Pal("06120C", "0A3A24", "0A8A4C", "00D86A", "A0FFCC"); var Pp = Stage.Pal("1A1A20", "3D3D46", "7E7E8F", "B8B4A8", "E8E0C8", "FFF8E0"); var Pk = Stage.Pal("20060F", "5A0A30", "AE145C", "FF2E7A", "FF9CC0");
        s.Z = 1; s.Field(0, 0, W, 306, Br, (x, y) => { int row = (int)y / 10, off = row % 2 * 11; double t = .36 + (Rnd(((int)x + off) / 22, row) - .5) * .12; if ((int)y % 10 == 0 || ((int)x + off) % 22 == 0) t -= .16; else if ((int)y % 10 == 1) t += .05; return t - y * .0002; });
        // torn posters: only faces of ink, stripes and dots
        s.Z = .96; void Poster(double x, double y, double w, double h, double tilt, Rgba[] p, int kind, int seed) { Pt c = P(x + w / 2, y + h / 2); var v = new List<Pt>(); for (int k = 0; k <= 8; k++) v.Add(P(x + w * k / 8, y + (Rnd(k, seed) - .3) * 5)); for (int k = 1; k <= 8; k++) v.Add(P(x + w - Rnd(k, seed + 1) * 5 - (k is 5 or 6 ? 12 : 0), y + h * k / 8)); for (int k = 7; k >= 0; k--) v.Add(P(x + w * k / 8, y + h - Rnd(k, seed + 2) * 12)); s.Shape(p, (i, j) => { double u = (i - x) / w, q = (j - y) / h; double t = .62; if (kind == 0) { double d = Math.Sqrt(Math.Pow((u - .5) * 1.2, 2) + Math.Pow(q - .45, 2)); if (d < .34) t = ((i + j) % 4 == 0 || (i - j + 900) % 4 == 0) && d > .1 ? .5 : .16; } else if (kind == 1) t = ((int)((u + q) * 9)) % 2 == 0 ? .7 : .22; else t = q > .3 && q < .62 && (i * 7 + j * 3) % 11 < 6 ? .18 : q > .7 && (int)(q * 30) % 2 == 0 && u < .8 ? .3 : .6; return t; }, [.. v.Select(q => c + (q - c).Rotate(tilt))]); }
        Poster(18, 60, 52, 70, -5, Pp, 0, 3); Poster(58, 96, 44, 58, 7, Pk, 1, 9); Poster(8, 140, 46, 56, 4, Gn, 2, 14); Poster(356, 74, 50, 66, 5, Pp, 2, 21); Poster(384, 124, 44, 60, -8, Sm, 0, 27); Poster(352, 164, 44, 54, 3, Pp, 1, 33);
        // someone drove an amplifier through the wall. violet light and a print raster behind it
        Pt h0 = P(220, 168); var hole = new List<Pt>(); for (int k = 0; k < 30; k++) { double a = k * 12, r = 1 + (Rnd(k, 41) - .5) * .26 + (k % 2 == 0 ? .06 : -.06); hole.Add(h0 + P(Math.Cos(a / 57.3) * 132 * r, Math.Sin(a / 57.3) * 142 * r)); }
        s.Z = .94; s.Shape(Br, (_, _) => .12, [.. hole.Select(q => h0 + (q - h0) * 1.07)]); s.Shape(Br, (x, y) => .62 - (y - 20) * .001, [.. hole.Select(q => h0 + (q - h0) * 1.045)]);
        s.Z = .1; s.Shape(Sm, (x, y) => { double d = Math.Sqrt(Math.Pow((x - 220) / 150.0, 2) + Math.Pow((y - 176) / 160.0, 2)), t = 1.0 - d * .72; int cx = ((x + y) % 8 + 8) % 8 - 4, cy = ((x - y + 800) % 8) - 4; double dot = Math.Sqrt(cx * cx + cy * cy); return dot < 5.2 * Math.Clamp(1.1 - d, 0, 1) ? t : t - .22; }, hole);
        // scaffold seen through the hole
        foreach (double x in new[] { 124.0, 176, 266, 318 }) s.Line(Sm, .12, 1.6, x, 60, x + 2, 300); foreach (double y in new[] { 96.0, 160 }) s.Line(Sm, .12, 1.4, 104, y, 336, y - 3); s.Line(Sm, .12, .8, 124, 160, 176, 96); s.Line(Sm, .12, .8, 266, 96, 318, 160);
        // floor: asphalt, puddles of something green
        s.Z = .5; s.Field(0, 292, W, 68, Gr, (x, y) => .24 + (Fbm(x * .06, y * .14, 9) - .5) * .3 + (y < 295 ? .2 : 0)); foreach (var (x, y, rx, ry) in new[] { (70.0, 338.0, 46.0, 5.0), (350, 346, 60, 6), (240, 312, 34, 3) }) s.Disc(x, y, rx, ry, Gn, (u, v) => .5 - v * .2 + (Math.Abs(u) > .8 ? .2 : 0)); foreach (var v in new[] { new[] { 150.0, 300, 176, 314, 170, 326, 206, 344 }, [280, 300, 300, 318, 330, 324], [30, 304, 60, 316, 54, 326] }) s.Line(Gr, .04, 1, v);
        // amplifiers, falling and fallen
        void Amp(double x, double y, double w, double h, double d, double t) { Pt c = P(x, y); Pt[] R(double a, double b, double e, double f) => [c + P(a, b).Rotate(d), c + P(e, b).Rotate(d), c + P(e, f).Rotate(d), c + P(a, f).Rotate(d)]; s.Shape(Gr, (_, _) => .02, R(-w / 2 - 2, -h - 2, w / 2 + 2, 2)); s.Shape(Gr, (_, _) => t + .1, R(-w / 2, -h, w / 2, 0)); s.Shape(Gr, (_, _) => t + .3, R(-w / 2, -h, w / 2, -h + 2)); s.Shape(Gr, (i, j) => t - .06 + ((i + j) % 3 == 0 ? .08 : 0), R(-w / 2 + 5, -h + 17, w / 2 - 5, -5)); s.Shape(Gr, (_, _) => t - .02, R(-w / 2 + 4, -h + 4, w / 2 - 4, -h + 14)); for (int k = 0; k < 5; k++) { Pt q = c + P(-w / 2 + 11 + k * (w - 22) / 4, -h + 9).Rotate(d); s.Disc(q.X, q.Y, 2.4, 2.4, k == 4 ? Pk : Gr, (_, _) => k == 4 ? .8 : .8); } double r = (w - 22) / 4; foreach (int k in new[] { -1, 1 }) { Pt q = c + P(k * (r + 1.5), -(h - 22) / 2 - 4).Rotate(d); s.Disc(q.X, q.Y, r, r, Gr, (u, v) => { double e = Math.Sqrt(u * u + v * v); return e > .86 ? t + .22 - (u + v) * .08 : e > .36 ? t - .1 + (u + v) * .1 : t + .08 - (u + v) * .1; }); } s.Line(Pp, .5, 1.2, (c + P(w * .1, -h + 22).Rotate(d)).X, (c + P(w * .1, -h + 22).Rotate(d)).Y, (c + P(w * .32, -h * .4).Rotate(d)).X, (c + P(w * .32, -h * .4).Rotate(d)).Y); }
        s.Z = .4; Amp(34, 306, 84, 70, 0, .3); Amp(52, 236, 76, 62, -13, .34); Amp(382, 306, 84, 70, 4, .3); Amp(420, 236, 74, 60, 34, .26); Amp(108, 304, 60, 48, 66, .24);
        // the quiet side: scaffold and a rolled shutter
        s.Z = .7; s.Field(486, 90, 128, 204, Gr, (x, y) => (int)y % 8 < 2 ? .1 : .22 - ((int)y % 8) * .008); s.Box(480, 82, 140, 10, Gr, .26, .1); s.Rect(482, 92, 4, 202, Gr, .28); s.Rect(614, 92, 4, 202, Gr, .28);
        s.Light(220, 180, 250, 200, .18, .3, 1); s.Edge(0, -1, .1, .3, .72); s.Shift((x, y, z) => (z > .2 ? -.2 : 0) * Smooth(420, 540, x) - (z > .9 && y < 40 ? .1 : 0)); var o = s.Resolve();
        o.Glow(220, 170, 210, 180, Riot, .22); o.Glow(80, 340, 80, 24, Toxic, .24); o.Glow(350, 346, 80, 22, Toxic, .22); o.Beam(P(220, 20), P(90, 356), P(350, 356), RiotHi, .16, .8); return o;
    }
    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("07070B", "0E0E14", "1A1824", "2E2440", "5A1890", "A020F0", "CE8CFF"); var G = Stage.Pal("07070B", "0E0E14", "0A3A24", "0A8A4C", "00FF7A"); s.Z = .4;
        // the crowd in the pit: mohawks, fists, a bottle. nobody stands still
        for (int i = 0; i < 30; i++) { double x = i * 23 - 12 + Rnd(i, 1) * 12, y = 350 + Rnd(i, 2) * 8 + (x is > 130 and < 320 ? 8 : 0); s.Disc(x, y + 8, 12, 14, K, (u, v) => .16); if (i % 3 == 0) for (int k = -2; k <= 2; k++) { Pt b = P(x, y + 4) + Dir(-90 + k * 24, 8), e = P(x, y + 4) + Dir(-90 + k * 24, 26), n = Dir(k * 24, 3.4); s.Poly(K, .16, b.X - n.X, b.Y - n.Y, e.X, e.Y, b.X + n.X, b.Y + n.Y); } else if (i % 3 == 1) { s.Disc(x - 8, y - 2, 5, 6, K, (u, v) => .16); s.Disc(x + 8, y - 2, 5, 6, K, (u, v) => .16); } }
        foreach (var (x, y, d) in new[] { (22.0, 306.0, 8.0), (66, 326, -10), (108, 338, 6), (352, 332, -8), (398, 324, 10), (446, 334, -6), (508, 330, 8), (580, 326, -8), (626, 312, 4) }) { Pt a = P(x, y), u = Dir(-90 + d); s.Line(K, .16, 5, a.X, a.Y, a.X - u.X * 60, a.Y - u.Y * 60); s.Disc(x, y - 3, 8, 8, K, (_, _) => .16); for (int k = 0; k < 4; k++) s.Disc(x - 5 + k * 3.4, y - 9, 2.6, 3.4, K, (_, _) => .16); s.Line(K, .4, 1.6, a.X - u.X * 14 - 5, a.Y - u.Y * 14, a.X - u.X * 14 + 5, a.Y - u.Y * 14); }
        s.Poly(G, .4, 60, 316, 72, 312, 66, 294, 62, 280, 57, 281, 58, 296, 54, 298); s.Edge(0, -1, .34, 0, 1); s.Edge(-1, 0, .1, 0, 1);
        // barbed wire above
        s.Z = 0; s.Bend(K, .24, 1, -6, 12, 80, 26, 200, 10, 330, 22, 460, 8, 646, 20); for (int i = 0; i < 26; i++) { double x = i * 25 + 6, y = 16 + Math.Sin(x * .024) * 6; s.Line(K, .34, .8, x - 4, y - 5, x + 4, y + 5); s.Line(K, .34, .8, x + 4, y - 5, x - 4, y + 5); } return s.Resolve();
    }
    public override PixelCanvas Flash(int i)
    {
        // Ripped paper: a hole kicked through a poster, cheap print raster, scraps everywhere. Nothing is round, nothing is even.
        var o = new PixelCanvas(W, H); Pt c = P(220, 178);
        List<Pt> Torn(double r, double jag, int n, int seed, double grow) { var v = new List<Pt>(); for (int k = 0; k < n; k++) { double a = (k + (Rnd(k, seed) - .5) * .7) * 360 / n, q = k % 2 == 0 ? r + jag * (.4 + Rnd(k, seed + 1) * .9) : r - jag * Rnd(k, seed + 2) * .35; v.Add(c + Dir(a, q + grow)); } return v; }
        void Fuzz(IReadOnlyList<Pt> v, Rgba col, int seed) { var w = new List<Pt>(); for (int k = 0; k < v.Count; k++) { Pt a = v[k], b = v[(k + 1) % v.Count]; int n = Math.Max(2, (int)((b - a).Length / 7)); Pt m = Norm(Unit(b - a)); for (int j = 0; j < n; j++) w.Add(Mix(a, b, j / (double)n) + m * ((Rnd(k * 31 + j, seed) - .5) * 7)); } o.Poly(w, col); }
        void Raster(Rgba col, double r0, double r1, bool inner) { for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int j = y * W + x; if (o.Px[j].A == 0) continue; double d = Math.Sqrt((x - c.X) * (x - c.X) + (y - c.Y) * (y - c.Y)), t = Math.Clamp((d - r0) / (r1 - r0), 0, 1); if (inner) t = 1 - t; int u = ((x + y) % 10 + 10) % 10 - 5, v = (x - y + 1000) % 10 - 5; if (Math.Sqrt(u * u + v * v) < t * 6.4) o.Px[j] = col; } }
        void Scrap(Pt p, double z, double t, Rgba col, bool stripes) { Pt F(double x, double y) => p + P(x, y).Rotate(t); Pt[] v = [F(-z, -z * .5), F(-z * .2, -z * .72), F(z * .9, -z * .4), F(z, z * .3), F(z * .2, z * .5), F(-z * .8, z * .7)]; o.Poly([.. v.Select(q => p + (q - p) * (1 + 4 / z))], Nk); o.Poly([.. v.Select(q => p + (q - p) * (1 + 1.6 / z))], Bone); o.Poly(v, col); if (stripes) for (int k = -1; k <= 1; k++) o.Line(F(-z * .6, k * z * .24), F(z * .6, k * z * .24), Nk); }
        switch (i)
        {
            case 0: Fuzz(Torn(142, 70, 26, 3, 9), Nk, 1); Fuzz(Torn(142, 70, 26, 3, 3), Bone, 2); Fuzz(Torn(130, 60, 26, 3, -4), Toxic, 3); { var m = o; o = new PixelCanvas(W, H); Fuzz(Torn(96, 44, 22, 8, 0), Bone, 5); var inn = o; o = m; for (int k = 0; k < o.Px.Length; k++) if (inn.Px[k].A > 0) o.Px[k] = Bone; } break;
            case 1: Fuzz(Torn(170, 84, 28, 3, 10), Nk, 1); Fuzz(Torn(170, 84, 28, 3, 3), Bone, 2); { var m = o; o = new PixelCanvas(W, H); Fuzz(Torn(158, 74, 28, 3, -5), Riot, 3); Raster(RiotLo, 90, 230, false); var inn = o; o = m; for (int k = 0; k < o.Px.Length; k++) if (inn.Px[k].A > 0) o.Px[k] = inn.Px[k]; o = new PixelCanvas(W, H); Fuzz(Torn(104, 50, 22, 8, 4), Nk, 6); Fuzz(Torn(104, 50, 22, 8, 0), Toxic, 6); inn = o; o = m; for (int k = 0; k < o.Px.Length; k++) if (inn.Px[k].A > 0) o.Px[k] = inn.Px[k]; } for (int k = 0; k < 14; k++) Scrap(c + Dir(k * 25.7 + 8, 214 + Rnd(k, 5) * 34), 9 + Rnd(k, 6) * 8, Rnd(k, 7) * 360, new[] { Bone, Toxic, Pink, RiotHi }[k % 4], k % 4 == 0); break;
            case 2:
                for (int k = 0; k < 15; k++) { double a = k * 24 + Rnd(k, 51) * 12, r0 = 158 + Rnd(k, 52) * 18, r1 = r0 + 50 + Rnd(k, 53) * 50, w = 9 + Rnd(k, 54) * 8; Pt F(double r, double s) => c + Dir(a, r) + Dir(a + 90, s); Pt[] v = [F(r0, -w * .4), F(r0 + 14, w * .5), F((r0 + r1) / 2, w), F(r1, w * .2), F(r1 - 10, -w * .6), F((r0 + r1) / 2, -w)]; Pt m = F((r0 + r1) / 2, 0); Fuzz([.. v.Select(q => m + (q - m) * 1.18)], Nk, k); Fuzz([.. v.Select(q => m + (q - m) * 1.06)], Bone, k); o.Poly([.. v.Select(q => m + (q - m) * .8)], k % 3 == 0 ? Toxic : k % 3 == 1 ? Riot : RiotLo); }
                for (int k = 0; k < 18; k++) Scrap(c + Dir(k * 20 + 5, 176 + Rnd(k, 15) * 96), 6 + Rnd(k, 16) * 7, Rnd(k, 17) * 360, new[] { Bone, Toxic, Pink, RiotHi }[k % 4], k % 4 == 0); break;
            default: for (int k = 0; k < 24; k++) { Pt p = P(6 + Rnd(k, 25) * 430, 20 + Rnd(k, 26) * 300); if ((p - c).Length < 128) p = c + Unit(p - c) * (140 + Rnd(k, 27) * 60); Scrap(p, 4 + Rnd(k, 28) * 6, Rnd(k, 29) * 360, new[] { Bone, Toxic, RiotHi, Bone }[k % 4], false); } break;
        }
        for (int y = 0; y < H; y++) for (int x = 410; x < W; x++) if (1 - Smooth(410, 476, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

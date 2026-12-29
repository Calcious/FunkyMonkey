using ForgeCore;
using static RemixForge.Geo;
namespace RemixForge;

/// <summary>MC Bamboo. Strolls in on the beat, spins the staff, plants it, folds his arms. No hurry at all.</summary>
public sealed class IntroRap : Intro
{
    static readonly Rgba Nk = Rgba.Hex("0A0A0C"), Lime = Rgba.Hex("B6E34A"), Bam = Rgba.Hex("7FB03A"), Jade = Rgba.Hex("2F7D4F"), GoldC = Rgba.Hex("F2B63C"), BrassC = Rgba.Hex("B07A24"), Cream = Rgba.Hex("FFF3D6"), Sky = Rgba.Hex("4FB8F0"), Tang = Rgba.Hex("FF8A3D"), White = Rgba.Hex("FFFFFF"), Pad = Rgba.Hex("B88C80"), PadD = Rgba.Hex("7E5A58");
    static readonly Ramp Fur = Ramp.Of("3A3034", "B7A9A2", "F1E3C9", "FFF8E6", "FFFFFF"), Coal = Ramp.Of("0A0C12", "191B24", "2B2E3A", "474C5E", "76809A"), CoalFar = Ramp.Of("0A0C12", "12141B", "20222C", "33374A", "4C5468"), Coat = Ramp.Of("08090D", "17161B", "26252D", "3B3A47", "5A5B6E"), CoatFar = Ramp.Of("08090D", "100F14", "1B1A21", "2A2933", "3B3A47"), Pants = Ramp.Of("0B0908", "1E1A1C", "322B2B", "4C4138", "6E5C42"), PantsFar = Ramp.Of("0B0908", "151214", "231E20", "352D2A", "4C4138"),
        Gold = Ramp.Of("4A2C12", "B07A24", "F2B63C", "FFD978", "FFF3D6"), Brass = Ramp.Of("2E1C10", "6E4818", "B07A24", "D99A30", "F2B63C"), Cane = Ramp.Of("16260F", "3F6A22", "7FB03A", "B6E34A", "E8F8A0"), CaneFar = Ramp.Of("101C10", "234A26", "3F6A22", "5F8A2E", "7FB03A"), Mesh = Ramp.Of("20242C", "56606E", "98A2B0", "D8DDE0", "FFFFFF"), Wood = Ramp.Of("1E1210", "4E3020", "8A5A34", "BC8850", "E4BC80"), Cord = Ramp.Of("2A120C", "9A4A20", "FF8A3D", "FFB070", "FFF3D6");

    sealed class Panda : Boss
    {
        public const double K = 2.32, S = 1.42; public Pt Hip = new(160, 232), HeadD = new(2, 2), FootN = new(116, 304), FootF = new(204, 304), HandN = new(180, 198), HandF = new(146, 204), StaffAt = new(42, 304); public Pt? ElbN, ElbF;
        public double Lean = 0, HeadRot = 0, EN = 1, EF = -1, StaffDir = 270, Grip = 0, Belly = 0, Drag = 0, Lift = 0, TiltN = 0, TiltF = 0, Sprig = 0, Sway = 0; public int Eye = 1, Mouth = 0; public bool OpenN, OpenF, Pocket;
        Boss Bd() => At(Hip, Lean, K); public Pt T(double x, double y) { Bd(); return X(x * 1.08, y); } Pt H(double x, double y) => T(x, y) + P(-Drag, -Lift) * K; Pt Neck => T(3, -34) + HeadD; Pt ShN => T(-21, -29); Pt ShF => T(21, -29);
        // ---- staff
        public void Staff(bool cord = true)
        {
            Pt u = Dir(StaffDir), n = Norm(u); if (n.X + n.Y > 0) n *= -1; Pt butt = StaffAt - u * Grip; Pt F(double a, double s) => butt + (u * a + n * s) * K; const double L = 84; Pt mic = F(L + 6, 0);
            if (cord) { var c = new List<Pt> { butt }; Pt v = u * -1; for (int i = 0; i < 13; i++) { v = v * .62 + P(-.1 + Math.Sin(i * .9 + Sway * 6.28) * .22, .42); v = Unit(v); Pt q = c[^1] + v * 8; if (q.Y > Ground - 4) { q = P(c[^1].X + (i < 6 ? -7 : 6), Ground - 4 - (i % 4 == 2 ? 5 : 0)); v = P(-1, 0); } if (q.X < 9) q = P(9 + (9 - q.X) * .7, q.Y - 3); c.Add(q); } Add(Mat.Gold, Nk, t => t.Ribbon(c, 2.6, 2.6).Vol(Cord, 2)); }
            Add(Mat.Gold, Nk, t =>
            {
                t.Shape([F(0, -2), F(L, -2), F(L, 2), F(0, 2)]); foreach (double k in new[] { 2.0, 17, 32, 47, 62, 75 }) t.Shape([F(k - 1.6, -2.9), F(k + 1.6, -2.9), F(k + 1.6, 2.9), F(k - 1.6, 2.9)]); t.Shape([F(L - 8, -2.4), F(L - 1, -5), F(L + 2, -5.4), F(L + 2, 5.4), F(L - 1, 5), F(L - 8, 2.4)]);
                t.Tint((x, y, _) => { Pt q = P(x + .5, y + .5) - butt; double s = (q.X * n.X + q.Y * n.Y) / K, a = (q.X * u.X + q.Y * u.Y) / K; bool knot = new[] { 2.0, 17, 32, 47, 62, 75 }.Any(k => Math.Abs(a - k) < 1.7); return s > 1.5 ? (knot ? Cream : Gold.Light) : s > .6 ? Gold.Light : s > -.9 ? GoldC : s > -1.8 ? BrassC : Brass.Dark; });
                foreach (double k in new[] { 17.0, 32, 47, 62 }) t.Bend(Brass.Dark, F(k, -3), F(k, 0), F(k, 3)); foreach (double k in new[] { 24.0, 39, 54 }) t.Bend(BrassC, F(k, .4), F(k + 5, .4), F(k + 6, .4)); t.Band(Brass.Dark, .7, F(L - 5, -4), F(L - 5, 4));
            });
            Add(Mat.Metal, Nk, t => { t.Disc(mic, 8 * K, 8 * K).Vol(Mesh, 11); t.Tint((x, y, c) => (x + y) % 5 == 0 || (x - y + 500) % 5 == 0 ? c == Mesh.Hi ? Mesh.Light : c == Mesh.Light ? Mesh.Mid : c == Mesh.Mid ? Mesh.Dark : Mesh.Line : c); t.Band(BrassC, 2.6, mic - n * 20 - u * 1.4, mic + n * 20 - u * 1.4); t.Band(GoldC, 1.6, mic - n * 20, mic + n * 20); t.Bend(Gold.Hi, mic - n * 2 + u * 1.6, mic + n * 9 + u * 1.6, mic + n * 17 + u * 1.6); });
        }
        // ---- legs: hakama, split cane shins, geta
        public void Leg(bool far)
        {
            Ramp r = far ? PantsFar : Pants, b = far ? CaneFar : Cane, f = far ? CoalFar : Coal; Pt hip = T(far ? 11 : -11, 0), foot = far ? FootF : FootN; double rot = far ? TiltF : TiltN; Pt ank = foot + (P(-1, -10) * K).Rotate(rot); var (kn, _) = Ik(hip, ank, 17 * K, 14 * K, -1); if (!far) (kn, _) = Ik(hip, ank, 17 * K, 14 * K, 1);
            At(foot, rot, K); Is = Mat.Metal; Ramp w = far ? Wood.Down : Wood; Hard(w, 3, -6.5, -3, -3, -3, -3, 0, -6.5, 0).Hard(w, 3, 4, -3, 7.5, -3, 7.5, 0, 4, 0).Hard(w, 4, -9, -5, 12, -5, 12, -2.6, -9, -2.6); Line(w.Light, -8, -4.4, 11, -4.4);
            Is = Mat.Fur; Hard(f, 6, -8, -4.8, -7.4, -10, 0, -13, 7, -10.6, 11, -7.4, 11.4, -4.8); foreach (double x in new[] { 6.0, 8.8 }) Line(f.Line, x, -5, x - .4, -7); Band(far ? BrassC : Tang, .5, 1, -12, 5, -8.6, 6.4, -5);
            Pt u = Unit(ank - kn), n = Norm(u);
            Add(Mat.Metal, Nk, t => { Pt a = ank - u * 17, z = ank + u * 8; t.Shape([a - n * 17, a - u * 3, a + n * 17, z + n * 14, z - n * 14]).Vol(b, 7); foreach (double q in new[] { -6.0, 6 }) { t.Bend(b.Line, a + n * q, Mix(a, z, .5) + n * q, z + n * q); t.Bend(b.Light, a + n * (q + 2), Mix(a, z, .4) + n * (q + 2), Mix(a, z, .8) + n * (q + 2)); } t.Bend(b.Dark, Mix(a, z, .55) - n * 16, Mix(a, z, .55), Mix(a, z, .55) + n * 16).Bend(b.Hi, Mix(a, z, .62) - n * 14, Mix(a, z, .62), Mix(a, z, .62) + n * 14); });
            Add(Mat.Pants, r.Line, t =>
            {
                Pt c = ank - u * 13; t.Shape(Hull(hip - P(28, 8), hip + P(28, -8), Mix(hip, kn, .6) - P(35, 0), Mix(hip, kn, .6) + P(35, 0), kn - n * 32, kn + n * 32, c - n * 23, c + n * 23)).Vol(r, 14);
                foreach (double q in new[] { -.6, -.2, .3, .7 }) t.Bend(r.Dark, Mix(hip, kn, .4) + n * (q * 26), Mix(kn, c, .3) + n * (q * 30), c + n * (q * 21)); t.Bend(r.Light, Mix(hip, kn, .5) + n * 20, Mix(kn, c, .3) + n * 24, c + n * 17);
                Rgba q1 = far ? BrassC : GoldC; t.Band(q1, 1.6, hip + n * 3, kn + n * 4, c + n * 2); t.Bend(far ? Brass.Dark : BrassC, hip + n * 7, kn + n * 8, c + n * 5); t.Band(q1, 1.7, c - n * 24, c + u, c + n * 24);
            });
        }
        public void Hips() => Add(Mat.Pants, default, t => t.Shape([T(-22, -8), T(23, -8), T(21, 7), T(4, 11), T(-4, 11), T(-20, 7)]).Vol(Pants, 12));
        // ---- trunk
        public void Trunk()
        {
            double b = Belly; Add(Mat.Cloth, CoatFar.Line, t => { t.Shape([T(-26, -10), T(-12, -8), H(-13, 9), H(-22, 13), H(-35, 8)]).Vol(CoatFar, 8); t.Band(BrassC, .8, H(-35, 6), H(-22, 11), H(-13, 7)); });
            // gold chain woven into a belt, with a little record on the loose end
            Add(Mat.Gold, Nk, t => { Pt[] path = [T(-25, 1), T(-12, 6 + b), T(2, 8 + b * 1.3), T(15, 7 + b * 1.2), T(28, 0)]; t.Ribbon(path, 7, 8.4, 8.8, 8.4, 7).Vol(Gold, 5); var c = Curve(path, 7); for (int i = 1; i + 1 < c.Count; i++) { Pt u = Unit(c[i + 1] - c[i - 1]), n = Norm(u); t.Bend(Gold.Line, c[i] - n * 9 - u * 4, c[i], c[i] + n * 9 + u * 4); t.Bend(Gold.Hi, c[i] - n * 5 - u * 1, c[i] - n * 3, c[i] - u * -2); } });
            Pt a = T(8, 9 + b * 1.3), e = a + P(-Drag * 2 + Math.Sin(Sway * 6.28) * 4, 25); Add(Mat.Gold, Nk, t => t.Ribbon([a, Mix(a, e, .5), e], 3, 3).Vol(Gold, 3)); Add(Mat.Gold, Nk, t => { t.Disc(e, 11, 11).Vol(Gold, 5); t.Spot(e, 8.6, 8.6, BrassC).Spot(e, 7.6, 7.6, GoldC).Spot(e, 6, 6, BrassC).Spot(e, 5, 5, GoldC).Spot(e, 1.8, 1.8, Nk); t.Dot(e - P(6, 6), White, 2); });
            Add(Mat.Fur, Fur.Line, t =>
            {
                t.Shape([T(-18, -34), T(-25, -22), T(-27, -8), T(-20, 2 + b), T(-4, 6 + b * 1.4), T(13, 5 + b * 1.4), T(26, -2 + b), T(30, -12 + b * .4), T(26, -24), T(18, -34), T(0, -37)], true).Vol(Fur, 18);
                t.Paint([T(-30, -40), T(30, -40), T(30, -25), T(23, -24), T(20, -20), T(17, -23), T(13, -19), T(9, -22), T(5, -18), T(1, -21.6), T(-4, -18), T(-8, -21), T(-13, -18), T(-30, -20)], Coal.Mid); t.Paint([T(-30, -40), T(30, -40), T(30, -29), T(8, -26), T(-30, -26)], Coal.Dark);
                foreach (var (x, y) in new[] { (2.0, -12.0), (17, -13), (20, -4), (-2, -2), (10, -14) }) t.Bend(Fur.Dark, T(x, y + b), T(x + 1, y + 2 + b), T(x + 3.4, y + 3 + b)); t.Bend(Fur.Line, T(9.6, -4 + b), T(10.6, -2.8 + b), T(11.8, -4 + b)); t.Bend(Fur.Dark, T(8.4, -5.4 + b), T(10.6, -6 + b), T(12.8, -5.2 + b));
            });
            Add(Mat.Cloth, Coat.Line, t => { t.Shape([T(12, -37), T(23, -31), T(31, -16), T(32, -3), H(34, 6), H(24, 9), T(24, -2), T(23, -16), T(15, -28)]).Vol(CoatFar, 9); t.Band(BrassC, 1.6, T(12.5, -35), T(16, -27), T(23.4, -15), T(24.6, -2), H(25, 8)); t.Bend(GoldC, T(13.4, -35), T(17, -27), T(24.4, -15), T(25.6, -2), H(26, 8)); t.Band(BrassC, .9, H(24, 6.6), H(34, 3.6)); });
            Add(Mat.Cloth, Coat.Line, t =>
            {
                Pt[] lap = [T(-4, -37), T(-7, -27), T(-9, -14), T(-13, -1), H(-15, 10)]; t.Shape([T(-4, -38), T(-22, -34), T(-29, -20), T(-32, -5), H(-37, 9), H(-26, 12.6), lap[4], lap[3], lap[2], lap[1]]).Vol(Coat, 11);
                t.Bend(Coat.Dark, T(-20, -18), T(-22, -4), H(-24, 11)).Bend(Coat.Dark, T(-25, -16), T(-28, -2), H(-31, 9)).Bend(Coat.Light, T(-21.4, -18), T(-23.4, -4), H(-25.6, 11));
                t.Band(BrassC, 4, [.. lap.Select(q => q + P(-3, 0))]); t.Band(GoldC, 2.8, [.. lap.Select(q => q + P(-3, 0))]); t.Bend(Gold.Hi, [.. lap.Select(q => q + P(-.4, 0))]); var cv = Curve(lap, 7); for (int i = 1; i < cv.Count - 1; i += 2) { Pt q = cv[i] + P(-3, 0); t.Paint([q + P(-2, 0), q + P(0, -3), q + P(2, 0), q + P(0, 3)], Brass.Dark); }
                t.Band(GoldC, 1.5, H(-37, 6.8), H(-26, 10.4), H(-15, 8)); t.Bend(BrassC, H(-37, 5.2), H(-26, 8.8), H(-15, 6.4)); t.Band(Lime, 1.3, T(-29, 1), T(-25, -4), T(-21, -1), T(-17.4, -6)); t.Band(Lime, 1.3, T(-21.4, -6.4), T(-17.4, -6), T(-17.6, -1.6));
            });
        }
        public void Hood() => Add(Mat.Cloth, Coat.Line, t => { t.Shape([T(-25, -31), T(-28, -41), T(-18, -48), T(2, -45), T(20, -41), T(23, -34), T(12, -30), T(2, -28.6), T(-8, -28), T(-17, -27)], true).Vol(Coat, 9); t.Band(GoldC, 1.9, T(-24, -39), T(-14, -34), T(-2, -30.6), T(8, -31), T(20, -36)); t.Bend(Gold.Hi, T(-24, -39.6), T(-14, -34.6), T(-2, -31.2), T(8, -31.6), T(20, -36.6)); t.Bend(Coat.Dark, T(-25, -35), T(-15, -31), T(-7, -29)); });
        // ---- head, after the portrait
        public void HeadPart()
        {
            At(Neck, HeadRot, S, new(45, 68)); Is = Mat.Fur; Ball(CoalFar, 8, 77, 16, 11, 11).Spot(CoalFar.Dark, 78, 18, 5.6, 6).Ball(Coal, 9, 20, 16, 12.5, 12.5).Spot(Coal.Dark, 21.5, 18.5, 6.8, 7.2).Line(Coal.Light, 15, 20, 17, 24).Line(Coal.Light, 19, 22, 20, 25);
            Is = Mat.Fur; Hard(Fur, 8, 12, 46, 3, 57, 10, 57, 6, 66, 16, 65, 17, 72, 30, 70); Soft(Fur, 17, 9, 42, 13, 25, 26, 13, 47, 9, 67, 13, 81, 25, 87, 42, 82, 58, 66, 70, 34, 71, 15, 61);
            Flat(Fur.Mid, 10, 48, 16, 60, 26, 66, 20, 67, 12, 60); foreach (var (x, y) in new[] { (16, 52), (20, 60), (28, 66), (24, 55) }) Bend(Fur.Dark, x, y, x - 1.6, y + 3, x - 4, y + 5); foreach (var (x, y) in new[] { (44, 13), (48, 11), (52, 13) }) Bend(Fur.Dark, x, y + 4, x + 1, y + 1, x + 1.4, y - 2);
            Spot(Coal.Dark, 37, 41, 10, 14, 34).Spot(Coal.Mid, 38, 39.5, 7.8, 11.5, 34).Spot(Coal.Dark, 72, 39, 7, 12, -24).Spot(Coal.Mid, 71.6, 37.8, 5, 9.4, -24);
            if (Eye == 0) { Blob(Coal.Light, 31, 40, 35, 34, 43, 34, 47, 40, 45, 45, 38, 47, 32, 45).Band(Nk, 1, 30, 43, 36, 47, 42, 47, 47, 43).Blob(Coal.Light, 67, 37, 71, 32, 76, 34, 77, 40, 74, 44, 68, 43).Band(Nk, 1, 66, 41, 70, 44.6, 74, 44.4, 78, 40); }
            else { Blob(Coal.Light, 30, 41, 35, 33, 43, 33, 47, 39, 47, 42, 31, 42); Flat(White, 31, 42, 47, 42, 44, 47.6, 34, 47.6).Spot(BrassC, 41.4, 43.8, 3.4, 3.6).Spot(Nk, 41.6, 43.8, 1.8, 2.4).Dots(White, 2, 40, 42.4).Band(Nk, .9, 28.6, 41.4, 38, 41, 48, 41.6).Line(Coal.Light, 33, 49.4, 43, 49.4); Blob(Coal.Light, 66, 39, 69, 32, 75, 32, 78, 38, 77, 40, 67, 40); Flat(White, 67, 40, 77.4, 40, 75, 45, 68, 45.4).Spot(BrassC, 73, 41.8, 2.9, 3.2).Spot(Nk, 73.2, 41.8, 1.6, 2.2).Dots(White, 2, 72, 40.4).Band(Nk, .9, 65.4, 39.6, 72, 39, 78.4, 39.4); }
            Band(Fur.Dark, .5, 33, 25, 38, 22.4, 44, 22.4).Band(Fur.Dark, .5, 66, 19.6, 70, 18.8, 73, 20.4);
            if (Mouth > 0) { Spot(Fur.Line, 62, 63.5, 9.6, 7).Spot(Rgba.Hex("6E1E2A"), 62.4, 63.6, 8.4, 6).Spot(Rgba.Hex("D86A62"), 61, 66.4, 5.4, 2.8); }
            Spot(Fur.Dark, 62, 56.5, 17.5, 10).Spot(Fur.Light, 61.4, 55, 17, 9.4).Spot(White, 58, 52, 9, 4).Blob(Nk, 55, 46.6, 63, 45, 71, 46.4, 71, 50, 66, 54.4, 60, 54.4, 55, 50).Band(Coal.Hi, .6, 59, 47.4, 65, 47.2).Line(Nk, 64, 54, 64, 58); if (Mouth > 0) Band(Nk, .7, 50, 60, 57, 62.6, 64, 59, 70, 62, 75, 59); else Band(Nk, .7, 47, 57.6, 53, 61, 60, 60, 64, 58, 69, 61, 75, 60, 78, 57); Dots(Fur.Dark, 2, 51, 55, 54, 57.6, 72, 56);
            if (Mouth == 0) { Pt m = X(74, 60.6); double sp = HeadRot + Sprig; Add(Mat.Metal, Nk, t => { t.Ribbon([m, m + Dir(12 + sp, 13), m + Dir(8 + sp, 27)], 2.4, 2.2, 1.8).Vol(Cane, 2); }); foreach (var (d, len, at) in new[] { (-62.0, 24.0, 15.0), (-14, 24, 24), (46, 19, 19) }) { Pt q = m + Dir(10 + sp, at), g = Dir(d + sp), o = Norm(g); Add(Mat.Metal, Nk, t => { t.Shape([q, q + g * len * .4 + o * 5, q + g * len, q + g * len * .4 - o * 5]).Vol(Cane, 4); t.Bend(Cane.Dark, q, q + g * len * .5, q + g * len * .8); }); } }
        }
        // ---- arms
        public void Arm(bool far)
        {
            Ramp r = far ? CoalFar : Coal; Pt s = far ? ShF : ShN, h = far ? HandF : HandN; Pt? fix = far ? ElbF : ElbN; Pt e; if (fix is Pt q0) e = q0; else (e, h) = Ik(s, h, 19 * K, 18 * K, far ? EF : EN); Pt u = Unit(h - e), n = Norm(u);
            Add(Mat.Fur, r.Line, t => t.Ribbon([s, Mix(s, e, .5), e], 21, 22, 19).Vol(r, 12)); Add(Mat.Fur, r.Line, t => { t.Disc(e, 19, 19); t.Ribbon([e, Mix(e, h, .5), h - u * 6], 19, 20, 15).Vol(r, 11); foreach (double k in new[] { .3, .5 }) { Pt m = Mix(e, h, k); t.Bend(r.Light, m + n * 5, m + n * 8 + u * 4, m + n * 8 + u * 9); t.Bend(r.Dark, m - n * 5, m - n * 3 + u * 5, m - n * 4 + u * 9); } });
            if (Pocket && far) { Add(Mat.Cloth, Coat.Line, t => { t.Shape([T(10, -7), T(29, -8), T(31, 7), T(13, 9)]).Vol(Coat, 6); t.Band(GoldC, 1.6, T(10, -5.4), T(29, -6.4)); t.Band(Lime, 1.2, T(16, 0), T(20, 3.4), T(26, -2)); }); Plate(s, e, far); return; }
            Paw(h, u, far, far ? OpenF : OpenN); Pt w = h - u * 13; Add(Mat.Gold, Nk, t => t.Ribbon([w - n * 17, w + u * 2, w + n * 17], 3.8, 4, 3.8).Vol(far ? Brass : Gold, 3)); Plate(s, e, far);
        }
        void Paw(Pt h, Pt u, bool far, bool open)
        {
            Ramp r = far ? CoalFar : Coal; double a = Ang(default, u); Pt F(double x, double y) => h + (P(x, y) * K).Rotate(a);
            if (!open) { Add(Mat.Fur, Nk, t => t.Disc(F(1.6, 0), 17, 16).Vol(r, 9)); foreach (double k in new[] { -5.0, -1.7, 1.7, 5 }) Add(Mat.Fur, r.Line, t => t.Disc(F(5.6 - Math.Abs(k) * .3, k), 6, 4.6, a).Vol(r, 4)); return; }
            Add(Mat.Fur, Nk, t => { t.Disc(F(3.6, 0), 17, 17); foreach (double k in new[] { -62.0, -24, 14, 52 }) t.Disc(F(3.6, 0) + Dir(a + k, 19), 7.4, 7.4); t.Vol(r, 8); Pt c = F(4, 0); t.Spot(c, 9.4, 8.6, PadD).Spot(c - P(1, 1), 7.4, 6.6, Pad); foreach (double k in new[] { -62.0, -24, 14, 52 }) t.Spot(F(3.6, 0) + Dir(a + k, 20), 3.6, 3.4, Pad); });
        }
        void Plate(Pt s, Pt e, bool far)
        {
            double a = Lean + ((Ang(s, e) - 90 - Lean) % 360 + 540) % 360 * .3 - 54; Ramp b = far ? CaneFar : Cane; double k = far ? .86 : 1.04; Pt F(double x, double y) => s + (P(far ? -x : x, y) * (k * K)).Rotate(a);
            Add(Mat.Metal, Nk, t =>
            {
                t.Shape([F(-13, -3), F(-10, -9), F(-2, -12), F(7, -11), F(12, -5), F(13, 7), F(9, 11), F(6, 7.5), F(1.6, 12), F(-2, 8.5), F(-6, 13), F(-9, 9), F(-13, 11)]).Vol(b, 9);
                foreach (double x in new[] { -7.0, -.5, 6 }) { t.Bend(b.Line, F(x * .8, -12), F(x * 1.02, 0), F(x * 1.08, 11)); t.Bend(b.Light, F(x * .8 + 1.4, -9), F(x + 1.6, -1), F(x + 1.7, 7)); t.Bend(b.Hi, F(x * .8 + 2.2, -8), F(x + 2.4, -4)); }
                t.Band(b.Dark, .9, F(-13, 1), F(-7, -1), F(0, -1.5), F(6, -1), F(13, 1)); t.Bend(b.Hi, F(-13, 2.2), F(-7, .2), F(0, -.3), F(6, .2), F(13, 2.2)); t.Band(far ? BrassC : GoldC, 1.6, F(-11.4, -6.4), F(-2, -9), F(11, -6));
                // a spray wave with drips
                Rgba c = far ? Tang : Sky; t.Band(c, 1.9, F(-11, 5), F(-7, 3), F(-3, 5.4), F(1, 3), F(5, 5.4), F(10, 3)); foreach (double x in new[] { -7.0, 1, 6 }) t.Band(c, 1, F(x, 4), F(x, 8)); if (!far) t.Spot(F(8, -3), 3, 3, Tang);
            });
        }
    }

    static void Arc(PixelCanvas o, Pt c, double r0, double r1, double from, double sweep, Rgba a, Rgba b, Rgba d)
    { for (int y = 0; y < o.Height; y++) for (int x = 0; x < o.Width; x++) { double dx = x + .5 - c.X, dy = y + .5 - c.Y, r = Math.Sqrt(dx * dx + dy * dy); if (r < r0 || r > r1) continue; double v = ((Math.Atan2(dy, dx) * 57.2958 - from) % 360 + 360) % 360 / sweep; if (v > 1) continue; double q = (r - r0) / (r1 - r0); if (Math.Abs(q - .5) * 2 > 1.05 - v * .9 + Math.Sin(v * 30) * .06) continue; o.Set(x, y, q > .72 ? a : q > .34 ? b : d); } }
    static void Puff(PixelCanvas o, double x, double y, double s, int seed) { for (int i = 0; i < 9; i++) { double r = (5 + Rnd(i, seed) * 9) * s; Pt p = P(x + (Rnd(i, seed + 1) - .5) * 90 * s, y - r * .6); o.Ellipse(p, r + 1.6, r + 1.6, Nk); } for (int i = 0; i < 9; i++) { double r = (5 + Rnd(i, seed) * 9) * s; Pt p = P(x + (Rnd(i, seed + 1) - .5) * 90 * s, y - r * .6); o.Ellipse(p, r, r, Rgba.Hex("7D8796")); o.Ellipse(p - P(r * .25, r * .3), r * .66, r * .6, Rgba.Hex("B8BEC6")); } }
    /// <summary>A fat blob of paint: arms with round ends, drops flying off, drips running down.</summary>
    static void Splat(PixelCanvas o, Pt c, double r, double reach, int n, int seed, double drip, params (double grow, Rgba col)[] layers)
    {
        foreach (var (g, col) in layers)
        {
            o.Ellipse(c, Math.Max(1, r + g), Math.Max(1, (r + g) * .92), col);
            for (int i = 0; i < n; i++)
            {
                // arms swell at the root, thin out, and end in a small bead; the inner colors never reach the bead
                double a = i * 360.0 / n + Rnd(i, seed) * 14, big = Rnd(i, seed + 1), l = r + reach * (.25 + big * .9), w = r * (.05 + Rnd(i, seed + 2) * .055), root = r * .26; Pt F(double q, double b) => c + Dir(a, q) + Dir(a + 90, b);
                if (g < -4) { o.Poly([F(r * .7, -root), F(r + g * .4, -root * .5), F(r + (l - r) * .45, 0), F(r + g * .4, root * .5), F(r * .7, root)], col); continue; }
                o.Poly([F(r * .8, -root * 1.3 - g), F(r + g, -root * .7 - g), F(r + (l - r) * .5, -w * .55 - g), F(l, -w * .5 - g), F(l, w * .5 + g), F(r + (l - r) * .5, w * .55 + g), F(r + g, root * .7 + g), F(r * .8, root * 1.3 + g)], col); o.Ellipse(F(l, 0), w + g, w + g, col);
                if (i % 2 == 0) { Pt d = F(l + w * 3.6, w * .8); o.Ellipse(d, w * .6 + g, w * .6 + g, col); }
            }
            if (drip > 0) for (int i = 0; i < 6; i++) { double x = c.X + (i - 2.5) * r * .34, l = drip * (.4 + Rnd(i, seed + 5) * .6), w = 4 + Rnd(i, seed + 6) * 3; Pt q = P(x, c.Y + r * .7); o.Limb(q, q + P(0, l), w + 2 + g, w * .7 + g, col); o.Ellipse(q + P(0, l), w + g, w * 1.2 + g, col); }
        }
    }

    public override PixelCanvas Frame(int i)
    {
        var g = new Panda { Light = Unit(P(-.5, -.8)) }; Action<PixelCanvas> back = null, front = null;
        void Body(int staff) { if (staff == 0) g.Staff(); if (!g.Pocket && staff != 3) g.Arm(true); g.Leg(true); g.Leg(false); g.Hips(); g.Trunk(); if (g.Pocket) g.Arm(true); g.Hood(); if (staff == 1) g.Staff(false); g.HeadPart(); if (staff == 2) g.Staff(false); if (staff == 3) g.Arm(true); g.Arm(false); }
        switch (i)
        {
            case 0: // one step, on the boom
                g.Pocket = true; g.HandF = P(214, 226); g.Hip = P(152, 230); g.Lean = -5; g.HeadRot = -3; g.FootN = P(104, 302); g.TiltN = 14; g.FootF = P(212, 300); g.TiltF = -16; g.HandN = P(170, 192); g.EN = 1; g.StaffAt = g.HandN; g.StaffDir = 212; g.Grip = 46; g.Drag = 3; g.Lift = 1; g.Sprig = -8; Body(1); break;
            case 1: // one step, on the bap: the head goes down with it
                g.Pocket = true; g.HandF = P(216, 232); g.Hip = P(158, 236); g.Lean = 2; g.HeadRot = 9; g.HeadD = P(6, 6); g.Eye = 0; g.FootN = P(190, 304); g.FootF = P(138, 303); g.TiltF = 6; g.HandN = P(174, 200); g.StaffAt = g.HandN; g.StaffDir = 216; g.Grip = 46; g.Drag = 1; g.Belly = 1.4; g.Sprig = 10; g.Sway = .3; Body(1); break;
            case 2: // is this thing on?
                g.Pocket = true; g.HandF = P(218, 226); g.Hip = P(152, 231); g.Lean = -3; g.HeadRot = 3; g.HeadD = P(-2, 4); g.HandN = P(226, 206); g.EN = 1; g.StaffAt = P(232, 206); g.StaffDir = 274; g.Grip = 118; g.Mouth = 1; Body(2); break;
            case 3: // round it goes, in front
                g.OpenF = true; g.HandF = P(252, 146); g.EF = 1; g.Hip = P(154, 231); g.Lean = -4; g.HeadRot = -4; g.HandN = P(186, 206); g.StaffAt = g.HandN; g.StaffDir = 330; g.Grip = 99; g.Drag = 1; g.Lift = 1; Body(2); front = o => { Pt c = P(186, 206); Arc(o, c, 84, 108, 340, 150, GoldC, Tang, Rgba.Hex("9A4A20")); Arc(o, c, 78, 100, 160, 150, Lime, Bam, Jade); }; break;
            case 4: // and round behind his back, no looking
                g.OpenN = true; g.OpenF = true; g.HandN = P(66, 150); g.EN = 1; g.HandF = P(254, 150); g.EF = -1; g.Hip = P(160, 230); g.Lean = 2; g.HeadRot = 3; g.Eye = 0; g.StaffAt = P(160, 150); g.StaffDir = 198; g.Grip = 104; g.Drag = -1; g.Lift = 2; g.Sway = .5; Body(0); back = o => { Pt c = P(160, 150); Arc(o, c, 92, 122, 206, 140, GoldC, Tang, Rgba.Hex("9A4A20")); Arc(o, c, 92, 122, 26, 140, Lime, Bam, Jade); }; break;
            case 5: // planted. the floor heard it
                g.Hip = P(158, 246); g.Lean = -8; g.HeadRot = 4; g.HeadD = P(4, 6); g.HandN = P(48, 196); g.EN = 1; g.StaffAt = P(44, 304); g.StaffDir = 272; g.OpenF = true; g.HandF = P(262, 196); g.EF = -1; g.FootN = P(110, 304); g.FootF = P(220, 304); g.Belly = 2.4; g.Lift = 4; g.Drag = 1; g.Mouth = 1; Body(2); back = o => { Puff(o, 50, 304, 1.15, 3); Splat(o, P(46, 296), 16, 26, 11, 8, 0, (3, Nk), (0, Lime), (-6, Cream)); }; break;
            default: // your turn
                bool b = i == 7; g.HeadRot = b ? -1 : -11; g.HeadD = b ? P(4, 4) : P(-1, 1); g.Lean = b ? -2 : -5; g.Belly = b ? .8 : 0; g.Hip = P(162, 231); g.ElbN = g.T(-22, -12); g.HandN = g.T(12, -17); g.ElbF = g.T(25, -13); g.HandF = g.T(-6, -14); g.Drag = b ? .8 : 4; g.Lift = b ? .2 : 3; g.Sprig = b ? 14 : -10; g.Sway = b ? .5 : 0; g.FootN = P(112, 304); g.TiltN = 0; g.FootF = P(212, 304); g.Staff(); Body(3); break;
        }
        g.Floor(); g.Grade((x, y, c, m) => { double u = Math.Clamp((y - 190) / 150.0, 0, 1); return c.To(Rgba.Hex("14182A"), u * .26); });
        g.Rim(-1, 0, Rgba.Hex("FFC878"), 1); g.Rim(1, 0, Rgba.Hex("3E8AB4"), 2); g.Rim(0, -1, Rgba.Hex("FFE8B0"), 1); g.Ink(Nk); g.Floor(); if (back != null) g.After(back); if (front != null) { var o = new PixelCanvas(320, 320); front(o); g.C.Blit(o, 0, 0); }
        g.Floor(); return g.C;
    }

    public override PixelCanvas Back()
    {
        var s = new Stage(W, H); var Tile = Stage.Pal("0A0B0F", "15181F", "232833", "39404C", "5A6470", "8E98A0", "C8CCC4"); var Steel = Stage.Pal("0B0C11", "1A1D26", "2B303C", "464D5A", "6E7682", "A8AEB4", "E4E4DC"); var Warm = Stage.Pal("140C0A", "3A2014", "7A4A20", "D08A34", "FFC864", "FFF0C0"); var Floor = Stage.Pal("0A0A0D", "14151B", "22242D", "363944", "545A66", "828A92");
        Rgba[] G(Rgba c) => [c.Mul(.12, .12, .16), c.Mul(.36, .36, .42), c.Mul(.7, .7, .74), c, c.To(White, .4)]; var gL = G(Lime); var gJ = G(Jade); var gT = G(Tang); var gS = G(Sky); var gG = G(GoldC); var gK = Stage.Pal("08080B", "101118", "1A1C26");
        // vaulted ceiling and tiles
        s.Z = 1; s.Field(0, 0, W, 306, Tile, (x, y) => { double t = .34 - Math.Abs(x - 220) / 900.0; int row = (int)y / 9, off = row % 2 * 8; if ((int)y % 9 == 0 || ((int)x + off) % 16 == 0) t -= .1; else if (Rnd(((int)x + off) / 16, row) > .93) t -= .1; return t + (y < 30 ? -.14 : 0); });
        for (int k = 0; k < 6; k++) { s.Rect(0, 34 + k, W, 1, k < 1 || k > 4 ? Tile : Warm, k < 1 || k > 4 ? .1 : .34); }
        // the train behind him, end to end one long mural
        s.Z = .8; double tx = -20, ty = 66, tw = 466, th = 206; s.Box(tx, ty, tw, th, Steel, .4, .16); s.Rect(tx, ty + 6, tw, 3, Steel, .6); s.Rect(tx, ty + 86, tw, 2, Steel, .24); s.Rect(tx, ty + 180, tw, 26, Steel, .22); for (int x = 0; x < 440; x += 6) s.Rect(x, ty + 182, 1, 20, Steel, .12);
        s.Poly(Steel, .34, 446, 66, 456, 74, 458, 262, 446, 272); s.Rect(446, 74, 2, 190, Steel, .62);
        void Win(double x, double w) { s.Rect(x - 3, 88, w + 6, 56, Steel, .18); s.Field(x, 91, w, 50, Warm, (i, j) => .7 - (j - 91) * .004 - ((i - x + j - 91) % 34 is > 4 and < 10 ? -.12 : 0)); s.Rect(x + w / 2, 91, 1, 50, Steel, .16); s.Rect(x, 104, w, 2, Steel, .3); for (int k = 0; k < 3; k++) s.Line(Steel, .24, 1.2, x + 6 + k * (w - 12) / 2, 104, x + 6 + k * (w - 12) / 2, 113); }
        Win(8, 62); Win(170, 100); Win(364, 62); foreach (double dx in new[] { 92.0, 288 }) { s.Box(dx - 4, 82, 64, 184, Steel, .3, .1); s.Rect(dx + 27, 84, 2, 180, Steel, .1); foreach (double q in new[] { 3.0, 32 }) { s.Rect(dx + q - 1, 90, 23, 54, Steel, .16); s.Rect(dx + q + 1, 92, 19, 50, Warm, .66); } }
        // paint: clouds, arrows, stalks of bamboo, a crown. never a letter
        void Cloud(double x, double y, double r, Rgba[] p, int seed) { for (int pass = 0; pass < 3; pass++) for (int k = 0; k < 7; k++) { double a = k * .9 + seed, q = r * (.45 + Rnd(k, seed) * .25); s.Disc(x + Math.Cos(a) * r * .9, y + Math.Sin(a) * r * .42, q + 4 - pass * 4, q * .8 + 4 - pass * 4, pass == 0 ? gK : p, (u, v) => pass == 0 ? .2 : pass == 1 ? .8 : .56 - v * .16); } }
        void Arrow(double x, double y, double d, double l, double w, Rgba[] p) { Pt o = P(x, y); Pt F(double a, double b) => o + P(a, b).Rotate(d); foreach (var (g, c, t) in new[] { (4.0, gK, .2), (0, p, .62) }) { Pt[] v = [F(-g, -w / 2 - g), F(l * .6, -w / 2 - g), F(l * .6 - g * .4, -w * 1.2 - g * 1.8), F(l + g * 2, 0), F(l * .6 - g * .4, w * 1.2 + g * 1.8), F(l * .6, w / 2 + g), F(-g, w / 2 + g)]; s.Shape(c, (i, j) => t + (c == gK ? 0 : (j - y) * -.008), v); } s.Line(p, .95, 1, F(4, -w * .24).X, F(4, -w * .24).Y, F(l * .55, -w * .24).X, F(l * .55, -w * .24).Y); }
        s.Z = .78; Cloud(40, 204, 40, gS, 2); Cloud(396, 206, 42, gT, 5); Cloud(140, 214, 40, gJ, 3); Cloud(300, 214, 40, gJ, 8);
        foreach (var (x, h, l) in new[] { (100.0, 116.0, -7.0), (128, 146, -3), (318, 140, 4), (346, 112, 8) }) { for (int k = 0; k < 5; k++) { double y0 = 262 - h * k / 5, y1 = 262 - h * (k + 1) / 5 + 2, a = x + l * k, b = x + l * (k + 1); s.Line(gK, .2, 12, a, y0, b, y1); s.Line(gL, .52, 8.6, a, y0 - 2, b, y1 + 1); s.Line(gL, .82, 2.4, a - 4, y0 - 4, b - 4, y1 + 3); s.Line(gK, .3, 1, a - 9, y0, a + 9, y0); } }
        Arrow(56, 238, -28, 60, 13, gG); Arrow(396, 232, 208, 56, 13, gS); s.Shape(gK, (_, _) => .2, [P(174, 262), P(168, 198), P(192, 216), P(220, 184), P(248, 216), P(272, 198), P(266, 262)]); s.Shape(gG, (i, j) => .72 - (j - 190) * .004, [P(180, 256), P(175, 210), P(194, 225), P(220, 194), P(246, 225), P(265, 210), P(260, 256)]); foreach (double x in new[] { 172.0, 220, 268 }) { double y = x == 220 ? 186 : 200; s.Disc(x, y, 8, 8, gK, (_, _) => .2); s.Disc(x, y, 5, 5, gT, (u, v) => .7 - v * .2); }
        foreach (var (x, y, l, p) in new[] { (30.0, 226.0, 22.0, gS), (52, 224, 14, gS), (152, 236, 20, gJ), (290, 236, 18, gJ), (384, 228, 26, gT), (412, 226, 16, gT), (196, 254, 16, gG), (242, 254, 12, gG) }) { s.Line(p, .5, 2, x, y, x, y + l); s.Disc(x, y + l, 2.8, 3.4, p, (u, v) => .7); }
        // platform, tunnel mouth to the right
        s.Z = .5; s.Field(0, 272, W, 34, gK, (x, y) => .1); s.Field(0, 296, W, 64, Floor, (x, y) => { double d = (y - 296) / 64, u = (x - 220) / (.5 + d * .9); double t = .32 + d * .1 + (y < 299 ? .2 : 0); if (((int)Math.Floor(u / 46)) != ((int)Math.Floor((u - 1.4) / 46)) || (int)y is 312 or 334) t -= .1; return t; }); s.Field(0, 300, W, 7, Warm, (x, y) => ((int)x + (int)y) % 26 < 18 ? .5 : .3); s.Poly(Wd(), (x, y) => .52 + ((x + y * 2) % 7 == 0 ? .08 : 0) + (y < 322 ? .1 : 0), 96, 320, 346, 320, 376, 352, 62, 352); foreach (double k in new[] { 62.0, 157, 252 }) s.Line(Wd(), .3, .5, 96 + k, 320, 62 + k * 1.25, 352);
        s.Z = .4; foreach (double px in new[] { 520.0 }) { s.Box(px, 0, 34, 300, Tile, .24, .1); for (int y = 8; y < 300; y += 16) s.Rect(px, y, 34, 1, Tile, .1); s.Rect(px - 5, 284, 44, 14, Tile, .2); s.Rect(px, 176, 34, 5, Warm, .26); }
        // crates of records and a boom box beside the pillar, all in the dark
        s.Z = .38; void Crate(double x, double y) { s.Box(x, y, 44, 26, Wd(), .28, .1); s.Rect(x + 3, y + 10, 38, 2, Wd(), .1); for (int k = 0; k < 9; k++) s.Rect(x + 4 + k * 4, y - 6 - k % 3, 3, 8 + k % 3, k % 3 == 0 ? gT : k % 3 == 1 ? gS : gG, .2); } Crate(568, 270); Crate(594, 236); s.Box(566, 244 - 2, 0, 0, Steel, .1);
        s.Light(220, 180, 250, 190, .16, .3, 1); s.Edge(0, -1, .1, .5, .82); s.Shift((x, y, z) => -.2 * Smooth(400, 520, x) - .1 * Smooth(50, -40, x)); var o = s.Resolve();
        // two lamps hang over the platform; the right one is broken
        foreach (var (x, on) in new[] { (110.0, true), (330, true), (590, false) }) { o.Rect((int)x - 1, 0, 2, 26, Nk); o.Poly([P(x - 6, 22), P(x + 6, 22), P(x + 18, 36), P(x - 18, 36)], Nk); o.Rect((int)x - 14, 36, 28, 3, on ? Rgba.Hex("FFF0C0") : Rgba.Hex("2B303C")); if (on) o.Beam(P(x, 34), P(x - 96, 350), P(x + 96, 350), Rgba.Hex("FFC864"), .24, .9); }
        o.Ellipse(P(500, 150), 5, 5, Nk); o.Ellipse(P(500, 150), 3, 3, Jade); o.Glow(500, 150, 26, 26, Bam, .3); o.Glow(220, 338, 190, 22, Rgba.Hex("FFC864"), .26); return o;
    }
    static Rgba[] Wd() => Stage.Pal("140C0A", "2E1C14", "583A24", "8A6238", "C0945A", "E8C890");
    public override PixelCanvas Front()
    {
        var s = new Stage(W, H); var K = Stage.Pal("08080B", "101219", "1C202B", "343A48", "6A7482", "FFC864", "FFF0C0"); var C = Stage.Pal("08080B", "1A2420", "2F7D4F", "7FB03A", "B6E34A"); var T = Stage.Pal("08080B", "3A1C10", "9A4A20", "FF8A3D", "FFC890");
        // the boom box, close to us
        s.Z = .3;  s.Line(K, .4, 2.4, -20, 276, -14, 262, 66, 262, 72, 276); s.Box(-34, 276, 118, 92, K, .26, .22); s.Rect(-30, 282, 110, 12, K, .14); for (int k = 0; k < 8; k++) s.Rect(-22 + k * 12, 284, 8, 8, k is 2 or 5 ? T : K, .52); foreach (double x in new[] { -8.0, 58 }) { s.Disc(x, 328, 25, 25, K, (u, v) => { double d = Math.Sqrt(u * u + v * v); return d > .88 ? .58 - (u + v) * .1 : d > .4 ? .16 + ((int)(d * 18) % 3 == 0 ? .1 : 0) + (u + v) * .06 : .4 - (u + v) * .14; }); } s.Box(13, 300, 26, 20, K, .16, .2); foreach (double x in new[] { 20.0, 32 }) s.Disc(x, 310, 4, 4, K, (u, v) => .5); for (int k = 0; k < 6; k++) s.Rect(15 + k * 4, 342 - Rnd(k, 3) * 12, 3, 14, C, .8);
        // spray cans and a cap on the other side
        void Can(double x, double y, Rgba[] p, double t) { s.Rect(x, y, 17, 60, p, t); s.Rect(x, y, 3, 60, p, t + .24); s.Rect(x + 13, y, 4, 60, p, t - .16); s.Poly(K, .4, x, y, x + 4, y - 7, x + 13, y - 7, x + 17, y); s.Rect(x + 5, y - 13, 7, 7, p, t + .1); s.Rect(x, y + 12, 17, 3, K, .5); } Can(592, 326, C, .34); Can(614, 316, T, .3); Can(572, 338, K, .3);
        // cables from the ceiling
        s.Bend(K, .2, 2.4, -6, 26, 60, 64, 160, 30, 250, -10); s.Bend(K, .2, 2, 420, -6, 500, 30, 580, 26, 646, -4); s.Edge(0, -1, .16, 0, 1); return s.Resolve();
    }
    public override PixelCanvas Flash(int i)
    {
        // A can bursts behind him: fat outlined paint, drops, arrows, and then it runs down the wall.
        var o = new PixelCanvas(W, H); Pt c = P(220, 178);
        void Arrow(double d, double from, double l, double w, Rgba col, Rgba hi) { Pt F(double a, double b) => c + P(from + a, b).Rotate(d); foreach (var (g, k) in new[] { (5.0, Nk), (0, col) }) o.Poly([F(-g, -w / 2 - g), F(l * .55, -w / 2 - g), F(l * .55 - g * .4, -w * 1.25 - g * 1.8), F(l + g * 2, 0), F(l * .55 - g * .4, w * 1.25 + g * 1.8), F(l * .55, w / 2 + g), F(-g, w / 2 + g)], k); o.Limb(F(3, -w * .2), F(l * .5, -w * .2), 1.6, 1.6, hi); }
        switch (i)
        {
            case 0: Splat(o, c, 118, 72, 17, 4, 0, (7, Nk), (0, Lime), (-16, Cream)); break;
            case 1: foreach (var (d, k, h) in new[] { (-152.0, Sky, White), (-118, GoldC, Cream), (-62, Tang, Cream), (-28, Sky, White), (158, Tang, Cream), (22, GoldC, Cream) }) Arrow(d, 184, 74, 18, k, h); Splat(o, c, 142, 74, 19, 9, 46, (8, Nk), (0, Tang)); Splat(o, c, 122, 60, 16, 21, 0, (4, Nk), (0, Lime), (-18, Bam)); break;
            case 2: { var a = new PixelCanvas(W, H); Splat(a, c, 162, 74, 21, 9, 74, (7, Nk), (0, Bam), (-7, Lime)); for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { double e = Math.Sqrt(Math.Pow((x - c.X) / 1.02, 2) + Math.Pow(y - c.Y, 2)) + Math.Sin(Math.Atan2(y - c.Y, x - c.X) * 13 + 1) * 5; if (e < 146) a.Px[y * W + x] = Rgba.Clear; else if (e < 151 && a.Px[y * W + x].A > 0) a.Px[y * W + x] = Nk; } o.Blit(a, 0, 0); foreach (var (d, k, h) in new[] { (-152.0, Sky, White), (-118, GoldC, Cream), (-62, Tang, Cream), (-28, Sky, White) }) Arrow(d, 224, 62, 14, k, h); break; }
            default: for (int k = 0; k < 26; k++) { double a = k * 13.8 + Rnd(k, 2) * 9, l = 150 + Rnd(k, 3) * 90, r = 3 + Rnd(k, 4) * 6; Pt p = c + Dir(a, l); Rgba q = new[] { Lime, Tang, Sky, GoldC }[k % 4]; double run = k % 3 == 0 ? 14 + Rnd(k, 5) * 26 : 0; o.Ellipse(p, r + 2.6, r + 2.6, Nk); if (run > 0) o.Limb(p, p + P(0, run), r * .5 + 2.6, r * .4 + 2.6, Nk); o.Ellipse(p, r, r, q); if (run > 0) o.Limb(p, p + P(0, run), r * .5, r * .4, q); o.Ellipse(p - P(r * .3, r * .3), r * .3, r * .3, White); } break;
        }
        for (int y = 0; y < H; y++) for (int x = 410; x < W; x++) if (1 - Smooth(410, 476, x) <= PixelCanvas.Bayer(x, y)) o.Px[y * W + x] = Rgba.Clear; return o;
    }
}

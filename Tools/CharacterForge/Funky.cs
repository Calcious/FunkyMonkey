using ForgeCore;
using static CharacterForge.FunkyLook;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>Shoulder: in the near hand like Hand, but the blade lies on his shoulder, in front of his body and behind his head.</summary>
public enum Grip { Hand, Tail, Foot, Body, Teeth, Shoulder }
public enum FunkyFace { Sly, Smirk, Fierce, Hurt, Cackle, Tongue }

/// <summary>Everything that can be posed. Distances are pixels from the foot point, Y up is negative.</summary>
public sealed class FunkyPose
{
    // body. Roll turns the whole figure around the hip, for flips and handstands.
    public double HipX = -3, HipY = -29, Lean = 9, HeadX = 0, HeadY = 0, HeadRot = 0, Roll = 0, OffX = 0, OffY = 0;
    // feet: ankle position on the ground, height, rotation of the foot
    public double NX = -10, NY = 0, NR = 0, FX = 9, FY = 0, FR = 0;
    // hands relative to their shoulder, and elbow side. With NPlant or FPlant they are measured from the ground point instead.
    public double HNX = -6, HNY = 19, HFX = 9, HFY = 10, EN = 1, EF = 1;
    // cloth: Drag pushes hems backwards, Lift upwards. Hat adds tilt, HatY raises it off the head.
    public double Drag = 0, Lift = 0, Hat = 0, HatY = 0;
    // tail: direction it leaves the body, then how it bends along its length (degrees over the whole tail, and extra at the end)
    public double Tail = 165, Bend = 75, Curl = 150;
    public double Sword = 0, Blade = 1, Saya = 22, KneeN = -1, KneeF = -1;
    public bool Drawn = false, SwordFront = true, TwoHands = false, FarHandOnHilt = true, Back = false, Flip = false, NPlant = false, FPlant = false, HatOff = false, HideHilt = false, FootTop = false, LookBack = false;
    // Grip.Body straps the sword across him like a guitar, handle at (GX, GY) in body space, and the far hand frets it HFX pixels up the blade.
    public double GX = 0, GY = 0, Horned = 0;
    /// <summary>More than 0: the near hand holds the hilt of the sheathed sword, that many pixels from the mouth of the sheath.</summary>
    public double Pull = 0;
    /// <summary>How much longer than the carried blade the game shows it: 0 as carried (42 px), 1 as in a swing (63 px). The picture itself stays the same.</summary>
    public double Grown = 0;
    /// <summary>That hand throws the metal horns sign, turned by Horned degrees.</summary>
    public bool HornN = false, HornF = false;
    /// <summary>That hand is open, fingers spread, turned by Palmed degrees.</summary>
    public bool PalmN = false, PalmF = false; public double Palmed = 0;
    public Grip Held = Grip.Hand; public FunkyFace Face = FunkyFace.Sly;
    public Action<Fig, FunkyRig> Before, After;
    public FunkyPose With(Action<FunkyPose> f) { var p = (FunkyPose)MemberwiseClone(); p.Before = p.After = null; f(p); return p; }

    static readonly System.Reflection.FieldInfo[] D = typeof(FunkyPose).GetFields().Where(f => f.FieldType == typeof(double)).ToArray();
    /// <summary>In-between: numbers blend, switches come from the nearer key.</summary>
    public static FunkyPose Mix(FunkyPose a, FunkyPose b, double t)
    {
        var p = (t < .5 ? a : b).With(_ => { });
        foreach (var f in D) f.SetValue(p, (double)f.GetValue(a) + ((double)f.GetValue(b) - (double)f.GetValue(a)) * t);
        return p;
    }
}

/// <summary>Turns a pose into joints, then paints Funky back to front.</summary>
public sealed partial class FunkyRig
{
    public const int Width = 192, Height = 144, Ground = 136, CX = 96;
    const double Thigh = 15, Shin = 16, Upper = 12, Fore = 13, TailLength = 50, BladeLength = 33;
    public Pt Hip, Neck, ShN, ShF, ElN, ElF, HaN, HaF, KnN, KnF, AnN, AnF, TailTip; public double TailAngle; List<Pt> tail;
    readonly FunkyPose p; readonly Fig g = new(Width, Height); public readonly FunkyLook Look;
    Ramp Haori => Look.Haori; Ramp HaoriFar => Look.HaoriFar; Ramp Hakama => Look.Hakama; Ramp HakamaFar => Look.HakamaFar; Ramp Obi => Look.Obi; Ramp Saya => Look.Saya;

    FunkyRig(FunkyPose pose, FunkyLook look, bool bare = false) { p = pose; Look = look; g.Bare = bare; }
    double Turn => p.Lean + p.Roll;
    Pt T(double x, double y) => Hip + new Pt(x, y).Rotate(Turn);
    Pt W(double x, double y) { Pt h = new(p.HipX, p.HipY); return new Pt(CX + p.OffX, Ground + p.OffY) + h + (new Pt(x, y) - h).Rotate(p.Roll); }

    /// <param name="bare">Without the sword, to see which pixels are the sword.</param>
    public static Fig Draw(FunkyPose pose, FunkyLook look, bool bare = false)
    {
        var r = new FunkyRig(pose, look, bare); r.Solve(); pose.Before?.Invoke(r.g, r); r.Paint(); r.g.ClearBelow(Ground);
        r.g.Rim(m => m switch { Mat.Fur => Rgba.Hex("E0705E"), Mat.Hair => look.Straw.Hi, Mat.Cloth => look.Haori.Hi, Mat.Pants => look.Hakama.Hi, _ => Rgba.Clear }, -1, 0);
        r.g.Finish(Ink); if (pose.After != null) { r.g.Was = (Rgba[])r.g.C.Px.Clone(); pose.After(r.g, r); var before = r.g.Was; r.g.Now++; for (int i = 0; i < before.Length; i++) if (before[i].A > 0 && before[i] != r.g.C.Px[i] && !r.g.Swords.Any(s => s.Order == r.g.Order[i])) r.g.Order[i] = r.g.Now; }
        return pose.Flip ? r.g.Flipped() : r.g;
    }

    /// <summary>Butt of the blade at the guard hand, and its point.</summary>
    public Pt Handle => p.Held switch { Grip.Tail => TailTip, Grip.Foot => AnN + Dir(p.NR + p.Roll, 5) + Dir(p.NR + p.Roll + 90, 2), Grip.Body => T(p.GX, p.GY), Grip.Teeth => Mouthed, _ => HaN };
    public Pt Tip => Handle + Dir(p.Held is Grip.Tail or Grip.Foot ? p.Sword : p.Sword + p.Roll, BladeLength * p.Blade);
    public static Pt TipOf(FunkyPose pose) { var r = new FunkyRig(pose, FunkyLook.Classic); r.Solve(); Pt t = r.Tip; return pose.Flip ? t with { X = Width - t.X } : t; }

    void Solve()
    {
        Hip = W(p.HipX, p.HipY); Neck = T(3, -18.5); ShN = T(-2.5, -15); ShF = T(5.5, -15.5);
        Pt near = p.Pull > 0 ? Mouth + Dir(SayaAng + 180, p.Pull) : p.NPlant ? new Pt(CX + p.OffX + p.HNX, Ground - 2.5 + p.HNY) : ShN + new Pt(p.HNX, p.HNY).Rotate(p.Roll);
        (ElN, HaN) = Ik(ShN, near, Upper, Fore, p.EN);
        Pt far = p.Drawn && p.Held == Grip.Body ? T(p.GX, p.GY) + Dir(p.Sword + p.Roll, p.HFX) + new Pt(0, 1) : p.TwoHands ? HaN - Dir(p.Sword + p.Roll, 5) : p.FPlant ? new Pt(CX + p.OffX + p.HFX, Ground - 2.5 + p.HFY) : p.FarHandOnHilt ? Mouth + Dir(SayaAng + 180, 5) : ShF + new Pt(p.HFX, p.HFY).Rotate(p.Roll);
        (ElF, HaF) = Ik(ShF, far, Upper, Fore, p.EF);
        (KnN, AnN) = Leg(false); (KnF, AnF) = Leg(true);
        // tail: one curve that tightens toward the tip
        tail = new(); Pt q = T(-3, -1); double a = p.Tail + p.Roll; tail.Add(q);
        for (int i = 1; i <= 25; i++) { double s = i / 25.0; TailAngle = a + p.Bend * s + p.Curl * s * s * s; q += Dir(TailAngle, TailLength / 25); q = q with { Y = Math.Min(q.Y, Ground - 2.2) }; tail.Add(q); }
        TailTip = q;
    }
    (Pt, Pt) Leg(bool far)
    {
        double r = (far ? p.FR : p.NR) + p.Roll; Pt foot = W(far ? p.FX : p.NX, (far ? p.FY : p.NY) - 3.5);
        foot = foot with { Y = Math.Min(foot.Y, Ground - (far ? Look.FootFar : Look.Foot).Below(r)) };
        return Ik(T(far ? 2.5 : -2, 0), foot, Thigh, Shin, far ? p.KneeF : p.KneeN);
    }

    void Paint()
    {
        TailPart(p.Held == Grip.Tail && p.Drawn); if (Look.Night && !p.Back) ScarfEnds();
        if (p.Drawn && p.Held == Grip.Hand && !p.SwordFront) Katana(HaN, p.Sword + p.Roll);
        if (p.Back) Sheath();
        Arm(ShF, ElF, HaF, true, !(p.TwoHands && p.Drawn));
        Skirt(true); if (!p.FootTop) LegPart(true);
        if (!p.Back) Sheath(); if (p.FarHandOnHilt && !p.Drawn && !p.Back && !p.TwoHands) Fist(HaF, true);
        if (!p.FootTop) LegPart(false);
        Skirt(false); Torso();
        if (p.FootTop) { LegPart(true); LegPart(false); }
        if (p.TwoHands && p.Drawn) Fist(HaF, true); if (p.Drawn && p.Held == Grip.Shoulder) Katana(HaN, p.Sword + p.Roll);
        Head(); if (Look.Night && !p.Back) Scarf(); if (p.Drawn && p.Held == Grip.Teeth) Bitten();
        if (p.Drawn && p.Held == Grip.Hand && p.SwordFront) Katana(HaN, p.Sword + p.Roll);
        if (p.Drawn && p.Held == Grip.Body) { Katana(T(p.GX, p.GY), p.Sword + p.Roll); Fist(HaF, true); }
        Arm(ShN, ElN, HaN, false, true);
    }

    void TailPart(bool sword)
    {
        if (sword) Katana(TailTip, p.Sword);
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(tail.Where((_, i) => i % 5 == 0).ToList(), 2.1, 1.9, 1.7, 1.7, 1.8, 1.3).Form(Fur, 1, 1));
        void Ring(int i) => g.Add(Mat.Gold, Rgba.Clear, t => { Pt a = tail[i], b = tail[i + 1]; Pt n = new Pt(-(b - a).Y, (b - a).X); n *= 1.7 / Math.Max(.01, n.Length); t.Free(Gold.Mid, a - n, a + n); });
        Ring(18); Ring(20); if (sword && g.Swords.Count > 0) g.Swords[^1].Tail = g.Now;
    }

    void LegPart(bool far)
    {
        Ramp r = far ? HakamaFar : Hakama; Pt hip = T(far ? 2.5 : -2, 0), knee = far ? KnF : KnN, ankle = far ? AnF : AnN; double rot = (far ? p.FR : p.NR) + p.Roll;
        Pt cuff = Mix(knee, ankle, .5), ax = ankle - knee, n = new Pt(-ax.Y, ax.X) * (1 / Math.Max(1, ax.Length));
        // thin wrapped shin
        g.Add(Mat.Leather, Ink, t =>
        {
            t.Ribbon(new[] { knee, Mix(knee, ankle, .5), ankle }, 2.2, 2, 1.6).Form(far ? HaoriFar : Haori, 1, 1);
            for (double k = .6; k < 1.1; k += .18) { Pt q = Mix(knee, ankle, k); t.Stroke(far ? Obi.Dark : Obi.Mid, q - n * 4, q + n * 4); }
        });
        g.Stamp(far ? Look.FootFar : Look.Foot, ankle, rot, Mat.Skin, Ink);
        if (p.Held == Grip.Foot && p.Drawn && !far) Katana(ankle + Dir(rot, 5) + Dir(rot + 90, 2), p.Sword);
        if (Look.Disco) { Flare(far, r, hip, knee, ankle); return; } if (Look.Riot) { Tartan(far, r, hip, knee, ankle); return; } if (Look.Night) { Slim(far, r, hip, knee, ankle); return; } if (Look.Gala) { Glam(far, r, hip, knee, ankle); return; } if (Look.Golden) { Wide(far, r, hip, knee, ankle); return; } if (Look.Hit) { HitTrousers(far, r, hip, knee, ankle); return; }
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            Pt sag = new Pt(-1 - p.Drag * .2, 1 - p.Lift * .25), k1 = knee + sag * .6;
            t.Ribbon(new[] { hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length)), Mix(hip, knee, .5) + sag * .5, k1, cuff }, 3.6, 4.5, 4.4, 2.8).Form(r, 2, 1, 1);
            t.Stroke(r.Dark, Mix(hip, knee, .3) + new Pt(1, 0), Mix(hip, knee, .85) + new Pt(1, 1), Mix(k1, cuff, .7)); t.Stroke(r.Dark, cuff - n * 4 - ax * .04, cuff + n * 4 - ax * .04);
        });
        if (Look.Flannel && !far) Patch(hip, knee); if (Look.Tour || Look.Flannel) Torn(far, r, hip, knee, cuff, n); if (Look.Neon) Grid(far, r, hip, knee, cuff, n);
        g.Add(Mat.Gold, Rgba.Clear, t => t.Free(Look.Tour || Look.Flannel ? r.Hi : Look.Neon ? (far ? Look.TrimFar : Look.Glow) : far ? Gold.Dark : Gold.Mid, cuff - n * 2.4, cuff + n * 2.4));
    }

    /// <summary>A hole at the knee with threads across it, a smaller one on the thigh, and a frayed cuff.</summary>
    void Torn(bool far, Ramp r, Pt hip, Pt knee, Pt cuff, Pt n)
    {
        Pt a = knee - hip, u = a * (1 / Math.Max(1, a.Length)), m = new(-u.Y, u.X); if (m.X < 0) m *= -1; Pt k = Mix(hip, knee, .86) + m * 1.4, h = Mix(hip, knee, .42) + m * .6;
        void On(Pt q, Rgba c) { int x = (int)Math.Floor(q.X), y = (int)Math.Floor(q.Y); if (x >= 0 && y >= 0 && x < Width && y < Height && g.C.Get(x, y).A > 0 && g.C.Get(x, y) != r.Line) g.C.Set(x, y, c); }
        for (int i = -2; i <= 2; i++) for (int j = -1; j <= 1; j++) On(k + m * i + u * (j * 1.2), j == 0 && i % 2 == 0 ? r.Hi : far ? Fur.Dark : j < 0 ? Fur.Line : Fur.Light);
        if (!far) for (int i = -1; i <= 2; i++) On(h + m * i, i == 0 ? Fur.Mid : r.Hi);
        g.Add(Mat.Leather, Rgba.Clear, t => { Pt d = cuff - knee; d *= 1 / Math.Max(1, d.Length); foreach (int i in new[] { -3, 0, 2 }) t.Free(i == 0 ? r.Hi : r.Light, cuff + n * i, cuff + n * i + d * (i == 0 ? 2 : 1.4)); });
    }
    /// <summary>Faint lines like a computer floor, only where there is already cloth.</summary>
    void Grid(bool far, Ramp r, Pt hip, Pt knee, Pt cuff, Pt n)
    {
        Rgba c = far ? Rgba.Lerp(Look.Grid, r.Mid, .6) : Look.Grid; Pt u = knee - hip; u *= 1 / Math.Max(1, u.Length); Pt m = new(-u.Y, u.X);
        void Line(Pt a, Pt b) { int s = (int)Math.Ceiling(Math.Max(Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y))); for (int i = 0; i <= s; i++) { Pt q = Mix(a, b, (double)i / Math.Max(1, s)); int x = (int)Math.Floor(q.X), y = (int)Math.Floor(q.Y); Rgba p = g.C.Get(x, y); if (p == r.Mid || p == r.Dark) g.C.Set(x, y, c); } }
        foreach (double k in new[] { .35, .68 }) Line(Mix(hip, knee, k) - m * 6, Mix(hip, knee, k) + m * 6); Line(Mix(knee, cuff, .35) - n * 6, Mix(knee, cuff, .35) + n * 6); Line(hip, knee); Line(knee, cuff);
    }

    /// <summary>Tight to the knee, then a bell over the foot, with a gold stripe down the seam.</summary>
    void Flare(bool far, Ramp r, Pt hip, Pt knee, Pt ankle)
    {
        Pt sag = new(-1 - p.Drag * .2, 1 - p.Lift * .25), ax = ankle - knee, n = new Pt(-ax.Y, ax.X) * (1 / Math.Max(1, ax.Length)), hem = knee + ax * .96 + sag * .5, k = knee + sag * .2;
        Pt top = hip + (hip - knee) * (1 / Math.Max(1, (hip - knee).Length));
        g.Add(far ? Mat.Leather : Mat.Pants, r.Line, t =>
        {
            t.Ribbon(new[] { top, Mix(hip, knee, .5) + sag * .3, k, Mix(k, hem, .55), hem }, 3.6, 4.2, 3.3, 4, 6.4).Form(r, 2, 2, 1);
            t.Stroke(r.Dark, Mix(k, hem, .3) - n * 1.5, hem - n * 3.4); t.Stroke(far ? Gold.Dark : Gold.Mid, top, Mix(hip, knee, .5) + sag * .3, k, hem); if (!far) t.Stroke(Gold.Dark, top + n, Mix(hip, knee, .5) + sag * .3 + n, k + n, hem + n);
        });
    }

    double SayaAng => 180 - p.Saya + p.Lean * .5 + p.Roll;
    Pt Mouth => T(5, -3);
    void Sheath()
    {
        double a = p.Back ? 180 - p.Saya + p.Roll : SayaAng; Pt m = p.Back ? T(-5, -2) : Mouth, tip = m + Dir(a, 36), mid = Mix(m, tip, .5) + Dir(a + 90, 1.2);
        tip = tip with { Y = Math.Min(tip.Y, Ground - 2) };
        g.Add(Mat.Metal, Ink, t => { t.Ribbon(new[] { m, mid, tip }, 1.5, 1.5, 1.3).Form(Saya, 1, 1); t.Free(Gold.Mid, tip, tip + Dir(a, 1)); Pt b = Mix(m, tip, .3); t.Free(Obi.Mid, b + new Pt(0, -1), b + new Pt(0, 1)); });
        if (p.Drawn || p.Back || p.HideHilt || g.Bare) return;
        Pt h = m + Dir(a + 180, 11), n = Dir(a + 90, 1);
        g.Add(Mat.Metal, Ink, t => { t.Dash(Look.Accent, CorePalette.Cream, 2, m, h); t.Dash(Look.AccentDark, Look.Accent, 2, m - n, h - n); t.Free(Gold.Mid, m - n * 2.6, m + n * 2.6); t.Dot(h, Gold.Mid); });
        g.Swords.Add(new(m - Dir(a, 3), a, 0, false, g.Now));
    }

    void Skirt(bool far)
    {
        double d = p.Drag, l = p.Lift; Pt G(double x, double y, double k) => T(x, Math.Min(0, y)) + (new Pt(-d * k, Math.Max(0, y) - l * k)).Rotate(p.Roll);
        if (Look.Flannel) { Tails(far, G); return; } if (Look.Riot) { RiotTails(far, G); return; } if (Look.Night) { NightTails(far, G); return; } if (Look.Gala) { GalaTails(far, G); return; } if (Look.Hit) { if (far && !p.Back) HitBack(); else if (!far && !p.Back) HitEmpty(); return; }
        if (Look.Stage) { ShortSkirt(far, G); return; } if (Look.Golden) { GoldenTails(far, G); return; }
        if (far) g.Add(Mat.Cloth, HaoriFar.Line, t => { t.Shape(new[] { G(3, -3, 0), G(6, -3, 0), G(8, 4, .5), G(8.5, 10, 1), G(5, 8, 1) }).Form(HaoriFar, 0, 2); t.Free(Look.TrimFar, G(8, 9.5, 1), G(5, 7.5, 1)); });
        else if (Look.Tour) g.Add(Mat.Cloth, Haori.Line, t =>
        {
            // shirt tail torn into three points
            t.Shape(new[] { G(-5, -4, 0), G(1, -3, 0), G(0, 5, .5), G(-2, 11, 1), G(-4, 6.5, .8), G(-6, 14, 1.15), G(-7.5, 8, .95), G(-11, 12, 1.25), G(-8, 3, .6) }).Form(Haori, 2, 1); t.Stroke(Haori.Dark, G(-2.5, -2, 0), G(-4, 5, .5));
            t.Dot(G(-6, 12.5, 1.15), Look.Trim); t.Dot(G(-2, 9.5, 1), Look.Trim); t.Dot(G(-10, 11, 1.25), Look.Trim);
        });
        else g.Add(Mat.Cloth, Haori.Line, t =>
        {
            var q = new[] { G(-5, -4, 0), G(1, -3, 0), G(-1, 4, .5), G(-4, 11, 1), G(-7, 14, 1.15), G(-12, 13, 1.3), G(-8.5, 4, .6) }; Pt u = new Pt(0, -2).Rotate(p.Roll);
            t.Shape(q).Form(Haori, 2, 1); t.Stroke(Haori.Dark, G(-2.5, -2, 0), G(-4, 5, .5), G(-7, 13, 1.1)); t.Stroke(Haori.Dark, G(-4.5, 0, 0), G(-8.5, 9, .9));
            t.Free(Look.Trim, q[3], q[4], q[5]); t.Free(Look.Hem, q[3] + u, q[4] + u, q[5] + u);
        });
    }

    void Torso()
    {
        if (p.Back)
        {
            if (Look.Flannel) FlannelBack(); else if (Look.Riot) RiotBack(); else if (Look.Night) NightBack(); else if (Look.Gala) GalaBack(); else if (Look.Hit) HitBehind(); else if (Look.Stage) StageBack(); else if (Look.Golden) GoldenBack(); else
            g.Add(Mat.Cloth, Haori.Line, t =>
            {
                t.Shape(new[] { T(-5.5, -16), T(0, -18), T(5.5, -16), T(5, -8), T(4.5, 1), T(-4.5, 1), T(-5, -8) }).Form(Haori, 1, 2);
                if (Look.Tour) return;
                if (Look.Neon) { t.C.Ellipse(T(0, -10), 3.6, 3.6, (_, v) => v < -.1 ? Look.Obi.Light : (int)((v + 1) * 3.6) % 2 == 0 ? Look.Obi.Mid : Look.Haori.Dark); t.Free(Look.Glow, T(-4.5, -15), T(-4, 0)); t.Free(Look.Glow, T(4.5, -15), T(4, 0)); return; } // a setting sun
                t.C.Ellipse(T(0, -10), 3, 3, Gold.Mid); t.C.Ellipse(T(0, -10), 1.7, 1.7, Look.Accent); t.Dot(T(0, -10), Gold.Hi); // record crest
            });
            if (Look.Tour) g.Stamp(Look.Skull, T(0, -8), Math.Round(Turn / 15) * 15, Mat.Cloth, Rgba.Clear);
            g.Add(Mat.Cloth, Obi.Line, t => t.Shape(new[] { T(-4.6, -3.5), T(4.6, -3.5), T(4.6, 0), T(-4.6, 0) }).Form(Obi, 1, 1)); if (Look.Stage) Collar(true); return;
        }
        if (Look.Riot) { RiotVest(); return; } if (Look.Night) { NightCoat(); return; } if (Look.Gala) { GalaCoat(); return; } if (Look.Hit) { HitFront(); return; } if (Look.Stage) { StageKimono(); return; } if (Look.Golden) { GoldenHaori(); return; } if (Look.Flannel) { FlannelShirt(); return; } if (Look.Tour) { BandShirt(); return; } if (Look.Neon) { Jacket(); return; }
        double open = Look.Disco ? 2.2 : 0; // how far the robe falls open over the shirt
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7.5, -10), T(5.5, 0), T(-3, 0) }).Form(Fur, 1, 2));
        if (Look.Disco) g.Add(Mat.Leather, Rgba.Clear, t => { t.Shape(new[] { T(-1, -18), T(4, -12.5), T(7.4, -17), T(8, -10), T(6, 0), T(-3, 0) }).Form(Look.Shirt, 1, 1); });
        g.Add(Mat.Cloth, HaoriFar.Line, t => t.Shape(new[] { T(4.6 + open, -19.5), T(8, -16), T(8.6, -9), T(6.5, -1), T(5 + open, -1), T(6.4 + open * .6, -10) }).Form(HaoriFar, 0, 1));
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-5, -16), T(-2.5, -19), T(-open, -19.5), T(1 - open, -14), T(1.6 - open, -7), T(1.2 - open * .5, 0), T(-4.6, 0), T(-5.6, -8) }).Form(Haori, 2, 1);
            t.Free(Look.Trim, T(.2 - open, -19), T(1.2 - open, -13), T(1.8 - open, -6)); t.Free(Gold.Mid, T(-.8 - open, -19), T(.2 - open, -13), T(.8 - open, -6));
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.6, -4.2), T(5.8, -4.2), T(5.6, 0), T(-4.6, 0) }).Form(Obi, 1, 1); t.Stroke(Gold.Mid, T(1, -5), T(1, 0)); t.Stroke(Gold.Mid, T(3, -5), T(3, 0)); });
        if (Look.Disco) { Lapels(); return; }
        // wooden prayer beads: big round beads, one amber master bead and a tassel that hangs with gravity
        double sw = -p.Drag * .35; Pt low = T(4, -9.4) + new Pt(sw * .4, 0);
        foreach (Pt b in new[] { T(-2.6, -18), T(-2, -14.6), T(.4, -11.6), T(7.6, -12.4), T(8.2, -15.8) }) Bead(b, 2, Look.Bead);
        g.Add(Mat.Leather, Rgba.Clear, t => { Pt e = low + new Pt(sw, 6 - p.Lift * .3).Rotate(Math.Abs(p.Roll) > 90 ? 180 : 0); t.Free(Look.Accent, low, e); t.Free(Look.AccentDark, low + new Pt(1, 1), e + new Pt(1, 0)); });
        Bead(low, 2.4, Look.Master);
    }
    void BandShirt()
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-3, -18), T(4, -21), T(8, -17), T(7, -10), T(-3, -10) }).Form(Fur, 1, 2));
        g.Add(Mat.Cloth, Haori.Line, t => { t.Shape(new[] { T(-5, -16), T(-3.4, -19), T(-1.4, -18.6), T(2.6, -14.6), T(6.6, -17.8), T(8.4, -16.6), T(8.8, -9), T(6.6, 0), T(-4.8, 0), T(-5.8, -8) }).Form(Haori, 1, 1); });
        g.Stamp(Look.Skull, T(2.4, -7.6), Math.Round(Turn / 15) * 15, Mat.Cloth, Rgba.Clear);
        // studded belt
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.8, -3.4), T(6.2, -3.4), T(5.8, .4), T(-4.8, .4) }).Form(Obi, 1, 1); foreach (double x in new[] { -3.5, -1, 4.6 }) t.Dot(T(x, -1.5), Stud.Light); t.Free(Gold.Mid, T(1, -3), T(3, -3), T(3, -.4), T(1, -.4), T(1, -3)); });
        // the beads sit high, like a collar, so the print stays readable
        foreach (Pt b in new[] { T(-3, -16.6), T(-1.4, -13.6), T(1.4, -12), T(8, -13.4), T(8.8, -16.4) }) Bead(b, 1.9, Look.Bead); Bead(T(4.8, -11.6), 2.2, Look.Master);
    }
    void Jacket()
    {
        g.Add(Mat.Fur, Fur.Line, t => t.Shape(new[] { T(-2, -18), T(4, -20), T(7, -16.5), T(7, -10), T(-3, -10) }).Form(Fur, 1, 2));
        g.Add(Mat.Cloth, HaoriFar.Line, t => t.Shape(new[] { T(4.4, -16), T(7.4, -19), T(8.8, -16), T(8.8, -9), T(6.4, 0), T(3.6, 0) }).Form(HaoriFar, 0, 1));
        g.Add(Mat.Cloth, Haori.Line, t =>
        {
            t.Shape(new[] { T(-5, -16), T(-3.6, -20), T(-.6, -20), T(4.4, -13.4), T(4.4, 0), T(-4.8, 0), T(-5.8, -8) }).Form(Haori, 2, 1);
            t.Free(Look.Glow, T(-.6, -20), T(4.4, -13.4), T(4.2, 0)); t.Stroke(Look.Glow, T(-5, -8), T(3.4, -8.6)); t.Stroke(Haori.Hi, T(-4, -9), T(1, -9.6));
        });
        g.Add(Mat.Cloth, Obi.Line, t => { t.Shape(new[] { T(-4.6, -3.6), T(5.8, -3.6), T(5.6, 0), T(-4.6, 0) }).Form(Obi, 1, 1); t.Stroke(Look.Glow, T(2, -4), T(2, 0)); });
        double sw = -p.Drag * .35; Pt low = T(4.6, -10) + new Pt(sw * .4, 0);
        foreach (Pt b in new[] { T(-2.8, -17.6), T(-1.4, -14.4), T(1.2, -11.8), T(8, -13), T(8.4, -16.2) }) Bead(b, 1.9, Look.Bead); Bead(low, 2.3, Look.Master);
    }
    /// <summary>Collar points wide enough to break the outline on both sides, and a chain with a medallion in the gap.</summary>
    void Lapels()
    {
        Pt low = T(4.4, -8.6) + new Pt(-p.Drag * .2, -p.Lift * .15);
        g.Add(Mat.Gold, Rgba.Clear, t => { t.Dash(Gold.Light, Gold.Dark, 1, T(.4, -15), T(1.8, -11), low); t.Dash(Gold.Light, Gold.Dark, 1, T(7.2, -15), T(6.6, -11), low); });
        g.Add(Mat.Cloth, HaoriFar.Line, t => { var q = new[] { T(5.6, -21), T(12.4, -16.5), T(8.4, -14.4), T(7.6, -9) }; t.Shape(q).Form(HaoriFar, 1, 1); t.Stroke(Gold.Dark, q[0], q[1], q[2], q[3]); });
        Bead(low, 1.7, Look.Master);
    }
    void NearLapel() => g.Add(Mat.Cloth, Haori.Line, t =>
    {
        double f = p.Drag * .12; var q = new[] { T(-.4, -20.6), T(-3.4, -20), T(-8.6 - f, -15.4), T(-4.8, -14.2), T(-3.6, -12), T(-1.4, -7.5) };
        t.Shape(q).Form(Haori, 2, 0, 1); t.Stroke(Gold.Mid, q[1], q[2], q[3], q[4], q[5]);
    });
    void Bead(Pt c, double r, Ramp k) => g.Add(Mat.Leather, k.Line, t => { t.Disc(c, r, r).Form(k, 0, 1); t.Dot(c + new Pt(-.8, -.8), k.Hi); });

    // Short flared sleeve to the elbow, then a long bare forearm with bracelets.
    void Arm(Pt s, Pt e, Pt h, bool far, bool fist)
    {
        Ramp r = far ? HaoriFar : Haori;
        if (Look.Riot) { RiotArm(s, e, h, far); if (fist) Fist(h, far); return; } if (Look.Night) { NightSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; } if (Look.Gala) { GalaSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; } if (Look.Hit) { HitSleeve(s, e, h, far); if (fist) Fist(h, far); return; }
        if (Look.Flannel) { RolledSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; }
        if (Look.Stage) { StageSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; } if (Look.Golden) { GoldenSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; }
        if (Look.Tour) { BareArm(s, e, h, far); if (fist) Fist(h, far); return; } if (Look.Neon) { RacingSleeve(s, e, h, far, r); if (fist) Fist(h, far); return; }
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2, 1.7).Form(Fur, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new Pt(-u.Y, u.X);
        g.Add(Mat.Gold, Rgba.Clear, t => { foreach (double k in new[] { 2.6, 4.8 }) { Pt q = h - u * k; t.Free(k > 3 ? (far ? Obi.Dark : Obi.Mid) : far ? Gold.Dark : Gold.Light, q - n * 1.9, q + n * 1.9); } });
        g.Add(Mat.Cloth, r.Line, t =>
        {
            Pt v = (e - s) * (1 / Math.Max(1, (e - s).Length)), m = new Pt(-v.Y, v.X); if (m.X > 0) m *= -1; // hem hangs on the back side
            Pt a = e + v * 1.5 - m * 2.6, b = e + v * 1.5 + m * 3.4 + new Pt(-p.Drag * .45, 3 - p.Lift * .45);
            t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.4, 3.1, 3).Shape(new[] { Mix(s, e, .3) + m * 2, Mix(s, e, .4) - m * 2.4, a, b }).Form(r, far ? 1 : 2, 1);
            t.Stroke(r.Dark, Mix(s, e, .4), Mix(e, b, .4)); t.Free(far ? Look.TrimFar : Look.Trim, a, b); if (!far) t.Free(Gold.Mid, a - v, b - v);
        });
        if (!far && Look.Disco && !p.Back)
        {
            NearLapel(); Pt v = h - e;
            if (h.X > s.X + 2) { g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e + v * .3, h }, 1.9, 1.7).Form(Fur, 1, 1)); g.Add(Mat.Gold, Rgba.Clear, t => { Pt q = h - u * 3; t.Free(Gold.Light, q - n * 1.9, q + n * 1.9); }); }
        }
        if (fist) Fist(h, far);
    }
    /// <summary>All fur from the shoulder down, with a wide studded cuff.</summary>
    void BareArm(Pt s, Pt e, Pt h, bool far)
    {
        Ramp f = far ? new Ramp(Fur.Line, Fur.Line, Fur.Dark, Fur.Mid, Fur.Light) : Fur;
        g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3, 2.7, 2.1).Form(f, 1, 1)); g.Add(Mat.Fur, Fur.Line, t => t.Ribbon(new[] { e, h }, 2.2, 1.7).Form(f, 1, 1));
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), a = h - u * 7.6, b = h - u * 2.8;
        g.Add(Mat.Metal, Ink, t => { t.Shape(new[] { a - n * 2.6, a + n * 2.6, b + n * 2.4, b - n * 2.4 }).Form(far ? HaoriFar : Haori, 1, 0); foreach (double k in new[] { .2, .8 }) foreach (int i in new[] { -1, 1 }) t.Dot(Mix(a, b, k) + n * (i * 1.3), far ? Stud.Mid : i < 0 ? Stud.Hi : Stud.Light); });
    }
    /// <summary>Slim sleeve to the wrist, a lit line down the outside, a lit cuff.</summary>
    void RacingSleeve(Pt s, Pt e, Pt h, bool far, Ramp r)
    {
        Pt u = (h - e) * (1 / Math.Max(1, (h - e).Length)), n = new(-u.Y, u.X), w = h - u * 3; Rgba glow = far ? Look.TrimFar : Look.Glow;
        g.Add(Mat.Cloth, r.Line, t => t.Ribbon(new[] { e, w }, 2.8, 2.5).Form(r, 1, 1));
        g.Add(Mat.Cloth, r.Line, t => { t.Ribbon(new[] { s, Mix(s, e, .5), e }, 3.6, 3.3, 2.9).Form(r, far ? 1 : 2, 1); t.Stroke(glow, s, e); });
        g.Add(Mat.Cloth, Rgba.Clear, t => { t.Free(glow, e, w); t.Free(far ? glow : Look.AccentHi, w - n * 2.4, w + n * 2.4); });
    }
    void Fist(Pt h, bool far)
    {
        if (far ? p.HornF : p.HornN) { g.Stamp(Look.Horns, h, p.Horned, Mat.Skin, Ink); return; }
        if (far ? p.PalmF : p.PalmN) { g.Stamp(Look.Palm, h, p.Palmed + p.Roll, Mat.Skin, Ink); return; }
        g.Add(Mat.Skin, Ink, t => { t.Disc(h, 2.5, 2.4).Form(far ? SkinFar : Skin, 1, 1); t.Dot(h + new Pt(0, 1), Skin.Dark); t.Dot(h + new Pt(1, 0), Skin.Dark); });
    }

    void Katana(Pt at, double a) => Katana(g, at, a, p.Blade);
    public void Katana(Fig g, Pt at, double a, double blade = 1)
    {
        if (g.Bare) return; Pt n = Dir(a - 90, 1), b0 = at + Dir(a, 3.5), b1 = at + Dir(a, BladeLength * blade), mid = Mix(b0, b1, .55) - n * 1.3, pommel = at - Dir(a, 7);
        g.Add(Mat.Metal, Ink, t =>
        {
            var c = new[] { b0, mid, b1 }; Pt dn = Dir(a); Pt side = Math.Abs(dn.X) >= Math.Abs(dn.Y) ? new Pt(0, Math.Sign(n.Y)) : new Pt(Math.Sign(n.X), 0); var c2 = c.Select(q => q - side).ToArray();
            t.Free(Rgba.Hex("8FA0AE"), c2[0], c2[1], Mix(c2[1], c2[2], .8)); t.Free(Rgba.Hex("FFF8E6"), c);
            t.Dash(Look.Accent, Ink, 2, at + Dir(a, 2), pommel); t.Dash(Look.Accent, Rgba.Hex("4A1420"), 2, at + Dir(a, 2) + n, pommel + n);
            Pt q0 = at + Dir(a, 3); t.Free(Gold.Mid, q0 - n * 2.4, q0 + n * 2.4);
        });
        g.Swords.Add(new(at, a, blade, false, g.Now) { Grown = p.Grown });
    }

    /// <summary>Small angles would only smear the hand-placed face, so they snap to upright.</summary>
    public double HeadTurn { get { double r = p.HeadRot + p.Lean * .25 + p.Roll; return Math.Abs(r) < 8 ? 0 : Math.Round(r / 5) * 5; } }
    public Pt HeadAt => Neck + new Pt(p.HeadX, p.HeadY + 2).Rotate(p.Roll);
    void Head()
    {
        var s = p.Back ? Look.HeadBack : p.Face switch { FunkyFace.Smirk => Look.Smirk, FunkyFace.Fierce => Look.Fierce, FunkyFace.Hurt => Look.Hurt, FunkyFace.Cackle => Look.Cackle, FunkyFace.Tongue => Look.Tongue, _ => Look.Sly };
        g.Stamp(s, HeadAt, HeadTurn, Mat.Fur, Ink, p.LookBack); if (Look.Night && !p.Back) Strand(); if (p.HatOff) return;
        // the hat rides the skull but turns by its own amount, so it can lag and flip up
        double r = p.HeadRot + p.Lean * .25 + p.Roll; Pt at = HeadAt + new Pt(p.Back ? 0 : .6, -16.5 - p.HatY).Rotate(HeadTurn); Look.Hat(g, at, r + (p.Back ? 0 : 5) + p.Hat - p.Drag * .6);
    }
}

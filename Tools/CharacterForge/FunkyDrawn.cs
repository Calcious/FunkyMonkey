using ForgeCore;
using static CharacterForge.Geo;
namespace CharacterForge;

/// <summary>
/// Funky with the sword out between his attacks: a twin of every ordinary clip, named after it with "_drawn", with the same number of pictures, speed and loop.
/// Everything is made from the poses the game has already; only the arms, the tail and the sword are placed anew, so the two can be swapped in the middle of a clip.
/// He carries the blade on his shoulder, as long as in a swing (63 px) and behind his hat. The table tells the game where it is.
/// </summary>
public static partial class FunkyClips
{
    public const string DrawnEnd = "_drawn";
    /// <summary>The new clips of 0.17, in the order of the list.</summary>
    public static bool IsDrawnClip(string name) => name.EndsWith(DrawnEnd) || name == "sheathe" || name.StartsWith("flourish_");

    static IEnumerable<Clip> Drawn(FunkyLook look)
    {
        foreach (var (name, fps, loop, poses) in DrawnPoses()) yield return Render(look, name, fps, loop, poses);
    }
    static IEnumerable<(string Name, int Fps, bool Loop, IEnumerable<FunkyPose> Poses)> DrawnPoses()
    {
        yield return ("idle_drawn", 10, true, Idle().Select((p, i) => Carry(p, "idle", i / 12.0))); yield return ("run_drawn", 16, true, Run().Select((p, i) => Carry(p, "run", i / 8.0)));
        yield return ("jump_drawn", 20, false, Jump().Select((p, i) => Twin(Carry(p, i == 0 ? "rise" : i == 6 ? "fall" : "spin"), q => { if (i == 2) q.Sword = 166 - q.Roll; }))); yield return ("fall_drawn", 12, true, Fall().Select((p, i) => Carry(p, "fall", i / 4.0)));
        yield return ("land_drawn", 16, false, Land().Select((p, i) => Carry(p, i == 3 ? "idle" : "land", i switch { 0 => 1.2, 1 => 0, _ => .4 })));
        yield return ("sheathe", 20, false, Sheathe()); yield return ("quick_draw_drawn", 28, false, QuickDrawOut()); yield return ("execution_drawn", 17, false, ExecutionOut());
        foreach (var f in Flourishes) yield return ("flourish_" + f.Key, f.Value.Fps, false, f.Value.Poses());
        yield return ("dodge_drawn", 20, false, Dodge().Select((p, i) => Carry(p, i is > 0 and < 6 ? "roll" : i == 8 ? "idle" : "land"))); yield return ("hurt_drawn", 12, false, HurtOut());
        yield return ("air_jump_drawn", 17, false, AirJump().Select((p, i) => Carry(p, i == 0 ? "rise" : i == 5 ? "fall" : "whip").With(q => { if (i == 3) q.Sword = 162 - q.Roll; })));
        yield return ("throw_drawn", 20, false, ThrowOut()); yield return ("throw_air_drawn", 20, false, ThrowAir().Select((p, i) => Carry(p, "fall", i / 4.0, true))); yield return ("heal_drawn", 12, false, HealOut());
        yield return ("phase_shift_drawn", 27, false, PhaseOut()); yield return ("shoulder_rush_drawn", 31, false, RushOut()); yield return ("bass_leap_drawn", 33, false, LeapOut());
        yield return ("scurry_drawn", 50, false, ScurryOut()); yield return ("shadow_glide_drawn", 40, false, GlideOut()); yield return ("spotlight_step_drawn", 40, false, LightOut());
        yield return ("death_drawn", 11, false, DeathOut()); yield return ("dizzy_drawn", 14, false, DizzyOut()); yield return ("victory_drawn", 11, false, VictoryOut());
    }

    /// <summary>The same pose with changes, and its effects kept.</summary>
    static FunkyPose Twin(FunkyPose a, Action<FunkyPose> f) { var q = a.With(f); q.After = a.After; q.Before = a.Before; return q; }
    /// <summary>The blade out in the near hand; angles and places are seen in the picture, however he is turned.</summary>
    static FunkyPose Held(FunkyPose a, double x, double y, double sword, Action<FunkyPose> more = null) => Twin(a, p => { p.Drawn = true; p.Held = Grip.Hand; p.SwordFront = true; p.HideHilt = false; p.FarHandOnHilt = false; p.PalmN = false; p.EN = 1; p.Grown = Carried; Reach(p, x, y, sword); more?.Invoke(p); });
    /// <summary>The blade between his teeth, for when he needs both hands.</summary>
    static FunkyPose Bite(FunkyPose a, double sword) => Twin(a, p => { p.Drawn = true; p.Held = Grip.Teeth; p.HideHilt = false; p.FarHandOnHilt = false; p.Grown = Carried; p.Sword = sword - p.Roll; });

    /// <summary>The length in the carry: as in a swing, so that nothing jumps when one starts.</summary>
    const double Carried = FunkyKatanas.Keeps + 1;
    /// <summary>In spins and rolls about 52 px, so that the wheel does not look like an attack.</summary>
    const double Wheel = FunkyKatanas.Keeps + .48;
    /// <summary>The blade on his shoulder. Place of the hand from the shoulder and direction of the blade as seen in the picture.</summary>
    static FunkyPose Rest(FunkyPose a, double x, double y, double sword, Action<FunkyPose> more = null) => Held(a, x, y, sword, p => { p.Held = Grip.Shoulder; more?.Invoke(p); });
    /// <summary>The free hand on the hip, elbow out.</summary>
    static void Akimbo(FunkyPose p) { p.FPlant = false; p.HFX = 3; p.HFY = 14; p.EF = -1; }

    /// <summary>On the shoulder in any pose. The part says which moment it is.</summary>
    /// <param name="t">Where in the loop he is, 0 to 1.</param><param name="far">The other hand is busy and stays where it is.</param>
    static FunkyPose Carry(FunkyPose a, string part, double t = 0, bool far = false)
    {
        var q = Twin(a, p => { p.FarHandOnHilt = false; if (p.NPlant) { p.NPlant = false; if (!far) { p.FPlant = true; p.HFX = p.HNX + 2; p.HFY = p.HNY; p.EF = 1; } } });   // the other hand takes the ground
        switch (part)
        {
            // weight on the back leg, chest out, chin up; once a round the blade taps the shoulder
            case "idle":
                int k = (int)Math.Round(t * 12) % 12; double tap = k switch { 4 => 2.5, 5 => 6, 6 => 7, 7 => -1, 8 => .5, _ => 0 };
                return Rest(q, 12, 11 - Math.Max(0, tap) * .12, 232 + tap + Sin(t - .1), p => { p.HipX -= 4; p.Lean = -6 + (p.Lean - 9) * .6; p.HeadRot = -9 + p.HeadRot * .5; p.NX -= 1; p.FX += 4; p.Face = FunkyFace.Smirk; if (k == 7) { p.HipY += 1; p.HatY += 1.5; } p.Tail += 5 + Sin(t) * 6; p.Bend += Sin(t - .15) * 14; if (!far) Akimbo(p); });
            case "run": return Rest(q, 12, 9 + Sin(t * 2) * 1.2, 220 + Cos(t * 2) * 4, p => { p.Lean = 26 + (p.Lean - 57) * .5; p.HeadRot = -14; p.FPlant = false; p.HFX = 6 + Cos(t) * 13; p.HFY = 12 - Math.Abs(Cos(t)) * 4; p.EF = 1; p.Face = FunkyFace.Smirk; p.Tail = 200 - Sin(t) * 14; });
            case "spin": case "whip": return Held(q, 17, 2, -24, p => { p.HNX = 17; p.HNY = 2; p.Sword = -24; p.Grown = Wheel; });
            case "roll": return Held(q, 17, 2, 196, p => { p.HNX = 17; p.HNY = 2; p.Grown = Wheel; });
            case "rise": return Rest(q, 13, 8, 236);
            case "fall": return Rest(q, 13, 7 + Sin(t) * 1.5, 234 + Sin(t) * 5);
            case "land": return Rest(q, 13, 9, 222 + t * 12);
        }
        return q;
    }
    /// <summary>The first picture of idle_drawn. Whatever draws the sword ends in it.</summary>
    static FunkyPose Guard => Carry(Idle().First(), "idle");
    static FunkyPose GuardSmirk => Guard.With(p => p.Face = FunkyFace.Smirk);

    /// <summary>The blade partly in the sheath. The sword hand is where the hilt has to be then.</summary>
    /// <param name="left">Share of the blade that still shows.</param>
    static FunkyPose InSheath(FunkyPose a, double left) => a.With(p => { p.Drawn = true; p.FarHandOnHilt = true; p.HideHilt = false; double ang = 180 - p.Saya + p.Lean * .5; Pt mouth = new Pt(5, -3).Rotate(p.Lean), sh = new Pt(-2.5, -15).Rotate(p.Lean), h = mouth - Dir(ang, 33 * left) - sh; p.HNX = h.X; p.HNY = h.Y; p.EN = 1; p.Sword = ang; p.Blade = left; });
    static FunkyPose Out(Action<FunkyPose> f) => Stand.With(p => { p.Drawn = true; p.FarHandOnHilt = false; p.EN = 1; f(p); });

    /// <summary>The blade is about to fall on the shoulder, and there it lies: he sinks a little and the hat hops. The end of every flourish.</summary>
    static FunkyPose Hoist(double x, double y, double sword, Action<FunkyPose> more = null) => Rest(Guard, x, y, sword, p => { p.HipY -= 1.5; p.Lean += 3; more?.Invoke(p); });
    static FunkyPose Landed => Rest(Guard, 12, 12, 227, p => { p.HipY += 2.5; p.Lean -= 2; p.HatY = 3; p.Hat = -4; p.Lift = 3; });

    // 8 frames, 0.4 s: off the shoulder, past the ear, in, and a click.
    static IEnumerable<FunkyPose> Sheathe()
    {
        var near = Out(p => { p.HipX = -4; p.HipY = -28; p.Lean = 8; p.HeadRot = 8; });
        yield return Rest(FunkyPose.Mix(Guard, near, .3), 16, 4, 240); yield return Rest(FunkyPose.Mix(Guard, near, .7), 20, 1, 212, p => { p.Grown = FunkyKatanas.Keeps + .7; p.HFX = 5; p.HFY = 14; }); yield return near.With(p => { p.HNX = 19; p.HNY = 5; p.Sword = 188; p.Grown = FunkyKatanas.Keeps + .3; p.HFX = 7; p.HFY = 14; });
        yield return InSheath(near, .72); yield return InSheath(near.With(p => p.HeadRot = 12), .34);
        yield return Stand.With(p => { p.Pull = 13; p.HeadRot = 14; p.HipY = -28; p.Face = FunkyFace.Sly; });
        yield return Fx(Stand.With(p => { p.Pull = 8; p.HeadRot = 18; p.HipY = -26; p.Hat = 5; p.HatY = -1; p.Lift = 3; p.Face = FunkyFace.Smirk; }), (g, r) => g.Glint(r.Hip + new Pt(8, -5), 5, White, Gold)); yield return Stand.With(p => p.Face = FunkyFace.Smirk);
    }

    // In the first two pictures the blade falls from the shoulder behind him. From the cut on nothing changes.
    static IEnumerable<FunkyPose> QuickDrawOut() => QuickDraw().Select((p, i) => i > 1 ? p : p.With(q => { q.Drawn = true; q.FarHandOnHilt = false; q.HNX = i == 0 ? -10 : -9; q.HNY = i == 0 ? 3 : 13; q.EN = 1; q.Sword = i == 0 ? 206 : 179; q.Grown = Carried; q.HFX = 14; q.HFY = 8; }));

    // In the wind-up before the cut he puts the sword away with a click. From the fifth picture on nothing changes, so it ends in the sheath as well.
    static IEnumerable<FunkyPose> ExecutionOut() => Execution().Select((p, i) => i switch
    {
        0 => p.With(q => { q.Drawn = true; q.FarHandOnHilt = false; q.HNX = 19; q.HNY = 7; q.Sword = 197; q.Grown = Carried; }),
        1 => InSheath(p, .75), 2 => InSheath(p, .35), 3 => Fx(p.With(q => q.Pull = 9), (g, r) => g.Glint(r.Hip + new Pt(12, 0), 5, White, Gold)), _ => p
    });

    static IEnumerable<FunkyPose> HurtOut()
    {
        var a = Hurt().ToArray(); yield return Held(a[0], 19, 0, -32); yield return Held(a[1], 20, -3, -46);
        yield return Rest(a[2], 16, 5, 252); yield return Carry(a[3], "idle");
    }
    static IEnumerable<FunkyPose> ThrowOut()
    {
        int i = 0; foreach (var p in Throw()) { int k = i++; yield return Rest(p, 12, k == 0 ? 11 : 9, k switch { 0 => 230, 1 => 238, 2 => 224, _ => 230 }); }
    }
    static IEnumerable<FunkyPose> HealOut()
    {
        int i = 0; foreach (var p in Heal()) { int k = i++; yield return k >= 7 ? Carry(p, "idle") : k == 6 ? Rest(p, 15, 4, 246) : Held(p, k is > 1 and < 6 ? -20 : -18, k is > 1 and < 6 ? 5 + k % 2 * 3 : 8, 206); }
    }
    static IEnumerable<FunkyPose> PhaseOut()
    {
        var a = PhaseShift().ToArray(); yield return Held(a[0], 13, -2, -86);
        // folded to a beam and back: the sword is bent with him, so the plain one of the picture stays and the game draws none
        FunkyPose Light(int i, FunkyPose p) => Fx(p, (g, r) => { a[i].After(g, r); g.Swords.Clear(); });
        for (int i = 1; i < 4; i++) yield return Light(i, Held(a[i], 13, -2, -86));
        yield return Light(4, Rest(a[4], 13, 6, 240)); yield return Rest(a[5], 12, 9, 228);
    }
    static IEnumerable<FunkyPose> RushOut()
    {
        int i = 0; foreach (var p in ShoulderRush()) { int k = i++; yield return k < 7 ? Held(p, -18, 6, 186 + k % 2 * 3) : k == 7 ? Rest(p, 13, 5, 214, q => { q.HFX = 14; q.HFY = 12; }) : Carry(p, "idle"); }
    }
    static IEnumerable<FunkyPose> LeapOut()
    {
        int i = 0; foreach (var p in BassLeap()) { int k = i++; yield return k == 0 ? Bite(p, 8) : k < 10 ? Bite(p, -6) : k < 14 ? Bite(p, 186) : k == 14 ? Bite(p, 194) : k == 15 ? Held(p, -20, -10, -112) : Held(p, -21, -12, -106 + k % 2 * 4, q => q.EN = 1); }
    }
    static IEnumerable<FunkyPose> ScurryOut()
    {
        int i = 0; foreach (var p in Scurry()) { int k = i++; yield return k < 6 ? Bite(p, k is 0 or 5 ? 4 : 0) : Rest(p, 12, 9, 228); }
    }
    static IEnumerable<FunkyPose> GlideOut()
    {
        var a = ShadowGlide(); for (int i = 0; i < a.Length; i++) yield return i < 19 ? Held(a[i], i < 2 ? -17 : -20, i < 2 ? 6 : i < 16 ? -4 : 6, i < 2 ? 190 : 186 + Sin(i / 6.0) * 3) : i == 19 ? Rest(a[i], 13, 4, 212) : i == 20 ? Rest(a[i], 13, 8, 224) : Carry(a[i], "idle");
    }
    static IEnumerable<FunkyPose> LightOut()
    {
        var a = IntoTheLight(); for (int i = 0; i < a.Length; i++) yield return i < 12 ? Held(a[i], -17, 9, 194) : i < 16 ? Rest(a[i], 12, 10, 230) : Carry(a[i], "idle");
    }
    // It stays in his hand to the end.
    static IEnumerable<FunkyPose> DeathOut()
    {
        int i = 0; foreach (var p in Death()) { int k = i++; yield return k < 2 ? Held(p, 19, -4, -26 - k * 8) : k == 2 ? Held(p, 19, 3, -14) : k < 6 ? Held(p, 14, 18, 14) : k == 6 ? Held(p, 20, 10, 12) : Held(p, 23, 5, 3); }
    }
    /// <summary>From the guard into the headstand: the other hand takes the ground and he holds the hilt up to his tail, which has it in the next picture.</summary>
    static IEnumerable<FunkyPose> VictoryOut() => Victory().Select((p, i) => i switch
    {
        0 => Rest(p, 15, 5, 222),
        1 => Held(p, -17, -17, 122, q => { q.NPlant = false; q.FPlant = true; q.HFX = p.HNX; q.HFY = p.HNY; q.EF = 1; q.EN = -1; q.Tail = 246; q.Grown = FunkyKatanas.Keeps + .6; }),
        _ => p
    });
    static IEnumerable<FunkyPose> DizzyOut()
    {
        int i = 0; foreach (var p in Dizzy()) { int k = i++; yield return k < 17 ? p : k == 17 ? Rest(p, 15, 4, 246, q => q.Blade = 1) : Carry(p, "idle", 0, k == 18); }
    }
}

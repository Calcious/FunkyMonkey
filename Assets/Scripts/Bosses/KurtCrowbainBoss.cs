using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Kurt Crowbain, in five acts. "We're all just echoes": his strikes leave a grey echo that repeats them on the same
    /// spot. 1: duel in a warehouse. 2: Bleeding Chorus, a world without color where Funky runs slower. 3: the flooded hall
    /// below, with surges and breaking beams. 4: a stage at the docks. 5: the same stage alone, with everything so far.
    /// See Docs/Production/09-kurt-crowbain.md.
    /// </summary>
    public class KurtCrowbainBoss : StagedBoss
    {
        public const string RustCut = "rust_cut", Feedback = "feedback", BrokenChord = "broken_chord", CarrionDrop = "carrion_drop",
            BleedingChorus = "bleeding_chorus", Undertow = "undertow", FallingBeam = "falling_beam", Murder = "murder", Meltdown = "meltdown", LastEncore = "last_encore", Static = "static";
        /// <summary>Warning ids for the spots where he will come down.</summary>
        public const string DropLanding = "carrion_drop_land", EncoreLanding = "last_encore_land";
        public const int DuelAct = 1, ChorusAct = 2, UndertowAct = 3, DockAct = 4, EncoreAct = 5;
        [Header("Echo")]
        [Tooltip("Seconds between a strike and its echo.")] public float echoDelay = 0.9f;
        public float echoStrike = 0.16f, echoDamage = 10f;
        [Tooltip("Seconds its picture plays from the first swing frame to nothing, and how far in the blow lands.")] public float echoPicture = 0.6f, echoCutLead = 0.12f, echoSlamLead = 0.22f;
        public Vector2 echoCutSize = new Vector2(3.4f, 2f), echoCutOffset = new Vector2(1.4f, -0.95f);
        public Vector2 echoSlamSize = new Vector2(3f, 1.5f), echoSlamOffset = new Vector2(0f, -1.75f);
        [Tooltip("Height of the middle of the echo's picture above its feet.")] public float echoCutCenter = 2f, echoSlamCenter = 2.5f;

        [Tooltip("From the dock on every echo has an echo of its own, this much later, where Funky is now.")] public float distortionDelay = 0.65f;

        [Header("Feedback")]
        [Range(0f, 1f), Tooltip("Share of a blow that still hurts him while he takes it.")] public float absorbShare = 0.3f;
        public float ringRadius = 1.7f, ringRadiusPerDamage = 0.035f, ringRadiusMax = 4.4f;
        public float ringDamage = 9f, ringDamagePerDamage = 0.18f, ringDamageMax = 26f, ringLife = 0.18f;
        [Tooltip("Extra opening when nobody fed him.")] public float unfedRecovery = 0.7f;

        [Header("Broken Chord")]
        public float[] strums = { 0.09f, 0.75f, 1.31f };
        public float waveSpeed = 9f, waveDamage = 9f, waveLow = 0.5f, waveHigh = 2.6f;
        public Vector2 waveSize = new Vector2(1.1f, 0.9f);

        [Header("Bleeding Chorus")]
        [Range(0f, 1f)] public float slowTo = 0.7f;
        public float patternInterval = 2.9f, patternTail = 2.6f, rippleWarning = 0.8f, rippleSpeed = 7f, rippleDamage = 8f;

        [Header("Undertow")]
        public float surgeSpeed = 11f, surgeDamage = 14f;
        public Vector2 surgeSize = new Vector2(4f, 2.2f);

        [Header("Falling Beam")]
        public float girderWarning = 0.85f, girderSpeed = 15f, girderDamage = 12f, girderHeight = 9.5f, girderInterval = 0.5f;
        public Vector2 girderSize = new Vector2(3.6f, 0.6f);

        [Header("Murder")]
        public int birds = 7;
        public float birdInterval = 0.24f, birdWarning = 0.85f, birdSpeed = 10.5f, birdDamage = 7f, birdHeight = 6f;

        [Header("Meltdown")]
        public float meltdownSpeed = 2.6f, meltdownRest = 1.2f;

        [Header("Last Encore")]
        public float encoreFirst = 0.85f, encoreInterval = 0.45f, encoreRest = 0.6f;

        [Header("Growth")]
        [Tooltip("Broken Chord: when the fourth, high wave leaves, and how long it hangs in the air before that.")] public float lastStrum = 2.2f;
        public float lastStrumWarning = 0.3f;
        [Tooltip("Seconds the picture of the usual three strums takes.")] public float chordClip = 1.5f;
        [Tooltip("Static: the low wall is faster and leaves first, so it is always the first to reach Funky where he stands.")] public float staticLowSpeed = 10f;
        public float staticHighSpeed = 8f, staticWarning = 0.6f, staticHighLater = 0.4f;
        [Range(0f, 1f), Tooltip("Share of his attacks that he does again at once.")] public float repeatChance = 0.2f;
        public float repeatWarning = 0.55f;

        public int PatternsFired { get; private set; }
        /// <summary>Damage he has swallowed in the stance he is in.</summary>
        public float Swallowed { get; private set; }

        protected override int ShowAct => ChorusAct;
        protected override string ShowAttack => BleedingChorus;

        private int fired;
        private float nextPatternAt;
        private bool echoed;
        private BossHazard ring;
        private CollapsingPlatform doomed;

        // ---------------------------------------------------------------- taking blows

        protected override float DamageShare(in DamageInfo hit) => State == BossState.Telegraph && CurrentAttackId == Feedback ? absorbShare : 1f;

        protected override void OnAbsorbed(in DamageInfo hit)
        {
            Swallowed += hit.Amount;
            if (ring != null && ring.InUse) ring.Resize(Vector2.one * RingRadius * 2f, RingDamage);
            GameEvents.BossAbsorbed?.Invoke(gameObject, hit.Point);
        }

        private float RingRadius => Mathf.Min(ringRadiusMax, ringRadius + Swallowed * ringRadiusPerDamage);
        private float RingDamage => Mathf.Min(ringDamageMax, ringDamage + Swallowed * ringDamagePerDamage);

        // ---------------------------------------------------------------- growth

        private bool willRepeat, chordAgain;
        /// <summary>True while he does an attack a second time.</summary>
        public bool IsRepeating { get; private set; }

        protected override void OnGrown(int level) => KurtCrowbainContent.Grow(definition, level);

        protected override void OnTick(float dt)
        {
            if (GrowthLevel < BossGrowth.Ability || !IsStaggered) return;
            IsRepeating = false;
            GrownAttacks.Drop(hazards, Static + "_");
        }

        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) =>
            willRepeat ? Mathf.Max(definition.minTelegraphSeconds, repeatWarning) : usual;

        /// <summary>The stance needs its time, and two shows or four walls at once would leave no way out.</summary>
        private static bool CanRepeat(string attackId) => attackId != Feedback && attackId != BleedingChorus && attackId != Static;

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (base.OnAttackEnded(attack)) return true;
            bool again = IsRepeating;
            IsRepeating = false;
            // A full stagger bar goes first.
            if (GrowthLevel < BossGrowth.Passive || again || !CanRepeat(attack.id) || !CanAct || StaggerShare >= 1f || Rng.NextDouble() >= repeatChance) return false;
            GameEvents.BossEchoed?.Invoke(gameObject, attack.id);
            willRepeat = true;
            BeginTelegraph(attack);
            return true;
        }

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            IsRepeating = false;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => base.LoopsWhileActive(attack) || attack.id == Static;

        protected override void Play(string clip, float duration = 0f) => base.Play(GrownAttacks.Clip(animator, clip, Static, BleedingChorus), duration);

        /// <summary>After the third strum the picture runs once more: its high strum is the fourth wave.</summary>
        private void LastStrum(BossAttackDefinition attack, float time)
        {
            if (!chordAgain && time >= chordClip)
            {
                chordAgain = true;
                Play(AttackClip(attack), chordClip);
            }
            if (fired != strums.Length || time < lastStrum - lastStrumWarning) return;
            fired++;
            Wave(attack, true, Position.x + Facing * 1.4f, Facing, waveSpeed, waveDamage, lastStrumWarning);
            if (Act >= DockAct) Wave(attack, true, Position.x - Facing * 1.4f, -Facing, waveSpeed, waveDamage, lastStrumWarning);
        }

        /// <summary>From both ends at once. The low one starts at the end that is nearer to Funky.</summary>
        private void Walls(BossAttackDefinition attack)
        {
            int side = TargetPosition.x <= (MinX + MaxX) * 0.5f ? 1 : -1;
            float near = side > 0 ? MinX - EdgeReach : MaxX + EdgeReach, far = side > 0 ? MaxX + EdgeReach : MinX - EdgeReach;
            Wave(attack, false, near, side, staticLowSpeed, attack.damage, staticWarning);
            Wave(attack, true, far, -side, staticHighSpeed, attack.damage, staticWarning + staticHighLater);
        }

        // ---------------------------------------------------------------- telegraphs


        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            IsRepeating = willRepeat;
            willRepeat = false;
            switch (attack.id)
            {
                case Feedback:
                    Swallowed = 0f;
                    ring = Hazard(BossHazardKind.Ring, attack, RingDamage, Position + new Vector2(0f, 1.3f), Vector2.zero, Vector2.one * RingRadius * 2f, seconds, ringLife);
                    break;
                case Undertow:
                    // From the side Funky is farther from, so he always has time to climb.
                    float side = CommittedTarget.x > (MinX + MaxX) * 0.5f ? 1f : -1f;
                    Hazard(BossHazardKind.Surge, attack, surgeDamage, new Vector2(side > 0f ? MinX - EdgeReach : MaxX + EdgeReach, FloorY + surgeSize.y * 0.5f),
                        new Vector2(side * surgeSpeed, 0f), surgeSize, seconds, 4f);
                    break;
                case FallingBeam:
                    doomed = Act == UndertowAct ? PlatformNear(CommittedTarget) : null;
                    if (doomed == null) break;
                    doomed.Break(seconds);
                    // The steel comes down with it, on whoever waits below.
                    Hazard(BossHazardKind.Girder, attack, girderDamage, doomed.Top - new Vector2(0f, 0.5f), Vector2.down * girderSpeed, girderSize, seconds, 2f);
                    break;
            }
        }

        private static CollapsingPlatform PlatformNear(Vector2 at)
        {
            CollapsingPlatform best = null;
            foreach (CollapsingPlatform p in FindObjectsByType<CollapsingPlatform>(FindObjectsSortMode.None))
                if (p.Standing && (best == null || Mathf.Abs(p.Top.x - at.x) < Mathf.Abs(best.Top.x - at.x))) best = p;
            return best;
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            nextPatternAt = 0f;
            fired = 0;
            echoed = false;
            PatternsFired = 0;
            chordAgain = false;
            base.OnAttackStarted(attack);
            if (attack.id == Static) Walls(attack);
            else if (attack.id == BrokenChord && GrowthLevel >= BossGrowth.Twist) Play(AttackClip(attack), chordClip);   // not stretched over the fourth
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case RustCut:
                    if (time <= attack.windows[0].end) Advance(attack.moveSpeed * dt);
                    else if (!echoed)
                    {
                        echoed = true;
                        Echo(BossHazardKind.EchoCut, attack, Position.x, Facing, echoDelay);
                        Distort(attack);
                    }
                    return false;
                case BrokenChord:
                    if (fired >= strums.Length && GrowthLevel >= BossGrowth.Twist) LastStrum(attack, time);
                    if (fired >= strums.Length || time < strums[fired]) return false;
                    Wave(attack, fired == 1, Position.x + Facing * 1.4f, Facing, waveSpeed, waveDamage, 0f);
                    // On the big stage the other side of the hall rings along.
                    if (Act >= DockAct) Wave(attack, fired == 1, Position.x - Facing * 1.4f, -Facing, waveSpeed, waveDamage, 0f);
                    fired++;
                    return false;
                case CarrionDrop:
                    Drop(attack, time, DropLanding);
                    return false;
                case LastEncore:
                    Drop(attack, time, EncoreLanding);
                    if (fired < 3 && time >= encoreFirst + fired * encoreInterval)
                    {
                        fired++;
                        Echo(BossHazardKind.EchoSlam, attack, TargetPosition.x, Facing, echoDelay);
                    }
                    return false;
                case BleedingChorus:
                    if (Act == ChorusAct) Position = RaisedStage;
                    Slow();
                    if (time < nextPatternAt || time > attack.active - patternTail * (Act == ChorusAct ? 1f : 0.5f)) return false;
                    nextPatternAt += patternInterval;
                    FirePattern(attack);
                    return Act != ChorusAct && PatternsFired >= 2;
                case FallingBeam:
                    if (doomed != null || fired >= 3 || time < fired * girderInterval) return false;
                    fired++;
                    Hazard(BossHazardKind.Girder, attack, girderDamage, new Vector2(TargetPosition.x, FloorY + girderHeight), Vector2.down * girderSpeed, girderSize, girderWarning, 3f);
                    return false;
                case Murder:
                    if (fired >= birds || time < fired * birdInterval) return false;
                    Bird(attack, fired++, birds, birdWarning);
                    return false;
                case Meltdown:
                    Advance(attack.moveSpeed * dt);
                    return false;
                default: return false;
            }
        }

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id != CarrionDrop) return;
            Echo(BossHazardKind.EchoSlam, attack, Position.x, Facing, echoDelay);
            Distort(attack);
        }

        protected override float ExtraRecovery(BossAttackDefinition attack) =>
            attack.id == Meltdown ? meltdownRest : attack.id == LastEncore ? encoreRest : attack.id == Feedback && Swallowed <= 0f ? unfedRecovery : 0f;

        // ---------------------------------------------------------------- what he throws

        private void Echo(BossHazardKind kind, BossAttackDefinition attack, float x, int facing, float delay)
        {
            bool cut = kind == BossHazardKind.EchoCut;
            Hazard(kind, attack, echoDamage, Clamped(x, FloorY + (cut ? echoCutCenter : echoSlamCenter)), Vector2.zero, cut ? echoCutSize : echoSlamSize, delay, echoStrike,
                echoPicture - echoStrike - (cut ? echoCutLead : echoSlamLead), cut ? new Vector2(echoCutOffset.x * facing, echoCutOffset.y) : echoSlamOffset, facing < 0, cut ? echoCutLead : echoSlamLead);
        }

        private void Distort(BossAttackDefinition attack)
        {
            if (Act >= DockAct) Echo(BossHazardKind.EchoSlam, attack, TargetPosition.x, -Facing, echoDelay + distortionDelay);
        }

        private void Wave(BossAttackDefinition attack, bool high, float x, int side, float speed, float damage, float warning) =>
            Hazard(high ? BossHazardKind.WaveHigh : BossHazardKind.WaveLow, attack, damage, new Vector2(Mathf.Clamp(x, MinX - EdgeReach, MaxX + EdgeReach), FloorY + (high ? waveHigh : waveLow)),
                new Vector2(side * speed, 0f), waveSize, warning, 5f);

        /// <summary>They gather in an arc over the stage; each one goes for the place where Funky is when it leaves.</summary>
        private void Bird(BossAttackDefinition attack, int index, int count, float warning)
        {
            float share = count < 2 ? 0.5f : (index * 3 % count) / (count - 1f);
            float x = Mathf.Lerp(Mathf.Max(MinX, TargetPosition.x - 7f), Mathf.Min(MaxX, TargetPosition.x + 7f), share);
            BossHazard bird = Hazard(BossHazardKind.Bird, attack, birdDamage, new Vector2(x, FloorY + birdHeight + Mathf.Sin(share * Mathf.PI)), Vector2.down * 0.01f, new Vector2(0.7f, 0.5f), warning, 3f);
            if (bird != null) bird.AimAt(target, new Vector2(0f, 0.8f), birdSpeed);
        }

        // ---------------------------------------------------------------- Bleeding Chorus

        private void Slow() { if (Prey != null) Prey.Slow(slowTo, 0.15f); }

        private ISlowable prey;
        private ISlowable Prey => prey ?? (prey = target != null ? target.GetComponent<ISlowable>() : null);

        private void FirePattern(BossAttackDefinition attack)
        {
            int pattern = PatternsFired++ % 4;
            GameEvents.BossTelegraph?.Invoke(gameObject, attack.id, rippleWarning);
            GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 1.2f), Facing);
            switch (pattern)
            {
                case 0:   // over the first, stay down for the second
                    Ripple(attack, false, 1, rippleWarning);
                    Ripple(attack, true, -1, rippleWarning + 1.1f);
                    break;
                case 1:   // three echoes, one after another, where Funky is and beside him
                    for (int i = 0; i < 3; i++) Echo(BossHazardKind.EchoSlam, attack, TargetPosition.x + (i == 0 ? 0f : i == 1 ? 3.4f : -3.4f), i == 1 ? -1 : 1, rippleWarning + i * 0.5f);
                    break;
                case 2:
                    for (int i = 0; i < 5; i++) Bird(attack, i, 5, rippleWarning + i * 0.25f);
                    break;
                default:  // from both sides at once
                    Ripple(attack, false, 1, rippleWarning);
                    Ripple(attack, false, -1, rippleWarning);
                    Echo(BossHazardKind.EchoSlam, attack, TargetPosition.x, 1, rippleWarning + 0.9f);
                    break;
            }
        }

        private void Ripple(BossAttackDefinition attack, bool high, int side, float warning) =>
            Wave(attack, high, side > 0 ? MinX - EdgeReach : MaxX + EdgeReach, side, rippleSpeed, rippleDamage, warning);

    }
}

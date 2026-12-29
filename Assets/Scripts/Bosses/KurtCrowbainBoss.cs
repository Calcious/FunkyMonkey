using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Kurt Crowbain, in five acts. "We're all just echoes": his strikes leave a grey echo that repeats them on the same
    /// spot. 1: duel in a warehouse. 2: Bleeding Chorus, a world without color where Funky runs slower. 3: the flooded hall
    /// below, with surges and breaking beams. 4: a stage at the docks. 5: the same stage alone, with everything so far.
    /// See Docs/Production/09-kurt-crowbain.md.
    /// </summary>
    public class KurtCrowbainBoss : BossController
    {
        public const string RustCut = "rust_cut", Feedback = "feedback", BrokenChord = "broken_chord", CarrionDrop = "carrion_drop",
            BleedingChorus = "bleeding_chorus", Undertow = "undertow", FallingBeam = "falling_beam", Murder = "murder", Meltdown = "meltdown", LastEncore = "last_encore";
        /// <summary>Warning ids for the spots where he will come down.</summary>
        public const string DropLanding = "carrion_drop_land", EncoreLanding = "last_encore_land";
        public const int DuelAct = 1, ChorusAct = 2, UndertowAct = 3, DockAct = 4, EncoreAct = 5;
        private const float EdgeReach = 1f;

        [Header("Echo")]
        [Tooltip("Seconds between a strike and its echo.")] public float echoDelay = 0.9f;
        public float echoStrike = 0.16f, echoDamage = 10f;
        [Tooltip("Seconds its picture plays from the first swing frame to nothing, and how far in the blow lands.")] public float echoPicture = 0.6f, echoCutLead = 0.12f, echoSlamLead = 0.22f;
        public Vector2 echoCutSize = new Vector2(3.4f, 2f), echoCutOffset = new Vector2(1.4f, -0.95f);
        public Vector2 echoSlamSize = new Vector2(3f, 1.5f), echoSlamOffset = new Vector2(0f, -1.75f);
        [Tooltip("Height of the middle of the echo's picture above its feet.")] public float echoCutCenter = 2f, echoSlamCenter = 2.5f;

        [Header("Feedback")]
        [Range(0f, 1f), Tooltip("Share of a blow that still hurts him while he takes it.")] public float absorbShare = 0.3f;
        public float ringRadius = 1.7f, ringRadiusPerDamage = 0.035f, ringRadiusMax = 4.4f;
        public float ringDamage = 9f, ringDamagePerDamage = 0.18f, ringDamageMax = 26f, ringLife = 0.18f;
        [Tooltip("Extra opening when nobody fed him.")] public float unfedRecovery = 0.7f;

        [Header("Broken Chord")]
        public float[] strums = { 0.09f, 0.75f, 1.31f };
        public float waveSpeed = 9f, waveDamage = 9f, waveLow = 0.5f, waveHigh = 2.6f;
        public Vector2 waveSize = new Vector2(1.1f, 0.9f);

        [Header("Carrion Drop")]
        public float riseSeconds = 0.35f, hangHeight = 4.4f, aimAt = 0.42f, fallSeconds = 0.15f;

        [Header("Bleeding Chorus")]
        public float climbSeconds = 0.9f;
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

        public int PatternsFired { get; private set; }
        /// <summary>Damage he has swallowed in the stance he is in.</summary>
        public float Swallowed { get; private set; }

        public override bool IsInvulnerable => base.IsInvulnerable || Act == ChorusAct;

        private Vector2 moveFrom, landing;
        private int fired;
        private float nextPatternAt;
        private bool aimed, stageAsked, echoed;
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

        // ---------------------------------------------------------------- telegraphs

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            moveFrom = Position;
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

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            if (Act != ChorusAct) FallToFloor(dt);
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
            moveFrom = Position;
            landing = Position;
            nextPatternAt = 0f;
            fired = 0;
            aimed = echoed = false;
            PatternsFired = 0;
            // Attacks without a swing of their own still have to announce themselves.
            if (attack.windows.Count == 0 && attack.id != BleedingChorus)
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(Facing * 0.8f, 1.2f), Facing);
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
                    }
                    return false;
                case BrokenChord:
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

        private void Advance(float distance) => Position = new Vector2(Mathf.Clamp(Position.x + Facing * distance, MinX, MaxX), Position.y);

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == CarrionDrop) Echo(BossHazardKind.EchoSlam, attack, Position.x, Facing, echoDelay);
        }

        protected override float ExtraRecovery(BossAttackDefinition attack) =>
            attack.id == Meltdown ? meltdownRest : attack.id == LastEncore ? encoreRest : attack.id == Feedback && Swallowed <= 0f ? unfedRecovery : 0f;

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (Act != ChorusAct || attack.id != BleedingChorus) return false;
            BeginNextAct();
            return true;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == BleedingChorus;

        /// <summary>One lazy flap, a pause in the air over Funky, and down.</summary>
        private void Drop(BossAttackDefinition attack, float time, string warning)
        {
            float slam = attack.windows[0].start;
            if (time > slam) { Position = landing; return; }
            float top = FloorY + hangHeight;
            if (!aimed)
            {
                float t = Mathf.Clamp01(time / riseSeconds);
                Position = Vector2.Lerp(moveFrom, Clamped(TargetPosition.x, top), Mathf.SmoothStep(0f, 1f, t));
                if (time < aimAt) return;
                aimed = true;
                landing = Clamped(TargetPosition.x, FloorY);
                GameEvents.BossTelegraph?.Invoke(gameObject, warning, slam - time);
                return;
            }
            float fall = (time - (slam - fallSeconds)) / Mathf.Max(0.01f, fallSeconds);
            Position = Vector2.Lerp(new Vector2(landing.x, top), landing, fall * fall * Mathf.Sign(fall));
        }

        private Vector2 Clamped(float x, float y) => new Vector2(Mathf.Clamp(x, MinX, MaxX), y);

        // ---------------------------------------------------------------- what he throws

        private void Echo(BossHazardKind kind, BossAttackDefinition attack, float x, int facing, float delay)
        {
            bool cut = kind == BossHazardKind.EchoCut;
            Hazard(kind, attack, echoDamage, Clamped(x, FloorY + (cut ? echoCutCenter : echoSlamCenter)), Vector2.zero, cut ? echoCutSize : echoSlamSize, delay, echoStrike,
                echoPicture - echoStrike - (cut ? echoCutLead : echoSlamLead), cut ? new Vector2(echoCutOffset.x * facing, echoCutOffset.y) : echoSlamOffset, facing < 0, cut ? echoCutLead : echoSlamLead);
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

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            moveFrom = Position;
            stageAsked = false;
        }

        protected override bool TickTransition(float dt)
        {
            if (Act == ChorusAct)
            {
                // The color goes first; then he climbs up and sits down.
                if (!stageAsked && StateTime >= StateDuration * 0.5f)
                {
                    stageAsked = true;
                    if (stages != null && stages.Has(Act)) stages.Enter(Act, this);
                }
                float t = (StateTime - StateDuration) / Mathf.Max(0.01f, climbSeconds);
                Position = Arc(moveFrom, RaisedStage, 1.5f, Mathf.Clamp01(t));
                return t >= 1f && (stages == null || !stages.Busy);
            }
            if (!stageAsked)
            {
                FallToFloor(dt);
                if (StateTime < StateDuration) return false;
                stageAsked = true;
                if (stages != null) stages.Enter(Act, this);
            }
            return stages == null || !stages.Busy;
        }

        protected override void OnActStarted()
        {
            BossAttackDefinition chorus = definition.FindAttack(BleedingChorus);
            if (Act != ChorusAct) base.OnActStarted();
            else if (chorus != null) BeginTelegraph(chorus);
            else BeginNextAct();
        }

        // ---------------------------------------------------------------- hazards

        private BossHazard Hazard(BossHazardKind kind, BossAttackDefinition attack, float damage, Vector2 position, Vector2 velocity, Vector2 size, float warning, float life,
            float fade = 0f, Vector2 hitOffset = default, bool flip = false, float lead = 0f)
        {
            if (hazards == null || position.x < MinX - EdgeReach - 0.01f || position.x > MaxX + EdgeReach + 0.01f) return null;
            DamageInfo hit = MakeHit(attack, damage);
            hit.FromStage = true;
            hit.AttackId = attack.id + "_" + kind.ToString().ToLowerInvariant();
            hit.Heavy = false;
            hit.Knockback = Mathf.Min(hit.Knockback, 6f);
            return hazards.Spawn(new BossHazardSpec
            {
                Kind = kind, Position = position, Velocity = velocity, Size = size, ArmDelay = warning, Life = life, Fade = fade, HitOffset = hitOffset, Flip = flip, Lead = lead,
                Bounds = Rect.MinMaxRect(MinX - 3.5f, FloorY + 0.2f, MaxX + 3.5f, FloorY + 20f), Hit = hit
            });
        }
    }
}

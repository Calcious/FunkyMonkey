using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// What bosses with a show share: an act in which they are out of reach on their raised stage, a leap that comes down on
    /// Funky, the way they wait while the place changes, and throwing hazards.
    /// </summary>
    public abstract class StagedBoss : BossController
    {
        protected const float EdgeReach = 1f;

        [Tooltip("Seconds of the leap up to his raised stage.")] public float climbSeconds = 0.9f;

        [Header("Leap onto Funky")]
        public float riseSeconds = 0.35f;
        public float hangHeight = 4.4f, aimAt = 0.42f, fallSeconds = 0.15f;

        /// <summary>The act he plays from the raised stage, where he cannot be hurt.</summary>
        protected abstract int ShowAct { get; }
        /// <summary>The attack that act consists of. The act ends with it.</summary>
        protected abstract string ShowAttack { get; }

        public override bool IsInvulnerable => base.IsInvulnerable || Act == ShowAct && !IsExposed;
        /// <summary>True for a moment in the show act when he can be reached after all.</summary>
        protected virtual bool IsExposed => false;

        /// <summary>Where his leap comes down: the floor, or for some what Funky stands on.</summary>
        protected virtual float LandingHeight() => FloorY;
        protected float GroundUnderTarget()
        {
            RaycastHit2D under = Physics2D.Raycast(TargetPosition + new Vector2(0f, 0.3f), Vector2.down, 20f, (1 << 8) | (1 << 11));
            return under.collider != null ? Mathf.Max(FloorY, under.point.y) : FloorY;
        }
        public override float LandingY => Mathf.Max(FloorY, landing.y);

        protected Vector2 moveFrom, landing;
        private bool aimed, stageAsked;

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds) => moveFrom = Position;

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            if (Act != ShowAct) FallToFloor(dt);
        }

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            moveFrom = landing = Position;
            aimed = false;
            // Attacks without a swing of their own still have to announce themselves.
            if (attack.windows.Count == 0 && attack.id != ShowAttack)
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(Facing * 0.8f, 1.2f), Facing);
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (Act != ShowAct || attack.id != ShowAttack) return false;
            BeginNextAct();
            return true;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == ShowAttack;

        protected void Advance(float distance) => Position = new Vector2(Mathf.Clamp(Position.x + Facing * distance, MinX, MaxX), Position.y);

        protected Vector2 Clamped(float x, float y) => new Vector2(Mathf.Clamp(x, MinX, MaxX), y);

        /// <summary>Up, a pause in the air over Funky, and down. The spot locks at aimAt and is announced then.</summary>
        protected void Drop(BossAttackDefinition attack, float time, string warning)
        {
            float slam = attack.windows[0].start;
            if (time > slam) { Position = landing; return; }
            float top = (aimed ? landing.y : LandingHeight()) + hangHeight;
            if (!aimed)
            {
                float t = Mathf.Clamp01(time / riseSeconds);
                Position = Vector2.Lerp(moveFrom, Clamped(TargetPosition.x, top), Mathf.SmoothStep(0f, 1f, t));
                if (time < aimAt) return;
                aimed = true;
                landing = Clamped(TargetPosition.x, LandingHeight());
                GameEvents.BossTelegraph?.Invoke(gameObject, warning, slam - time);
                return;
            }
            float fall = (time - (slam - fallSeconds)) / Mathf.Max(0.01f, fallSeconds);
            Position = Vector2.Lerp(new Vector2(landing.x, top), landing, fall * fall * Mathf.Sign(fall));
        }

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            moveFrom = Position;
            stageAsked = false;
        }

        /// <summary>False if the way there is a passage like any other.</summary>
        protected virtual bool ClimbsToShow => true;
        /// <summary>Seconds in the old place before the way to the next one opens.</summary>
        protected virtual float TransitionLead => StateDuration;

        protected override bool TickTransition(float dt)
        {
            if (Act == ShowAct && ClimbsToShow)
            {
                // The picture changes first; then he goes up to his stage.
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
                if (StateTime < TransitionLead) return false;
                stageAsked = true;
                if (stages != null) stages.Enter(Act, this);
            }
            return stages == null || !stages.Busy;
        }

        protected override void OnActStarted()
        {
            BossAttackDefinition show = definition.FindAttack(ShowAttack);
            if (Act != ShowAct) base.OnActStarted();
            else if (show != null) BeginTelegraph(show);
            else BeginNextAct();
        }

        // ---------------------------------------------------------------- hazards

        protected BossHazard Hazard(BossHazardKind kind, BossAttackDefinition attack, float damage, Vector2 position, Vector2 velocity, Vector2 size, float warning, float life,
            float fade = 0f, Vector2 hitOffset = default, bool flip = false, float lead = 0f, bool harmless = false, float angle = 0f)
        {
            if (hazards == null || position.x < MinX - EdgeReach - 0.01f || position.x > MaxX + EdgeReach + 0.01f) return null;
            DamageInfo hit = MakeHit(attack, damage);
            hit.FromStage = true;
            hit.AttackId = attack.id + "_" + kind.ToString().ToLowerInvariant();
            hit.Floors = BossBlows.Floors(hit.AttackId);
            hit.Heavy = false;
            hit.Knockback = Mathf.Min(hit.Knockback, 6f);
            return hazards.Spawn(new BossHazardSpec
            {
                Kind = kind, Position = position, Velocity = velocity, Size = size, ArmDelay = warning, Life = life, Fade = fade, HitOffset = hitOffset, Flip = flip, Lead = lead, Harmless = harmless, Angle = angle,
                Bounds = Rect.MinMaxRect(MinX - 3.5f, FloorY + 0.2f, MaxX + 3.5f, FloorY + 20f), Hit = hit
            });
        }
    }
}

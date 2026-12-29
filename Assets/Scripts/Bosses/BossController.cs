using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum BossState { Dormant, Intro, Idle, Moving, Telegraph, Attacking, Recovering, Staggered, PhaseTransition, Defeated }

    /// <summary>
    /// Shared boss rules: states, attack choice, telegraphs, acts, stagger and health. Each boss adds
    /// only how its attacks move and what its acts do. Movement is kinematic and stays inside BossArena.
    /// </summary>
    public abstract class BossController : MonoBehaviour, IDamageable, IPoisonable, IStaggerable, IControllable
    {
        public BossDefinition definition;
        public BossArena arena;
        public BossHazardPool hazards;
        [Tooltip("Optional. The places a fight moves through.")] public BossStages stages;
        public SpriteAnimator animator;
        public SpriteRenderer spriteRenderer;
        [Tooltip("Zero picks a different seed each fight.")]
        public int seed;

        public event Action<BossState> StateChanged;

        public BossState State { get; private set; } = BossState.Dormant;
        public int Act { get; private set; } = 1;
        public float Health { get; private set; }
        public float StaggerBuildup { get; private set; }
        public bool IsStaggered => State == BossState.Staggered;
        /// <summary>How full his stagger bar is, 0 to 1. While he is staggered: how much of the opening is left.</summary>
        public virtual float StaggerShare => IsStaggered ? Mathf.Clamp01(1f - StateTime / Mathf.Max(0.01f, StateDuration)) : pendingStagger ? 1f
            : definition == null || definition.staggerMax <= 0f ? 0f : Mathf.Clamp01(StaggerBuildup / definition.staggerMax);
        /// <summary>False hides the stagger bar.</summary>
        public virtual bool ShowsStagger => !IsInvulnerable;
        /// <summary>Height at which an attack from above comes down.</summary>
        public virtual float LandingY => FloorY;
        public int Facing { get; private set; } = -1;
        public Vector2 Position { get; protected set; }
        public string CurrentAttackId => current != null ? current.id : "";
        public bool IsFighting { get; private set; }

        public Team Team => Team.Boss;
        public bool IsAlive { get { Initialize(); return State != BossState.Defeated; } }
        /// <summary>False while he is untouchable but the dome would hide what matters. The glow stays.</summary>
        public virtual bool ShowsBarrier => true;

        public virtual bool IsInvulnerable =>
            !IsFighting || State == BossState.Dormant || State == BossState.Intro || State == BossState.PhaseTransition || State == BossState.Defeated;

        public float StateTime { get; private set; }
        protected float StateDuration { get; private set; }
        protected System.Random Rng { get; private set; }
        /// <summary>Where the target stood when the current telegraph committed.</summary>
        protected Vector2 CommittedTarget { get; private set; }

        private readonly Dictionary<string, float> readyAt = new Dictionary<string, float>();
        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private struct Dose { public float perSecond, left; }
        private const float PoisonStep = 0.5f;
        private readonly List<Dose> doses = new List<Dose>();
        private float poisonOwed, untilPoison;
        private Rigidbody2D body;
        protected Transform target;
        private IDamageable targetHealth;
        private BossAttackDefinition current;
        private bool[] opened = new bool[0];
        private string lastAttackId;
        private int comboLength;
        private bool pendingStagger;
        private bool paused;
        private bool initialized;
        private float clock;
        private float nextContactAt;
        private Vector2 home;

        public float MinX => (arena != null ? arena.minX : home.x - 9f) + HalfWidth;
        public float MaxX => (arena != null ? arena.maxX : home.x + 9f) - HalfWidth;
        public float FloorY => arena != null ? arena.floorY : home.y;
        protected Vector2 RaisedStage => arena != null ? arena.raisedStage : new Vector2(MaxX - 1f, FloorY + 3.5f);
        private float HalfWidth => definition != null ? definition.bodySize.x * 0.5f : 0.5f;

        // ---------------------------------------------------------------- lifecycle

        private void Awake() => Initialize();
        private void FixedUpdate() => Tick(Time.fixedDeltaTime);

        /// <summary>Safe to call more than once. Also lets edit mode tests use a boss without Awake.</summary>
        public void Initialize()
        {
            if (initialized || definition == null) return;
            initialized = true;
            body = GetComponent<Rigidbody2D>();
            Health = definition.maxHealth;
            Position = home = transform.position;
            SetSeed(seed != 0 ? seed : Environment.TickCount);
            if (spriteRenderer != null && spriteRenderer.sprite == null && (animator == null || animator.set == null))
            {
                spriteRenderer.sprite = PlaceholderSprite.Square;
                spriteRenderer.color = Palette.Steel;
                spriteRenderer.transform.localScale = new Vector3(definition.bodySize.x, definition.bodySize.y, 1f);
                spriteRenderer.transform.localPosition = new Vector3(0f, definition.bodySize.y * 0.5f, 0f);
            }
            ApplyFacing();
        }

        /// <summary>Puts the boss somewhere else, for example when the fight moves to another place.</summary>
        public void MoveTo(Vector2 position, BossArena where)
        {
            Initialize();
            if (where != null) arena = where;
            Position = position;
            transform.position = position;
            if (body != null) body.position = position;
        }

        public void SetSeed(int value) => Rng = new System.Random(value);

        public void SetTarget(GameObject player)
        {
            target = player != null ? player.transform : null;
            targetHealth = player != null ? player.GetComponentInChildren<IDamageable>() : null;
        }

        public void PlayIntro()
        {
            Initialize();
            if (State != BossState.Dormant) return;
            FindTarget();
            FaceTarget();
            Enter(BossState.Intro, 0f);
            Play("intro");
            RaiseHealth();
        }

        /// <summary>Ends the intro (or skips it) and lets the boss act.</summary>
        public void StartFight()
        {
            Initialize();
            if (State != BossState.Dormant && State != BossState.Intro) return;
            FindTarget();
            IsFighting = true;
            RaiseHealth();
            GameEvents.BossPhaseChanged?.Invoke(definition.id, Act);
            EnterIdle(definition.idleSeconds);
        }

        /// <summary>Permanently ends the fight without a death, for example when the player loses.</summary>
        public void StopFight()
        {
            ClearHazards();
            IsFighting = false;
            doses.Clear();
            if (State == BossState.Defeated || State == BossState.Dormant) return;
            current = null;
            EnterIdle(0f);
        }

        /// <summary>True starts a waiting boss. During a fight, false freezes the boss and its hazards until true.</summary>
        public void SetControlEnabled(bool enabled)
        {
            paused = !enabled;
            if (hazards != null) hazards.Paused = paused;
            if (enabled && !IsFighting) StartFight();
        }

        public void ClearHazards()
        {
            if (hazards != null) hazards.Clear();
        }

        // ---------------------------------------------------------------- damage

        public HitOutcome ReceiveHit(in DamageInfo hit)
        {
            Initialize();
            if (hit.Team == Team.Boss || !IsFighting || !IsAlive) return HitOutcome.Ignored;
            if (IsInvulnerable) return HitOutcome.Guarded;

            float share = DamageShare(hit);
            HitOutcome outcome = Lose(hit.Amount * share, out bool actEnded);
            if (share < 1f && outcome == HitOutcome.Hit)
            {
                if (!actEnded) OnAbsorbed(hit);
                return HitOutcome.Guarded;
            }
            if (outcome == HitOutcome.Hit && !actEnded) AddStagger(hit.Stagger);
            return outcome;
        }

        private HitOutcome Lose(float amount, out bool actEnded)
        {
            float actEnd = definition.ActEndHealth(Act);
            Health = Mathf.Max(actEnd, Health - Mathf.Max(0f, amount));
            RaiseHealth();
            actEnded = Health > 0f && actEnd > 0f && Health <= actEnd;
            if (actEnded) BeginNextAct();
            if (Health > 0f) return HitOutcome.Hit;
            Die();
            return HitOutcome.Killed;
        }

        public bool IsPoisoned => doses.Count > 0;

        public void Poison(float total, float seconds)
        {
            if (total > 0f && seconds > 0f && IsFighting && IsAlive) doses.Add(new Dose { perSecond = total / seconds, left = seconds });
        }

        /// <summary>Poison waits while he is untouchable, so no part of the fight wastes it. It can end an act or the fight.</summary>
        private void TickPoison(float dt)
        {
            if (doses.Count == 0 || IsInvulnerable) return;
            for (int i = doses.Count - 1; i >= 0; i--)
            {
                Dose dose = doses[i];
                poisonOwed += dose.perSecond * Mathf.Min(dt, dose.left);
                dose.left -= dt;
                if (dose.left <= 0f) doses.RemoveAt(i); else doses[i] = dose;
            }
            untilPoison -= dt;
            if (untilPoison > 0f && doses.Count > 0) return;
            untilPoison = PoisonStep;
            float amount = poisonOwed;
            poisonOwed = 0f;
            Lose(amount, out _);
        }

        private void Die()
        {
            if (State == BossState.Defeated) return;
            doses.Clear();
            current = null;
            IsFighting = false;
            Enter(BossState.Defeated, 0f);
            ClearHazards();
            Play("defeat");
            GameEvents.BossDied?.Invoke(definition.id);
        }

        public void Unbalance(float amount)
        {
            if (IsFighting && IsAlive && !IsInvulnerable) AddStagger(amount);
        }

        private void AddStagger(float amount)
        {
            if (amount <= 0f || definition.staggerMax <= 0f || pendingStagger || State == BossState.Staggered) return;
            StaggerBuildup += amount;
            if (StaggerBuildup < definition.staggerMax) return;
            bool committed = State == BossState.Telegraph || State == BossState.Attacking;
            if (committed && !definition.staggerInterruptsAttacks) pendingStagger = true;
            else EnterStagger(definition.staggerSeconds);
        }

        private void RaiseHealth() => GameEvents.BossHealthChanged?.Invoke(definition.id, Health, definition.maxHealth);

        // ---------------------------------------------------------------- state machine

        public void Tick(float dt)
        {
            Initialize();
            if (!initialized || paused || dt <= 0f) return;
            clock += dt;
            StateTime += dt;
            TickPoison(dt);
            if (IsFighting && State != BossState.PhaseTransition) OnTick(dt);
            if (!pendingStagger && State != BossState.Staggered)
                StaggerBuildup = Mathf.Max(0f, StaggerBuildup - definition.staggerDecayPerSecond * dt);

            switch (State)
            {
                case BossState.Dormant:
                    Position = transform.position;
                    return;
                case BossState.Intro:
                case BossState.Defeated:
                    FallToFloor(dt);
                    break;
                case BossState.Idle: TickIdle(dt); break;
                case BossState.Moving: TickMoving(dt); break;
                case BossState.Telegraph:
                    OnTelegraphTick(current, StateTime, StateDuration, dt);
                    if (StateTime >= StateDuration) BeginAttack();
                    break;
                case BossState.Attacking: TickAttack(dt); break;
                case BossState.Recovering:
                case BossState.Staggered:
                    FallToFloor(dt);
                    if (StateTime >= StateDuration) EnterIdle(definition.idleSeconds * definition.Tuning(Act).idleScale);
                    break;
                case BossState.PhaseTransition:
                    if (TickTransition(dt)) OnActStarted();
                    break;
            }

            TickContact();
            Position = new Vector2(Mathf.Clamp(Position.x, MinX - Overreach, MaxX + Overreach), Mathf.Max(Position.y, FloorY));
            if (body != null && Application.isPlaying) body.MovePosition(Position);
            else transform.position = Position;
        }

        private void TickIdle(float dt)
        {
            FallToFloor(dt);
            if (!CanAct) return;
            if (animator != null && animator.Current == "turn" && animator.Finished) Play("idle");
            if (FaceTarget()) Play("turn");
            if (StateTime < StateDuration) return;

            BossAttackDefinition next = ChooseAttack(false);
            if (next != null)
            {
                comboLength = 1;
                BeginTelegraph(next);
                return;
            }
            Enter(BossState.Moving, definition.maxApproachSeconds);
            Play("walk");
        }

        private void TickMoving(float dt)
        {
            FallToFloor(dt);
            if (!CanAct) { EnterIdle(0f); return; }
            FaceTarget();
            if (DistanceToTarget > definition.stopDistance)
                Position += new Vector2(Facing * definition.moveSpeed * definition.Tuning(Act).moveScale * dt, 0f);

            BossAttackDefinition next = ChooseAttack(StateTime >= StateDuration);
            if (next != null)
            {
                comboLength = 1;
                BeginTelegraph(next);
            }
            else if (StateTime >= StateDuration) EnterIdle(definition.idleSeconds);
        }

        private BossAttackDefinition ChooseAttack(bool ignoreRange) =>
            BossAttackSelector.Choose(definition.attacks, Act, DistanceToTarget, lastAttackId, IsReady, Rng, ignoreRange);

        private bool IsReady(string attackId) => !readyAt.TryGetValue(attackId, out float at) || clock >= at;

        /// <summary>Commits to an attack: facing and target position lock here and hold until recovery ends.</summary>
        protected void BeginTelegraph(BossAttackDefinition attack)
        {
            FaceTarget();
            current = attack;
            lastAttackId = attack.id;
            CommittedTarget = target != null ? (Vector2)target.position : Position + new Vector2(Facing * 3f, 0f);
            float seconds = TelegraphSeconds(attack, Mathf.Max(definition.minTelegraphSeconds, attack.telegraph * definition.Tuning(Act).telegraphScale));
            Enter(BossState.Telegraph, seconds);
            Play("telegraph_" + attack.id, seconds);
            GameEvents.BossTelegraph?.Invoke(gameObject, attack.id, seconds);
            OnTelegraphStarted(attack, seconds);
        }

        private void BeginAttack()
        {
            opened = new bool[current.windows.Count];
            struck.Clear();
            Enter(BossState.Attacking, current.active);
            Play(AttackClip(current), LoopsWhileActive(current) ? 0f : current.active);
            OnAttackStarted(current);
        }

        private void TickAttack(float dt)
        {
            BossAttackDefinition attack = current;
            bool finished = OnAttackTick(attack, StateTime, dt) || StateTime >= StateDuration;

            for (int i = 0; i < attack.windows.Count; i++)
            {
                BossHitWindow w = attack.windows[i];
                if (StateTime < w.start) continue;
                Vector2 center = WorldPoint(w.offset);
                bool justOpened = !opened[i];
                if (justOpened)
                {
                    opened[i] = true;
                    struck.Clear();
                    GameEvents.AttackActive?.Invoke(gameObject, attack.id, center, Facing);
                    OnHitWindowOpened(attack, i);
                }
                // A window shorter than one step still strikes once.
                if (!justOpened && StateTime > w.end) continue;
                BossHits.Strike(center, w.size, MakeHit(attack, attack.damage * w.damageScale), Position, struck);
                if (State != BossState.Attacking || current != attack) return; // the hit was answered or ended the fight
            }
            if (finished) EndAttack();
        }

        private void EndAttack()
        {
            BossAttackDefinition attack = current;
            readyAt[attack.id] = clock + attack.cooldown;
            current = null;
            if (OnAttackEnded(attack)) return;
            if (pendingStagger)
            {
                EnterStagger(definition.staggerSeconds);
                return;
            }

            BossAttackDefinition next = ChooseFollowUp(attack);
            if (next != null)
            {
                comboLength++;
                BeginTelegraph(next);
                return;
            }
            float seconds = attack.recovery * definition.Tuning(Act).recoveryScale + ExtraRecovery(attack);
            Enter(BossState.Recovering, Mathf.Max(definition.minRecoverySeconds, seconds));
            Play("recover", StateDuration);
        }

        private BossAttackDefinition ChooseFollowUp(BossAttackDefinition after)
        {
            if (!CanAct || comboLength >= definition.maxComboLength || after.followUps.Count == 0 || ExtraRecovery(after) > 0f) return null;
            if (Rng.NextDouble() >= definition.Tuning(Act).comboChance) return null;
            BossAttackDefinition next = definition.FindAttack(after.followUps[Rng.Next(after.followUps.Count)]);
            bool usable = next != null && next != after && next.AllowedIn(Act) && next.InRange(DistanceToTarget);
            return usable ? next : null;
        }

        /// <summary>Moves to the next act. Called by health loss, or by a boss whose act ends by script.</summary>
        protected void BeginNextAct()
        {
            current = null;
            pendingStagger = false;
            StaggerBuildup = 0f;
            Act++;
            ClearHazards();
            Enter(BossState.PhaseTransition, definition.transitionSeconds);
            Play("phase", definition.transitionSeconds);
            OnTransitionStarted();
            GameEvents.BossPhaseChanged?.Invoke(definition.id, Act);
        }

        protected void EnterIdle(float seconds)
        {
            Enter(BossState.Idle, seconds);
            Play("idle");
        }

        protected void EnterStagger(float seconds)
        {
            current = null;
            pendingStagger = false;
            StaggerBuildup = 0f;
            Enter(BossState.Staggered, seconds);
            Play("stagger");
            GameEvents.BossStaggered?.Invoke(gameObject);
        }

        private void Enter(BossState next, float seconds)
        {
            State = next;
            StateTime = 0f;
            StateDuration = seconds;
            StateChanged?.Invoke(next);
        }

        private void TickContact()
        {
            BossContactRules rules = definition.contact;
            if (!rules.enabled || !CanAct || IsInvulnerable || State == BossState.Attacking || State == BossState.Staggered || clock < nextContactAt) return;
            struck.Clear();
            var hit = new DamageInfo { AttackId = "contact", Team = Team.Boss, Amount = rules.damage, Knockback = rules.knockback, Source = gameObject };
            BossHits.Strike(WorldPoint(new Vector2(0f, definition.bodySize.y * 0.5f)), definition.bodySize, hit, Position, struck);
            if (struck.Count > 0) nextContactAt = clock + rules.interval;
        }

        // ---------------------------------------------------------------- hooks for each boss

        /// <summary>Every step of the fight, whatever he is doing, but not while the place changes.</summary>
        protected virtual void OnTick(float dt) { }
        protected virtual float TelegraphSeconds(BossAttackDefinition attack, float usual) => usual;
        /// <summary>Below 1 the blow is swallowed: it counts as guarded, and OnAbsorbed follows.</summary>
        protected virtual float DamageShare(in DamageInfo hit) => 1f;
        protected virtual void OnAbsorbed(in DamageInfo hit) { }
        /// <summary>How far he may leave the arena right now, for attacks that fly off the side.</summary>
        protected virtual float Overreach => 0f;
        protected virtual void OnTelegraphStarted(BossAttackDefinition attack, float seconds) { }
        protected virtual void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt) { }
        protected virtual void OnAttackStarted(BossAttackDefinition attack) { }
        /// <returns>True to end the active part early.</returns>
        protected virtual bool OnAttackTick(BossAttackDefinition attack, float time, float dt) => false;
        protected virtual void OnHitWindowOpened(BossAttackDefinition attack, int index) { }
        /// <returns>True when the boss already chose its next state.</returns>
        protected virtual bool OnAttackEnded(BossAttackDefinition attack) => false;
        protected virtual float ExtraRecovery(BossAttackDefinition attack) => 0f;
        protected virtual void OnTransitionStarted() { }
        /// <returns>True when the transition is over.</returns>
        protected virtual bool TickTransition(float dt)
        {
            FallToFloor(dt);
            return StateTime >= StateDuration;
        }
        protected virtual void OnActStarted() => EnterIdle(definition.idleSeconds);
        protected virtual string AttackClip(BossAttackDefinition attack) => "attack_" + attack.id;
        protected virtual bool LoopsWhileActive(BossAttackDefinition attack) => false;

        // ---------------------------------------------------------------- helpers

        protected bool CanAct => IsFighting && target != null && (targetHealth == null || targetHealth.IsAlive);
        protected float DistanceToTarget => target != null ? Mathf.Abs(target.position.x - Position.x) : float.MaxValue;
        protected Vector2 TargetPosition => target != null ? (Vector2)target.position : Position;

        protected DamageInfo MakeHit(BossAttackDefinition attack, float damage) => new DamageInfo
        {
            AttackId = attack.id, Team = Team.Boss, Amount = damage, Knockback = attack.knockback,
            Hitstop = attack.hitstop, Heavy = attack.heavy, Source = gameObject
        };

        protected Vector2 WorldPoint(Vector2 offset) => Position + new Vector2(offset.x * Facing, offset.y);

        protected static Vector2 Arc(Vector2 from, Vector2 to, float height, float t)
        {
            t = Mathf.Clamp01(t);
            return Vector2.Lerp(from, to, t) + new Vector2(0f, 4f * height * t * (1f - t));
        }

        protected void FallToFloor(float dt)
        {
            if (Position.y > FloorY) Position = new Vector2(Position.x, Mathf.Max(FloorY, Position.y - 18f * dt));
        }

        protected void Face(int side)
        {
            Facing = side;
            ApplyFacing();
        }

        /// <returns>True when the facing changed.</returns>
        protected bool FaceTarget()
        {
            if (target == null) return false;
            float dx = target.position.x - Position.x;
            int side = Mathf.Abs(dx) < 0.1f ? Facing : dx > 0f ? 1 : -1;
            if (side == Facing) return false;
            Facing = side;
            ApplyFacing();
            return true;
        }

        private void ApplyFacing()
        {
            if (spriteRenderer != null) spriteRenderer.flipX = Facing < 0;
        }

        protected void Play(string clip, float duration = 0f)
        {
            if (animator != null) animator.Play(clip, duration, true);
        }

        private void FindTarget()
        {
            if (target == null) SetTarget(GameObject.FindGameObjectWithTag("Player"));
        }
    }
}

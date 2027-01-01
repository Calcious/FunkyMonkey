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
    public abstract class BossController : MonoBehaviour, IDamageable, IPoisonable, IStaggerable, IControllable, IFoe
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
        public float StateDuration { get; private set; }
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
        private int blowsTaken;   // moves, not single hits, in the opening he is in
        private string lastBlow;
        private float lastBlowAt;
        /// <summary>After getting up from a stagger nothing builds up for this long.</summary>
        public const float StaggerImmunity = 5f;
        private float staggerImmuneLeft;
        /// <summary>1 right after getting up, down to 0 when he can be staggered again.</summary>
        public float ImmunityShare => Mathf.Clamp01(staggerImmuneLeft / StaggerImmunity);
        public bool IsCommitted => State == BossState.Telegraph || State == BossState.Attacking;
        public virtual bool CanBeRemixed => IsFighting && IsAlive && !IsInvulnerable;
        /// <summary>Poison waits while this is true.</summary>
        protected virtual bool PoisonWaits => IsInvulnerable;
        public virtual bool CanBeReached => IsFighting && IsAlive && !IsInvulnerable;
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

        /// <summary>0 to 3. See BossGrowth.</summary>
        public int GrowthLevel { get; private set; }

        /// <summary>He has heard about the others. Call once, before the fight; the shared definition stays as it is.</summary>
        public void Grow(int rivals)
        {
            Initialize();
            if (rivals <= 0 || IsFighting || GrowthLevel > 0) return;
            GrowthLevel = BossGrowth.Level(rivals);
            definition = Instantiate(definition);
            definition.maxHealth = Mathf.Round(definition.maxHealth * BossGrowth.HealthTimes(rivals, HealthPerRival));
            Health = definition.maxHealth;
            if (GrowthLevel > 0) OnGrown(GrowthLevel);
        }

        /// <summary>Health he gains for each rival who fell, as a share of his own.</summary>
        protected virtual float HealthPerRival => BossGrowth.HealthPerRival;

        /// <summary>His own passive, from growth level 3: what is left of a blow, and what his own blows gain. 1 changes nothing.</summary>
        protected virtual float PassiveHide => 1f;
        protected virtual float PassiveDamage => 1f;
        protected virtual float PassiveStagger => 1f;

        /// <summary>A boss adds what it has learned to its own copy of the definition here.</summary>
        protected virtual void OnGrown(int level) { }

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
            carried = 0f;
            RaiseHealth();
            GameEvents.BossPhaseChanged?.Invoke(definition.id, Act);
            if (GrowthLevel > 0) GameEvents.BossGrown?.Invoke(gameObject, GrowthLevel);
            EnterIdle(definition.idleSeconds);
        }

        /// <summary>Permanently ends the fight without a death, for example when the player loses.</summary>
        public void StopFight()
        {
            ClearHazards();
            IsFighting = false;
            doses.Clear();
            carried = 0f;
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

            float share = hit.Remix ? 1f : DamageShare(hit);
            if (hit.Remix && !hit.Echo) CarryOver(hit.Amount * (GrowthLevel >= BossGrowth.Passive ? PassiveHide : 1f), hit.AttackId);
            HitOutcome outcome = Lose(hit.Amount * share * (GrowthLevel >= BossGrowth.Passive ? PassiveHide : 1f), hit.Point == Vector2.zero ? Middle : hit.Point, KindOf(hit, share), out bool actEnded);
            if (share < 1f && outcome == HitOutcome.Hit)
            {
                if (!actEnded) OnAbsorbed(hit);
                return HitOutcome.Guarded;
            }
            if (outcome == HitOutcome.Hit && !actEnded)
            {
                if (CanStagger) AddStagger(hit.Stagger);
                if (State == BossState.Recovering && !hit.Echo && !hit.Thrown && (hit.AttackId != lastBlow || StateTime - lastBlowAt > 0.5f))
                {
                    blowsTaken++;
                    lastBlow = hit.AttackId;
                    lastBlowAt = StateTime;
                }
                OnStruck(hit);
            }
            return outcome;
        }

        /// <summary>Blows cannot take him below this, whatever they are worth.</summary>
        protected virtual float HealthFloor => 0f;

        public float RemixLoss(float amount) => Health - Mathf.Min(Health, Mathf.Max(definition.ActEndHealth(Act), HealthFloor, Health - amount * (GrowthLevel >= BossGrowth.Passive ? PassiveHide : 1f)));

        // ---------------------------------------------------------------- what a Remix Attack has left over

        private float carried, carryIn;
        private string carriedFrom;
        /// <summary>What the end of an act cut off a Remix Attack. It arrives in the next act in which blows count.</summary>
        public float Carried => carried;
        /// <summary>Beats of Greatest Hits still to come. Funky counts them and tells him.</summary>
        public int BeatsOwed { get; private set; }
        public void ExpectBeats(int beats) => BeatsOwed = beats;
        /// <summary>Part of a Remix Attack is waiting for a moment when he can be hurt.</summary>
        public bool OwesRest => IsFighting && IsAlive && (carried > 0f || BeatsOwed > 0 && !CanBeReached);
        private int LastAct => definition.actThresholds.Count + 1;
        /// <summary>Some acts are won by other means: a chase, bells, bins, a bridge.</summary>
        private bool ActHasHealth => Act >= LastAct || definition.ActEndHealth(Act) > 0f;
        /// <summary>The health he had when the current act began, if nobody touched him before it.</summary>
        private float ActTop
        {
            get
            {
                float top = definition.maxHealth;
                for (int act = 1; act < Act; act++) if (definition.ActEndHealth(act) > 0f) top = definition.ActEndHealth(act);
                return top;
            }
        }

        private void CarryOver(float amount, string attackId)
        {
            if (Act >= LastAct) return;   // nothing comes after the last one
            float left = amount - (Health - Mathf.Max(definition.ActEndHealth(Act), HealthFloor));
            if (left <= 0f) return;
            carried += left;
            carriedFrom = attackId;
            carryIn = RemixAttacks.CarryDelay;
        }

        /// <summary>Waits until he can be hurt again. Never takes more than half of an act, counting what he lost before it began; the rest is gone.</summary>
        private void TickCarried(float dt)
        {
            if (carried <= 0f || !ActHasHealth || !CanBeReached) return;
            carryIn -= dt;
            if (carryIn > 0f) return;
            float end = definition.ActEndHealth(Act), half = end + (ActTop - end) * (1f - RemixAttacks.CarryLimit), amount = Mathf.Min(carried, Health - half);
            carried = 0f;
            if (amount < 1f) return;
            GameEvents.RemixAftershock?.Invoke(gameObject, carriedFrom, amount, Middle);
            Lose(amount, Middle, DamageKind.Dealt, out _);
        }

        private Vector2 Middle => Position + new Vector2(0f, definition.bodySize.y * 0.6f);
        private static DamageKind KindOf(in DamageInfo hit, float share) =>
            share < 1f ? DamageKind.Blocked : hit.Echo ? DamageKind.Small : hit.Critical ? DamageKind.Critical : DamageKind.Dealt;

        private float poisonShown;   // poison gathers until there is a number worth showing

        private HitOutcome Lose(float amount, Vector2 at, DamageKind kind, out bool actEnded, bool poison = false)
        {
            float actEnd = definition.ActEndHealth(Act), before = Health;
            Health = Mathf.Min(before, Mathf.Max(actEnd, HealthFloor, before - Mathf.Max(0f, amount)));
            float lost = before - Health;
            if (lost > 0f)
            {
                if (target != null && target.TryGetComponent(out PlayerVitals funky)) funky.Dealt(lost);
                if (poison) poisonShown += lost;
                else GameEvents.DamageShown?.Invoke(gameObject, lost, at, kind);
            }
            if (poisonShown >= 1f || poisonShown > 0f && (doses.Count == 0 || Health <= 0f))
            {
                GameEvents.DamageShown?.Invoke(gameObject, poisonShown, Middle, DamageKind.Small);
                poisonShown = 0f;
            }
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
            if (total <= 0f || seconds <= 0f || !IsFighting || !IsAlive) return;
            if (doses.Count == 0 && poisonOwed <= 0f) untilPoison = PoisonStep;
            doses.Add(new Dose { perSecond = total / seconds, left = seconds });
        }

        /// <summary>Poison waits while he is untouchable, so no part of the fight wastes it. It can end an act or the fight.</summary>
        private void TickPoison(float dt)
        {
            if (doses.Count == 0 && poisonOwed <= 0f || PoisonWaits) return;
            for (int i = doses.Count - 1; i >= 0; i--)
            {
                Dose dose = doses[i];
                poisonOwed += dose.perSecond * Mathf.Min(dt, dose.left);
                dose.left -= dt;
                if (dose.left <= 0f) doses.RemoveAt(i); else doses[i] = dose;
            }
            untilPoison -= dt;
            if (untilPoison > 0f) return;
            untilPoison = PoisonStep;
            float amount = poisonOwed;
            poisonOwed = 0f;
            Lose(amount, Middle, DamageKind.Small, out _, true);
        }

        private void Die()
        {
            if (State == BossState.Defeated) return;
            doses.Clear();
            carried = 0f;
            current = null;
            IsFighting = false;
            Enter(BossState.Defeated, 0f);
            ClearHazards();
            Play("defeat");
            GameEvents.BossDied?.Invoke(definition.id);
        }

        public void Unbalance(float amount)
        {
            if (IsFighting && IsAlive && !IsInvulnerable && CanStagger) AddStagger(amount);
        }

        private void AddStagger(float amount)
        {
            if (amount <= 0f || definition.staggerMax <= 0f || pendingStagger || State == BossState.Staggered || staggerImmuneLeft > 0f) return;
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
            TickCarried(dt);
            if (staggerImmuneLeft > 0f && State != BossState.Staggered) staggerImmuneLeft -= dt;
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
                    if (State == BossState.Recovering && StateTime >= StateDuration && Answers()) break;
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

        /// <summary>The opening was his, all of it; what comes right after it is not. Greed gets answered.</summary>
        private bool Answers()
        {
            if (definition.patience <= 0 || blowsTaken < definition.patience || !CanAct || !IsReady(definition.answerId)) return false;
            BossAttackDefinition answer = definition.FindAttack(definition.answerId);
            if (answer == null || !answer.AllowedIn(Act)) return false;
            comboLength = 1;
            OnAnswering();
            BeginTelegraph(answer);
            return true;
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

        private bool IsReady(string attackId) => MayUse(attackId) && (!readyAt.TryGetValue(attackId, out float at) || clock >= at);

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
                HitOutcome outcome = BossHits.Strike(center, w.size, BodyBlow(attack, w), Position, struck);
                if (outcome != HitOutcome.Ignored) OnSwingAnswered(attack, outcome);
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
            blowsTaken = 0;
            lastBlow = null;
            Enter(BossState.Recovering, Mathf.Max(definition.minRecoverySeconds, seconds + ChainRecovery));
            Play("recover", StateDuration);
        }

        private BossAttackDefinition ChooseFollowUp(BossAttackDefinition after)
        {
            if (!CanAct || comboLength >= MaxChain || after.followUps.Count == 0 || ExtraRecovery(after) > 0f) return null;
            if (Rng.NextDouble() >= definition.Tuning(Act).comboChance) return null;
            BossAttackDefinition next = definition.FindAttack(after.followUps[Rng.Next(after.followUps.Count)]);
            bool usable = next != null && next != after && MayUse(next.id) && next.AllowedIn(Act) && next.InRange(DistanceToTarget);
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
            staggerImmuneLeft = StaggerImmunity;   // starts to run when he is up again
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
        /// <summary>False while an attack makes no sense, for example without the thing he would throw.</summary>
        protected virtual bool MayUse(string attackId) => true;
        /// <summary>How many attacks he has made in a row, this one included.</summary>
        protected int ChainLength => comboLength;
        /// <summary>The longest chain he makes in the current act.</summary>
        protected virtual int MaxChain => definition.Tuning(Act).chain > 0 ? definition.Tuning(Act).chain : definition.maxComboLength;
        /// <summary>Added to the recovery when a chain ends.</summary>
        protected virtual float ChainRecovery => Mathf.Max(0, comboLength - 1) * definition.breathPerAttack;
        /// <summary>He has taken enough and is about to answer. Moves him if his answer needs it.</summary>
        protected virtual void OnAnswering() { }
        protected virtual bool CanStagger => true;
        /// <summary>A blow landed on him and did not end the act.</summary>
        protected virtual void OnStruck(in DamageInfo hit) { }
        /// <summary>One of his own swings met somebody.</summary>
        protected virtual void OnSwingAnswered(BossAttackDefinition attack, HitOutcome outcome) { }
        /// <summary>He gets health back, but never more than he had when the act began.</summary>
        protected void Mend(float amount)
        {
            float before = Health;
            Health = Mathf.Max(Health, Mathf.Min(ActTop, Health + amount));
            if (Health > before) GameEvents.DamageShown?.Invoke(gameObject, Health - before, Middle, DamageKind.Healed);
            RaiseHealth();
        }

        /// <summary>As good as new at once, without a number to read. Only for somebody who is not really fighting.</summary>
        protected void Renew() => Health = definition.maxHealth;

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

        /// <summary>Funky is staggered and could not get out of the way.</summary>
        protected bool TargetIsDown => target != null && target.TryGetComponent(out PlayerController funky) && funky.State == PlayerState.Staggered;
        protected virtual bool CanAct => IsFighting && target != null && (targetHealth == null || targetHealth.IsAlive);
        protected float DistanceToTarget => target != null ? Mathf.Abs(target.position.x - Position.x) : float.MaxValue;
        protected Vector2 TargetPosition => target != null ? (Vector2)target.position : Position;

        private DamageInfo BodyBlow(BossAttackDefinition attack, BossHitWindow window)
        {
            DamageInfo hit = MakeHit(attack, attack.damage * window.damageScale);
            hit.Floors = BossBlows.Floors(attack.id, window.damageScale);
            return hit;
        }

        protected DamageInfo MakeHit(BossAttackDefinition attack, float damage) => new DamageInfo
        {
            Stagger = BossBlows.Stagger(definition.id, damage, attack.heavy) * (GrowthLevel >= BossGrowth.Passive ? PassiveStagger : 1f),
            AttackId = attack.id, Team = Team.Boss, Amount = damage * (GrowthLevel >= BossGrowth.Passive ? PassiveDamage : 1f), Knockback = attack.knockback,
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

        /// <summary>For a trip between places: where he is, what he does, which way he looks.</summary>
        public void Carry(Vector2 position, string clip, int side)
        {
            MoveTo(position, null);
            if (side != 0 && side != Facing) Face(side);
            if (clip != null && animator != null && animator.set != null && animator.set.Find(clip) != null && animator.Current != clip) Play(clip);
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

        protected virtual void Play(string clip, float duration = 0f)
        {
            if (animator != null) animator.Play(clip, duration, true);
        }

        private void FindTarget()
        {
            if (target == null) SetTarget(GameObject.FindGameObjectWithTag("Player"));
        }
    }
}

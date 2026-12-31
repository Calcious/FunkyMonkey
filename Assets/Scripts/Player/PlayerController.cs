using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum PlayerState { Grounded, Airborne, Attacking, MoveTech, Hurt, Healing, Dead, Locked, Staggered, OnWall }

    /// <summary>
    /// Funky's movement and combat state machine. Input is buffered in Update; every state runs in FixedUpdate.
    /// Health and hit results belong to PlayerVitals.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerVitals))]
    [DisallowMultipleComponent]
    public partial class PlayerController : MonoBehaviour, IControllable, IMoveTechUser, ISlowable, ILaunchable
    {
        private const float GroundProbeInset = 0.05f;
        private const float GroundProbeReach = 0.1f;

        public PlayerTuning tuning = new PlayerTuning();
        public DodgeTech dodge = new DodgeTech();
        public IronGuardTech ironGuard = new IronGuardTech();
        public PhaseShiftTech phaseShift = new PhaseShiftTech();
        public ShoulderRushTech shoulderRush = new ShoulderRushTech();
        public BassLeapTech bassLeap = new BassLeapTech();
        public ParryTech parry = new ParryTech();
        public ScurryTech scurry = new ScurryTech();
        public ShadowGlideTech shadowGlide = new ShadowGlideTech();
        public SpotlightStepTech spotlightStep = new SpotlightStepTech();
        public StandStillTech standStill = new StandStillTech();
        public MoveLibrary library;
        [SerializeField] private ComboLoadout loadout = new ComboLoadout();
        [Tooltip("The body collider. Its bottom edge is at the feet.")] public Collider2D bodyCollider;
        public SpriteAnimator animator;
        public SpriteRenderer spriteRenderer;

        private struct PressBuffer
        {
            private float left;
            public bool Pending => left > 0f;
            public void Press(float seconds) => left = seconds;
            public void Tick(float dt) => left -= dt;
            public void Clear() => left = 0f;
        }

        private readonly ComboSequencer sequencer = new ComboSequencer();
        /// <summary>What the attributes of the moves have built up.</summary>
        public readonly ComboFlow Flow = new ComboFlow();
        private readonly List<string> combo = new List<string>();
        private BuildConfig config;
        private string guestMove;
        private bool guestPlays;
        private RemixAttack remixAttack;
        private RemixPerformance performance;
        private PressBuffer remixPress;
        private float meter;
        private float driveLeft;                  // Midnight Convertible: seconds of extra attack speed
        private float costumeLeft;                // Costume Change: seconds of extra damage
        private float explosionLeft;              // Funky Explosion: seconds of extra critical chance
        private float screamIn, screamDamage;     // Unplugged: the echo that is still to come
        private IDamageable foe;
        private bool foeWasStaggered;
        private float staggeredFor;
        private float blowPower = 1f, blowStagger = 1f;   // what the combo makes of the blow being dealt
        private readonly List<Collider2D> supports = new List<Collider2D>();
        private readonly List<Collider2D> droppedPlatforms = new List<Collider2D>();
        private readonly List<Collider2D> overlaps = new List<Collider2D>();
        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private readonly RaycastHit2D[] castHits = new RaycastHit2D[8];

        private Rigidbody2D body;
        private PlayerVitals vitals;
        private IPlayerInputSource input;
        private IMoveTech moveTech;
        /// <summary>Option: Remix Attacks play their scene.</summary>
        public bool RemixCinematics { get; set; } = true;
        public BuildConfig Config => config;
        public string RemixAttackId => remixAttack?.Id;
        /// <summary>0 to 1.</summary>
        public float RemixMeter => meter / RemixAttacks.MeterMax;
        public bool IsPerforming => performance != null && performance.Running;
        private PressBuffer jumpPress, attackPress, techPress, healPress;
        private Vector2 moveInput;
        private bool jumpHeld;
        private bool attackHeld;
        private bool holdReady = true;
        private bool controlEnabled = true;
        private Vector2 velocity;
        private float stateTime;
        private float coyoteLeft;
        private float airTime;
        private float landPoseLeft;
        private float dropLeft;
        private float stepDistance;
        private bool jumpRising;
        private int airJumpsUsed;
        private bool flipping;
        private float idleTime;
        private string pose;
        private int controlReturnedFrame = -1;

        private RelicEffects relics;
        private string katanaId, outfitId;        // null: none, which gives nothing
        private float gearDamage, gearAir, gearSpeed, gearRun, gearRemix;   // what only katana and outfit give, as shares of one
        private float techRecharge = 1f;
        private int speedPerStep;
        private float slowTo = 1f, slowLeft;
        private readonly List<AttackEcho> echoes = new List<AttackEcho>();
        private AttackEcho echo;                  // records the attack in progress, or null
        private int showtimePercent, showtimeStep, underdogPercent;
        private float unhitSeconds;
        private int lastWordsPercent, spotlightPercent;
        private int stillnessPercent;
        private float calm, royalties;            // seconds without an attack; Royalties, if the combo earns them
        private bool stillnessPays;               // this combo began after a moment of calm
        private int beatsLeft;                    // Greatest Hits: beats of the encore still to come
        private float nextBeat;
        private bool spotlit;
        private float spotlightLeft;              // seconds he still stands in the light after a Move Tech
        private float aimLeft;                    // just stepped behind the boss: an attack goes at him, wherever the stick still points
        private bool wasFlying;
        private float vaultLength;
        private float flightStart;                // x where a move that comes back took off
        private float staggerBonus = 1f;          // from the combo, for everything that staggers
        private string lastRoutine;
        private MoveDefinition move;
        private float staggerScale = 1f;
        private bool critical;
        private ComboSlot moveSlot;
        private int hitIndex;
        private bool hitOpen;
        private float moveTime, moveSpeed = 1f;   // the move runs on its own clock, so it can play faster
        private bool attackQueued;
        private PressBuffer dropPress;
        private bool downHeld, dropQueued;
        private bool jumpQueued, healQueued; // pressed during a held combo, which leaves no gap of its own

        public PlayerState State { get; private set; } = PlayerState.Airborne;
        public float Facing { get; private set; } = 1f;
        public bool IsGrounded { get; private set; }
        public ComboSlot NextSlot => sequencer.Next;
        public string CurrentMoveId => State == PlayerState.Attacking ? move.id : null;
        public PlayerVitals Vitals => vitals;
        /// <summary>Option: holding attack keeps the combo going.</summary>
        public bool HoldToAttack { get; set; }
        /// <summary>True while the move in progress carries a bonus claimed from a Move Tech.</summary>
        public bool IsCharged => State == PlayerState.Attacking && staggerScale > 1f;
        /// <summary>How fast the move in progress plays. 1 is normal.</summary>
        public float AttackSpeed => State == PlayerState.Attacking ? moveSpeed : 1f;
        /// <summary>A copy, so callers cannot bypass validation.</summary>
        public ComboLoadout Loadout => loadout.Copy();
        /// <summary>Percent chance that a move deals double damage.</summary>
        public int CriticalChance { get; private set; }
        /// <summary>Percent chance that a move is repeated by an echo.</summary>
        public int EchoChance { get; private set; }
        /// <summary>Seconds without being hit that count for Showtime, and the extra damage they give in percent.</summary>
        public int ShowtimeStep => showtimeStep;
        public int ShowtimeBonus => showtimePercent * showtimeStep;
        /// <summary>Extra damage in percent that grows as his health falls.</summary>
        public float UnderdogBonus => underdogPercent <= 0 || vitals.maxHealth <= 0f ? 0f : BuildBonuses.UnderdogAt(underdogPercent, vitals.Health / vitals.maxHealth);
        /// <summary>Spotlight: extra damage in percent while he stands in the light after a Move Tech, otherwise 0.</summary>
        public int SpotlightBonus => spotlightLeft > 0f ? spotlightPercent : 0;
        /// <summary>Stillness: extra damage in percent for the combo in progress, otherwise 0.</summary>
        public int StillnessBonus => stillnessPays ? stillnessPercent : 0;
        /// <summary>True while a further bolt of the same Move Tech is announced: it is not a new use.</summary>
        public bool MoveTechGoesOn { get; private set; }
        /// <summary>What his combo and relics make of any stagger. 1 is normal.</summary>
        public float StaggerTimes => staggerBonus * (1f + relics.Stagger);
        /// <summary>0 up to 1. Tests replace them.</summary>
        public System.Func<float> CriticalRoll = () => UnityEngine.Random.value, EchoRoll = () => UnityEngine.Random.value, RoutineRoll = () => UnityEngine.Random.value;

        public IPlayerInputSource Input
        {
            get => input;
            set
            {
                if (input == value) return;
                ReleaseInput();
                input = value;
                input?.SetActive(isActiveAndEnabled);
            }
        }

        public IMoveTech MoveTech
        {
            get => moveTech;
            set
            {
                if (State == PlayerState.MoveTech) LeaveToNeutral();
                moveTech = value ?? dodge;
            }
        }

        /// <summary>Equips a Move Tech by id. An unknown id gives the Dodge.</summary>
        public void EquipMoveTech(string id) => MoveTech = id == MoveTechIds.IronGuard ? ironGuard : id == MoveTechIds.PhaseShift ? phaseShift
            : id == MoveTechIds.ShoulderRush ? shoulderRush : id == MoveTechIds.BassLeap ? bassLeap : id == MoveTechIds.Parry ? parry : id == MoveTechIds.Scurry ? scurry
            : id == MoveTechIds.ShadowGlide ? shadowGlide : id == MoveTechIds.SpotlightStep ? spotlightStep : id == MoveTechIds.StandStill ? standStill : (IMoveTech)dodge;

        Vector2 IMoveTechUser.Velocity { get => velocity; set => velocity = value; }
        Vector2 IMoveTechUser.Aim => moveInput;
        bool IMoveTechUser.FindFoe(out Vector2 way)
        {
            IFoe near = NearestFoe(body.position, out Vector2 middle);
            way = middle - (Vector2)bodyCollider.bounds.center;
            return near != null && near.CanBeReached;
        }

        // ---------- Setup ----------

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            vitals = GetComponent<PlayerVitals>();
            if (bodyCollider == null) bodyCollider = GetComponent<Collider2D>();
            moveTech = dodge;
            offHandCharges = offHand.Charges;
            vitals.ExtraDamageTaken = () =>
            {
                bool swinging = State == PlayerState.Attacking;
                ArmorHeld = swinging && relics.DamageTakenAttacking < 0f;
                return (swinging ? relics.DamageTakenAttacking : relics.DamageTakenIdle) + (IsGrounded ? 0f : relics.AirDamageTaken);
            };
            vitals.TryParry = Parry;
            vitals.TrySlip = SlipAway;
            sequencer.WasReset += Flow.End;
            sequencer.WasReset += () => stillnessPays = false;
            Flow.Changed += () => GameEvents.ComboFlowChanged?.Invoke(Flow.Volume, Flow.Tempo);
            Flow.Fired += id => GameEvents.TraitFired?.Invoke(gameObject, id);
            Flow.DiscordChanged += on => GameEvents.DiscordChanged?.Invoke(on);
            Flow.TechHastened += seconds => moveTech.TickCooldown(this, seconds);
            ConfigureBody(body);
        }

        /// <summary>A blow arrives while the blade is up: it is stopped, and whoever struck pays for it.</summary>
        private bool Parry(DamageInfo hit)
        {
            if (State != PlayerState.MoveTech || moveTech != parry || !parry.IsReady) return false;
            bool first = !parry.Succeeded;
            parry.Succeed();
            vitals.GrantSafety(parry.safeSeconds);
            if (hit.Direction.x != 0f) Face(-hit.Direction.x);
            if (first || !hit.FromStage) Play(ParryTech.SuccessClip, parry.successSeconds);
            if (hit.Source != null && hit.Source.TryGetComponent(out IStaggerable striker))
            {
                striker.Unbalance((hit.FromStage ? parry.thrownStagger : parry.bossStagger) * StaggerTimes);
                Watch(striker as IDamageable);
            }
            return true;
        }

        private void Start()
        {
            if (library == null) library = MoveLibrary.CreateStarting();
            if (animator == null) animator = GetComponentInChildren<SpriteAnimator>();
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (bodyCollider == null)
            {
                Debug.LogWarning("PlayerController needs a body collider. Use PlayerFactory.Configure.", this);
                enabled = false;
                return;
            }
            // No friction, so Funky does not stick to walls. The boss layer is excluded, so fighters pass through each other.
            bodyCollider.sharedMaterial = new PhysicsMaterial2D("Funky") { friction = 0f, bounciness = 0f };
            bodyCollider.excludeLayers |= tuning.hitMask;
            bodyCollider.layerOverridePriority = 1;

            if (!loadout.Validate(library, out string error))
            {
                Debug.LogWarning("Saved combo replaced with the default: " + error, this);
                loadout = new ComboLoadout();
            }
            ApplyBonuses();
        }

        public static void ConfigureBody(Rigidbody2D body)
        {
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f; // gravity comes from PlayerTuning
            body.linearDamping = 0f;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }

        private void OnEnable()
        {
            input?.SetActive(true);
            vitals.Damaged += OnDamaged;
            vitals.Died += OnDied;
            vitals.Refilled += OnRefilled;
            vitals.Evaded += OnEvaded;
            vitals.Staggered += OnStaggered;
        }

        private void OnDisable()
        {
            input?.SetActive(false);
            vitals.Damaged -= OnDamaged;
            vitals.Died -= OnDied;
            vitals.Refilled -= OnRefilled;
            vitals.Evaded -= OnEvaded;
            vitals.Staggered -= OnStaggered;
        }

        private void OnDestroy()
        {
            ReleaseInput();
            foreach (AttackEcho e in echoes) if (e != null) Destroy(e.gameObject);
            foreach (OffHandThrow t in thrown) if (t != null) Destroy(t.gameObject);
        }

        private void ReleaseInput()
        {
            input?.SetActive(false);
            (input as IDisposable)?.Dispose();
            input = null;
        }

        // ---------- Public requests ----------

        private float RunSpeed => tuning.runSpeed * (1f + relics.Speed + gearRun + (config == BuildConfig.Duet ? BuildConfigs.DuetSpeed : 0f)) * (slowLeft > 0f ? slowTo : 1f) * Rush;

        /// <summary>Above 1 he runs for his life, on the way from one place to the next.</summary>
        public float Rush { get; set; } = 1f;
        /// <summary>On the way from one place to the next: nothing there is a wall to hang on.</summary>
        public bool Travelling
        {
            get => travelling;
            set
            {
                travelling = value;
                if (!value) Plunging = false;
            }
        }
        private bool travelling, plunging;
        /// <summary>Free fall on a floor nobody sees: he may do everything as if he stood, but he looks like falling.</summary>
        public bool Plunging
        {
            get => plunging;
            set
            {
                if (plunging && !value && IsGrounded) landPoseLeft = tuning.landPoseTime;
                plunging = value;
            }
        }

        /// <summary>He only runs slower: jumps, attacks and Move Techs keep their timing.</summary>
        public void Slow(float share, float seconds)
        {
            slowTo = Mathf.Clamp01(share);
            slowLeft = seconds;
        }

        public bool IsSlowed => slowLeft > 0f;
        /// <summary>A relic softened the last blow because he was attacking.</summary>
        public bool ArmorHeld { get; private set; }
        /// <summary>A relic makes his hits stronger right now because he is off the ground.</summary>
        public bool HasAirPower => relics.AirDamage > 0f && !IsGrounded;

        /// <summary>Global effects of the equipped relics.</summary>
        public void ApplyRelics(in RelicEffects effects)
        {
            relics = effects;
            vitals.ApplyRelics(effects);
            ApplyBonuses();
        }

        public string KatanaId => katanaId;

        /// <summary>Puts on a katana and an outfit: what they are worth, not how they look. Null or an unknown id gives nothing.</summary>
        public void EquipGear(string katana, string outfit)
        {
            katanaId = katana;
            outfitId = outfit;
            ApplyBonuses();
        }

        /// <summary>The one place where moves, katana, outfit and set are turned into what the fight uses.</summary>
        private void ApplyBonuses()
        {
            config = BuildConfigs.Of(loadout.moveIds, out guestMove);
            var totals = new BuildTotals(loadout.moveIds, katanaId, outfitId, relics.BonusCap);
            CriticalChance = relics.NoCriticals ? 0 : totals[BonusStat.CriticalChance];
            techRecharge = 1f + totals.Share(BonusStat.TechRecharge) + (config == BuildConfig.Duet ? BuildConfigs.DuetRecharge : 0f);
            EchoChance = totals[BonusStat.Echo];
            showtimePercent = totals[BonusStat.Showtime];
            underdogPercent = totals[BonusStat.Underdog];
            lastWordsPercent = totals[BonusStat.LastWords];
            spotlightPercent = totals[BonusStat.Spotlight];
            stillnessPercent = totals[BonusStat.Stillness];
            royalties = relics.TeachersDamage > 0f && BuildBonuses.Teachers(loadout.moveIds) >= RelicEffects.TeachersNeeded ? relics.TeachersDamage : 0f;
            if (spotlightPercent <= 0) SpotlightOut();
            staggerBonus = 1f + totals.Share(BonusStat.Stagger);
            RestartShowtime();
            speedPerStep = totals[BonusStat.AttackSpeed];
            gearSpeed = totals.Share(BonusStat.StepSpeed);
            gearDamage = totals.Share(BonusStat.Damage);
            gearAir = totals.Share(BonusStat.AirDamage);
            gearRun = totals.Share(BonusStat.MoveSpeed);
            gearRemix = totals.Share(BonusStat.RemixGain);
            if (vitals == null) return;
            vitals.BossReduction = totals[BonusStat.BossDamage];
            vitals.StageReduction = totals[BonusStat.StageDamage];
            vitals.FlaskBonus = totals.Share(BonusStat.FlaskHeal);
            vitals.Poise = totals.Share(BonusStat.Poise);
            vitals.Lifesteal = totals.Share(BonusStat.Lifesteal);
        }

        /// <summary>Applies a combo if it is valid; otherwise keeps the current one.</summary>
        public bool SetLoadout(ComboLoadout next, out string error)
        {
            if (library == null) library = MoveLibrary.CreateStarting();
            if (next == null)
            {
                error = "No loadout";
                return false;
            }
            if (!next.Validate(library, out error)) return false;
            loadout = next.Copy();
            ApplyBonuses();
            sequencer.Reset();
            return true;
        }

        /// <summary>Not 0: he walks this way by himself and no button does anything. The tutorial leads him to his mark.</summary>
        public float Led { get; set; }

        /// <summary>Takes or returns control. While locked, Funky stands still, falls normally and cannot be hit.</summary>
        public void SetControlEnabled(bool enabled)
        {
            controlEnabled = enabled;
            if (enabled) controlReturnedFrame = Time.frameCount;
            holdReady = false; // a button still down from a menu or dialogue must be let go first
            pose = null;
            ClearPresses();
            if (State == PlayerState.Dead) return;
            if (!enabled)
            {
                StopAction();
                DropLateCuts();
                ClearEchoes();
                ClearThrown();
                sequencer.Reset();
                SetState(PlayerState.Locked);
            }
            else if (State == PlayerState.Locked) EnterNeutral();
            vitals.IsProtected = !enabled;
        }

        /// <summary>Plays a clip such as "victory" while control is locked. Null returns to idle.</summary>
        public void SetLockedPose(string clip) => pose = clip;

        public void Face(float direction)
        {
            if (direction != 0f) Facing = Mathf.Sign(direction);
        }

        // ---------- Input ----------

        private void Update()
        {
            if (input == null) Input = new PlayerControlsInput();
            float dt = Time.unscaledDeltaTime;
            jumpPress.Tick(dt);
            attackPress.Tick(dt);
            techPress.Tick(dt);
            healPress.Tick(dt);
            dropPress.Tick(dt);
            remixPress.Tick(dt);
            offHandPress.Tick(dt);
            swordPress.Tick(dt);

            PlayerInputFrame frame = input.Read();
            if (Led != 0f) frame = new PlayerInputFrame { Move = new Vector2(Mathf.Sign(Led), 0f) };
            if (IsPerforming)
            {
                if (frame.AttackPressed || frame.JumpPressed || frame.RemixPressed || frame.MoveTechPressed) performance.Skip();
                holdReady = false;   // the button that skipped must be let go before it holds a combo
                return;
            }
            // Mostly down: running on a stick must not drop him by accident.
            bool down = frame.Move.y <= -0.6f && -frame.Move.y >= Mathf.Abs(frame.Move.x) * 0.9f, downPressed = down && !downHeld;
            downHeld = down;
            if (!frame.AttackHeld || (frame.AttackPressed && Time.frameCount != controlReturnedFrame)) holdReady = true;
            attackHeld = controlEnabled && holdReady && HoldToAttack && frame.AttackHeld;
            if (controlEnabled)
            {
                moveInput = frame.Move;
                jumpHeld = frame.JumpHeld;
                // The button that closed the last dialogue line is also jump or attack; it must not do both.
                if (Time.frameCount == controlReturnedFrame) frame.JumpPressed = frame.AttackPressed = frame.MoveTechPressed = frame.HealPressed = frame.RemixPressed = frame.OffHandPressed = frame.SwordPressed = frame.DirectionTapped = false;
                if (downPressed) dropPress.Press(tuning.jumpBuffer);
                if (frame.JumpPressed) jumpPress.Press(tuning.jumpBuffer);
                if (frame.AttackPressed) attackPress.Press(tuning.attackBuffer);
                if (frame.MoveTechPressed || (frame.DirectionTapped && moveTech.Travels)) techPress.Press(tuning.moveTechBuffer);
                if (frame.HealPressed) healPress.Press(tuning.healBuffer);
                if (frame.RemixPressed) remixPress.Press(tuning.remixBuffer);
                if (frame.OffHandPressed) offHandPress.Press(tuning.offHandBuffer);
                if (frame.SwordPressed) swordPress.Press(tuning.swordBuffer);
            }
            if (spriteRenderer != null) spriteRenderer.flipX = Facing < 0f;
        }

        private void ClearPresses()
        {
            jumpPress.Clear();
            attackPress.Clear();
            techPress.Clear();
            healPress.Clear();
            dropPress.Clear();
            remixPress.Clear();
            offHandPress.Clear();
            swordPress.Clear();
            moveInput = Vector2.zero;
            jumpHeld = false;
        }

        // ---------- States ----------

        private void FixedUpdate()
        {
            if (performance != null && performance.Running) return;
            float dt = Time.fixedDeltaTime;
            velocity = body.linearVelocity;
            stateTime += dt;
            if (slowLeft > 0f) slowLeft -= dt;
            moveTime += dt * moveSpeed;
            RestoreDroppedPlatforms(dt);
            UpdateGround(dt);
            TickWallTimers(dt);
            TickSword(dt);
            TickShowtime(dt);
            if (aimLeft > 0f) aimLeft -= dt;
            calm = State == PlayerState.Attacking || !controlEnabled ? 0f : calm + dt;
            if (spotlit && (spotlightLeft -= dt) <= 0f) SpotlightOut();
            Flow.Tick(dt);
            TickSpecials(dt);
            foreach (AttackEcho e in echoes) e.Tick(dt);
            TickLateCuts(dt);
            moveTech.TickCooldown(this, dt * techRecharge);
            if (State != PlayerState.Attacking && State != PlayerState.MoveTech) sequencer.Tick(dt);
            AnnounceMeter();
            if (TryRemix()) return;
            if (Practicing) KeepReady();
            TickOffHand(dt);

            switch (State)
            {
                case PlayerState.Grounded:
                case PlayerState.Airborne: TickNeutral(dt); break;
                case PlayerState.OnWall: TickWall(dt); break;
                case PlayerState.Attacking: TickAttack(dt); break;
                case PlayerState.MoveTech: TickMoveTech(dt); break;
                case PlayerState.Healing: TickHealing(dt); break;
                case PlayerState.Hurt:
                    SlowDown(dt * 0.25f);
                    if (stateTime >= tuning.hurtDuration) EnterNeutral();
                    break;
                case PlayerState.Staggered:
                    SlowDown(dt * 0.25f);
                    if (stateTime >= staggeredFor) EnterNeutral();
                    break;
                default:
                    SlowDown(dt);
                    break;
            }

            vitals.IsEvading = State == PlayerState.MoveTech && moveTech.IsEvading
                || State == PlayerState.Attacking && moveTime >= move.evadeFrom && moveTime < move.evadeTo;
            vitals.DamageTaken = State == PlayerState.MoveTech ? moveTech.DamageTaken : State == PlayerState.Attacking && Flow.IsWallOfSound ? 0.5f : 1f;
            if (!(State == PlayerState.MoveTech && moveTech.HoldsAltitude) && !Flying && State != PlayerState.OnWall) ApplyGravity(dt);
            body.linearVelocity = velocity;
            Animate(dt);
            if (echo != null) echo.RecordPose();
        }

        // ---------- Showtime and echoes ----------

        private void TickShowtime(float dt)
        {
            if (!controlEnabled || State == PlayerState.Dead) return;
            unhitSeconds += dt;
            if (showtimePercent <= 0 || showtimeStep >= BuildBonuses.ShowtimeSteps) return;
            int step = Mathf.Min(BuildBonuses.ShowtimeSteps, Mathf.FloorToInt(unhitSeconds + 0.001f));
            if (step != showtimeStep) SetShowtime(step);
        }

        private void RestartShowtime()
        {
            unhitSeconds = 0f;
            SetShowtime(0);
        }

        private void SetShowtime(int step)
        {
            showtimeStep = step;
            GameEvents.ShowtimeChanged?.Invoke(step, showtimePercent > 0 ? BuildBonuses.ShowtimeSteps : 0, ShowtimeBonus);
        }

        /// <summary>A Move Tech is over: the light finds him.</summary>
        private void SpotlightOn()
        {
            if (spotlightPercent <= 0) return;
            spotlit = true;
            spotlightLeft = BuildBonuses.SpotlightSeconds;
            GameEvents.PlayerSpotlit?.Invoke(spotlightLeft, spotlightPercent);
        }

        private void SpotlightOut()
        {
            spotlightLeft = 0f;
            if (!spotlit) return;
            spotlit = false;
            GameEvents.PlayerSpotlit?.Invoke(0f, 0);
        }

        private AttackEcho FreeEcho()
        {
            foreach (AttackEcho e in echoes) if (!e.InUse) return e;
            echoes.Add(AttackEcho.Create(this));
            return echoes[echoes.Count - 1];
        }

        private void ClearEchoes()
        {
            echo = null;
            foreach (AttackEcho e in echoes) if (e != null) e.Clear();
        }

        internal void StrikeAsEcho(string moveId, HitWindow window, Vector2 center, float facing, bool isCritical, bool airborne, float power, float staggers, HashSet<IDamageable> already)
        {
            if (!vitals.IsAlive) return;
            blowPower = power;
            blowStagger = staggers;
            StrikeAt(moveId, window, center, facing, isCritical, airborne, 1f, false, already, true);
            blowPower = blowStagger = 1f;
        }

        public bool IsStanding => IsGrounded && controlEnabled;

        /// <summary>Thrown upward by the stage. Attacks and Move Techs in progress go on or win.</summary>
        public bool Launch(float speed)
        {
            if (!controlEnabled || State == PlayerState.Dead || State == PlayerState.MoveTech || State == PlayerState.Hurt || State == PlayerState.Staggered) return false;
            if (State != PlayerState.Attacking)
            {
                StopAction();
                LeaveGround();
            }
            airJumpsUsed = 0;
            flipping = true;
            jumpRising = false;
            PushBody(new Vector2(velocity.x, speed));
            if (State != PlayerState.Attacking && HasClip(AirJumpClip)) Play(AirJumpClip);
            return true;
        }

        private void TickNeutral(float dt)
        {
            SetState(IsGrounded ? PlayerState.Grounded : PlayerState.Airborne);
            if (moveInput.x != 0f) Face(moveInput.x);

            if (TryMoveTech() || TryAttack() || TryDrop() || TryWallJump() || TryJump() || TryHeal() || TryGrabWall()) return;
            TrySword();

            if (wallPush <= 0f || moveInput.x * wallSide < 0f) Run(dt);
            if (jumpRising && !jumpHeld && velocity.y > 0f)
            {
                velocity.y *= tuning.jumpCutMultiplier;
                jumpRising = false;
            }
        }

        private void Run(float dt)
        {
            float target = Mathf.Abs(moveInput.x) > 0.1f ? moveInput.x * RunSpeed : 0f;
            float rate = !IsGrounded ? tuning.airAcceleration
                : target != 0f ? tuning.groundAcceleration : tuning.groundDeceleration;
            velocity.x = Mathf.MoveTowards(velocity.x, target, rate * dt);

            if (!IsGrounded || target == 0f || plunging) return;
            stepDistance += Mathf.Abs(velocity.x) * dt;
            if (stepDistance < tuning.footstepDistance) return;
            stepDistance = 0f;
            GameEvents.Footstep?.Invoke(gameObject);
        }

        private void SlowDown(float dt)
        {
            if (IsGrounded) velocity.x = Mathf.MoveTowards(velocity.x, 0f, tuning.groundDeceleration * dt);
        }

        private bool TryJump()
        {
            if (!jumpPress.Pending) return false;
            // Down with jump also drops. The jump belongs to the drop, so it must not become a jump in the air.
            if (moveInput.y < -0.5f && (droppedPlatforms.Count > 0 && dropLeft > 0f || IsGrounded && DropThroughPlatform()))
            {
                jumpPress.Clear();
                return true;
            }
            bool inAir = !IsGrounded && coyoteLeft <= 0f;
            if (inAir && airJumpsUsed >= tuning.airJumps) return false;

            StopAction();
            jumpPress.Clear();
            if (inAir) airJumpsUsed++;
            flipping = inAir;
            velocity.y = inAir ? tuning.airJumpVelocity : tuning.jumpVelocity;
            jumpRising = true;
            LeaveGround();
            if (inAir)
            {
                if (moveInput.x != 0f) velocity.x = moveInput.x * RunSpeed; // the second jump may change direction
                if (HasClip(AirJumpClip)) Play(AirJumpClip);
                GameEvents.PlayerAirJumped?.Invoke(gameObject);
            }
            else GameEvents.PlayerJumped?.Invoke(gameObject);
            return true;
        }

        /// <summary>Pressing down falls through what he stands on, unless it is solid ground.</summary>
        private bool TryDrop()
        {
            if (!dropPress.Pending || !IsGrounded) return false;
            dropPress.Clear();
            return DropThroughPlatform();
        }

        private void LeaveGround()
        {
            coyoteLeft = 0f;
            IsGrounded = false;
            SetState(PlayerState.Airborne);
        }

        private bool TryHeal()
        {
            if (!healPress.Pending || !IsGrounded || !vitals.CanDrink) return false;
            healPress.Clear();
            SetState(PlayerState.Healing);
            Play("heal", vitals.drinkTime);
            return true;
        }

        private void TickHealing(float dt)
        {
            SlowDown(dt);
            if (TryMoveTech()) return;
            if (stateTime < vitals.drinkTime) return;
            vitals.FinishDrink();
            EnterNeutral();
        }

        private bool TryMoveTech()
        {
            if (!techPress.Pending || !moveTech.CanUse(this)) return false;
            techPress.Clear();
            StopAction();
            if (moveInput.x != 0f) Face(moveInput.x);
            SetState(PlayerState.MoveTech);
            jumpRising = false;
            moveTech.Begin(this, Facing);
            moveTech.Tick(this, Time.fixedDeltaTime);
            vitals.DamageTaken = moveTech.DamageTaken;
            Play(moveTech.Clip, moveTech.Duration);
            GameEvents.MoveTechUsed?.Invoke(gameObject, moveTech.Id);
            return true;
        }

        private void TickMoveTech(float dt)
        {
            // These two arrive at great speed. Whoever cuts the pose short must not be carried on by it.
            if (moveTech.CanCancel && (moveTech == spotlightStep || moveTech == phaseShift) && (attackPress.Pending || attackHeld || jumpPress.Pending)) velocity = Vector2.zero;
            // A held combo button does not break a guard; a fresh press does. After a Spotlight Step the combo simply goes on.
            if (moveTech.CanCancel && (attackPress.Pending || moveTech == spotlightStep && WantsAttack))
            {
                StopAction();
                TryAttack();
                return;
            }
            if (moveTech.CanCancel && TryJump()) return;
            moveTech.Tick(this, dt);
            if (moveTech == scurry && scurry.ClaimBolt()) NextBolt();
            if (moveTech == standStill) TickStandStill();
            if (moveTech == spotlightStep && spotlightStep.ClaimArrival())
            {
                FaceNearestBoss();
                aimLeft = AimSeconds;
            }
            if (moveTech.IsActive) return;
            EnterNeutral();
            if (moveTech != bassLeap || !bassLeap.ClaimLanding()) return;
            GameEvents.MoveTechStruck?.Invoke(gameObject, body.position, Facing);
            struck.Clear();
            StrikeAt(moveTech.Id, bassLeap.shock, body.position + bassLeap.shock.offset, Facing, false, false, 1f, false, struck, false);
        }

        /// <summary>Scurry goes on with another bolt: it looks and sounds like the first, but is no new use.</summary>
        private void NextBolt()
        {
            Face(scurry.Direction);
            Play(scurry.Clip, scurry.Duration);
            MoveTechGoesOn = true;
            GameEvents.MoveTechUsed?.Invoke(gameObject, scurry.Id);
            MoveTechGoesOn = false;
        }

        // ---------- Attacks ----------

        // A held button gives way to a jump or a drink; a fresh press does not.
        private bool WantsAttack => attackPress.Pending || (attackHeld && !jumpPress.Pending && !healPress.Pending);

        private bool TryAttack()
        {
            if (!WantsAttack) return false;
            attackPress.Clear();
            StartAttack();
            return true;
        }

        private void StartAttack()
        {
            attackQueued = false;
            bool refrained = Flow.Refraining;
            moveSlot = sequencer.Advance();
            if (moveSlot == ComboSlot.Opener)
            {
                bool rested = stillnessPercent > 0 && calm >= BuildBonuses.StillnessSeconds;
                stillnessPays = rested || stillnessPays && refrained;
                if (rested) GameEvents.StillnessPaid?.Invoke(gameObject);
            }
            calm = 0f;
            move = Improvise(library.Find(loadout[moveSlot]));
            staggerScale = moveTech.ClaimStagger();
            attackNumber++;
            settled = false;
            Flow.Begin(move.id, moveSlot, new FunkyNow
            {
                UnhitSeconds = unhitSeconds, HealthShare = vitals.maxHealth > 0f ? vitals.Health / vitals.maxHealth : 1f, FlasksGone = vitals.maxFlasks - vitals.Flasks
            });
            critical = !relics.NoCriticals && (Flow.SureCritical | CriticalRoll() * 100f < CriticalChance + Flow.CriticalChance + ExplosionBonus); // one roll per move, for all of its hits
            if (echo != null) echo.StopRecording();
            echo = null;
            if (EchoRoll() * 100f < EchoChance)
            {
                echo = FreeEcho();
                echo.Begin(move.id, critical);
                GameEvents.EchoBegan?.Invoke(gameObject);
            }
            if (aimLeft > 0f) FaceNearestBoss();
            else if (moveInput.x != 0f) Face(moveInput.x);
            aimLeft = 0f;
            hitIndex = 0;
            hitOpen = moveCounted = false;
            throwPose = 0f;
            jumpRising = false;
            SetState(PlayerState.Attacking);
            stateTime = moveTime = 0f;
            moveSpeed = BuildBonuses.SpeedAt(speedPerStep, moveSlot) + gearSpeed + Flow.TempoSpeed + (config == BuildConfig.PowerTrio ? BuildConfigs.TrioAttackSpeed : 0f)
                + (driveLeft > 0f ? RemixAttacks.DriveSpeed : 0f);
            Flow.SetSpeed(moveSpeed);
            guestPlays = config == BuildConfig.Featuring && MoveIds.Shown(move.id) == guestMove;
            flightStart = body.position.x;
            vaultLength = move.vaults ? VaultLength() : 0f;
            wasFlying = !IsGrounded;
            if (IsGrounded && move.leapVelocity > 0f) velocity.y = move.leapVelocity;
            else if (move.drift > 0f || move.leapsInAir) velocity.y = Mathf.Max(velocity.y, move.leapVelocity * AirLift);   // or a dance begun just above the floor would end on it
            Play(move.clip, move.Duration / moveSpeed);
            GameEvents.PlayerAttackStarted?.Invoke(gameObject, move.id, moveSlot);
        }

        /// <summary>A move with routines plays any of them or itself, but never the one it played last.</summary>
        private MoveDefinition Improvise(MoveDefinition known)
        {
            if (known.routines == null || known.routines.Count == 0) return known;
            int count = known.routines.Count + 1, last = lastRoutine == null ? -1 : lastRoutine == known.id ? 0 : known.routines.IndexOf(lastRoutine) + 1;
            if (last == 0 && lastRoutine != known.id) last = -1;
            int pick = Mathf.Min(count - 1, Mathf.FloorToInt(RoutineRoll() * (last < 0 ? count : count - 1)));
            if (last >= 0 && pick >= last) pick++;
            pick = Mathf.Min(pick, count - 1);
            MoveDefinition next = pick == 0 ? known : library.Find(known.routines[pick - 1]) ?? known;
            lastRoutine = next.id;
            return next;
        }

        private void TickAttack(float dt)
        {
            if (TryMoveTech()) return;

            // One press during a move is remembered until it can chain. Mashing past the Closer
            // only restarts the combo through the short normal buffer.
            if (attackPress.Pending && moveSlot != ComboSlot.Closer)
            {
                attackPress.Clear();
                attackQueued = true;
            }
            // Down pressed during a swing drops him once it can be cancelled, if he still holds it.
            dropQueued = (dropQueued || dropPress.Pending) && downHeld;

            if (attackHeld)
            {
                jumpQueued |= jumpPress.Pending;
                healQueued |= healPress.Pending;
            }

            MoveInAttack(dt);
            SettleLateCut();
            ResolveHits();
            if (State != PlayerState.Attacking) return; // a target's reaction ended this attack

            if (moveTime >= move.CancelTime)
            {
                if (dropQueued && !attackQueued && IsGrounded && DropThroughPlatform()) return;
                if (jumpQueued) jumpPress.Press(tuning.jumpBuffer);
                if (TryJump()) return;
                if (healQueued && !vitals.CanDrink) healQueued = false;
                if (healQueued && IsGrounded)
                {
                    StopAction();
                    healPress.Press(tuning.healBuffer);
                    TryHeal();
                    return;
                }
                if (attackQueued || WantsAttack)
                {
                    attackPress.Clear();
                    StartAttack();
                    return;
                }
            }
            if (moveTime >= move.Duration) LeaveToNeutral();
        }

        private void MoveInAttack(float dt)
        {
            if (move.turnTime > 0f && moveTime >= move.turnTime && moveTime - dt * moveSpeed < move.turnTime) FaceNearestBoss();
            if (move.diveSpeed > 0f && !IsGrounded && moveTime >= move.diveTime) velocity.y = -move.diveSpeed * Mathf.Max(1f, moveSpeed);   // or a quick combo would strike before he is down
            if (Flying)
            {
                // Lifts off a little, then flat as a record. Coming back he stops where he took off, even after meeting a wall.
                velocity.y = !wasFlying && !move.darts && moveTime < FlightLiftSeconds ? FlightLift : 0f;
                float all = FlightSeconds, half = move.returns ? all * 0.5f : all, speed = move.forwardDistance / half * moveSpeed;
                if (moveTime < half) velocity.x = Facing * speed;
                else
                {
                    float back = flightStart - body.position.x;
                    velocity.x = Mathf.Sign(back) * Mathf.Min(speed, Mathf.Abs(back) / dt);
                }
                return;
            }
            if (move.drift > 0f)
            {
                // He floats. Without the stick the dance goes slowly forward, up to the boss.
                float lead = Mathf.Abs(moveInput.x) > 0.1f ? moveInput.x * move.drift : BossAhead() ? 0f : Facing * move.forwardDistance / move.Duration * moveSpeed;
                velocity.x = Mathf.MoveTowards(velocity.x, lead, tuning.airAcceleration * dt);
                velocity.y = Mathf.Max(velocity.y, -DriftFall);
                return;
            }
            if (!IsGrounded && move.leapVelocity <= 0f)
            {
                float target = moveInput.x * RunSpeed;
                velocity.x = Mathf.MoveTowards(velocity.x, target, tuning.airAcceleration * dt);
                return;
            }

            float window = move.travelSeconds > 0f ? move.travelSeconds : move.startup + move.active;
            bool driving = !move.darts && moveTime >= move.travelFrom && moveTime < move.travelFrom + window && (move.vaults || move.forwardDistance < 0f || !BossAhead());
            velocity.x = driving ? Facing * (move.vaults ? vaultLength : move.forwardDistance) / window * moveSpeed : 0f;
        }

        private const float AimSeconds = 0.35f;
        private const float DriftFall = 0.6f, AirLift = 0.75f;
        private const float FlightLift = 7f, FlightLiftSeconds = 0.09f;
        private bool Flying => State == PlayerState.Attacking && move.flies && moveTime < FlightSeconds;
        private float FlightSeconds => move.darts ? move.travelSeconds : move.startup + move.active;

        private bool BossAhead()
        {
            var filter = Filter(tuning.hitMask, true);
            int count = bodyCollider.Cast(new Vector2(Facing, 0f), filter, castHits, tuning.attackStopDistance);
            // A word in the air, a moth or a bell is no reason to stop.
            for (int i = 0; i < count; i++) if (IsFoe(castHits[i].collider)) return true;
            return false;
        }

        /// <summary>The boss himself, not something he threw or something of his that can be struck.</summary>
        private static bool IsFoe(Component part) => part.GetComponentInParent<IFoe>() != null;

        private const float FoeSearchWidth = 24f, FoeSearchHeight = 12f;

        private void FaceNearestBoss() => Face(NearestBoss());

        /// <summary>How far away the nearest boss stands, with a sign for the side. 0 if there is none.</summary>
        private float NearestBoss()
        {
            Physics2D.OverlapBox(body.position, new Vector2(FoeSearchWidth, FoeSearchHeight), 0f, Filter(tuning.hitMask, true), overlaps);
            float nearest = float.MaxValue, side = 0f;
            foreach (Collider2D foe in overlaps)
            {
                float away = foe.bounds.center.x - body.position.x;
                if (Mathf.Abs(away) >= nearest || !IsFoe(foe)) continue;
                nearest = Mathf.Abs(away);
                side = away;
            }
            return side;
        }

        private const float LandsBehind = 1.8f, LongestVault = 6.5f;

        /// <summary>A vault comes down right behind the boss, however close he stood. With nobody in front it keeps its own length.</summary>
        private float VaultLength()
        {
            float ahead = NearestBoss() * Facing;
            return ahead > 0f && ahead + LandsBehind <= LongestVault ? ahead + LandsBehind : move.forwardDistance;
        }

        private void ResolveHits()
        {
            while (hitIndex < move.hits.Count)
            {
                HitWindow window = move.hits[hitIndex];
                if (moveTime < window.time) return;

                bool late = settled && window.madeAt > 0f, airborne = late ? settledAirborne : !IsGrounded;
                float facing = late ? settledFacing : Facing;
                Vector2 center = late ? settledAt : body.position + new Vector2(window.offset.x * facing, window.offset.y);
                if (!hitOpen)
                {
                    hitOpen = true;
                    struck.Clear();
                    if (hitIndex == 0 && Flow.CostsHealth) vitals.Spend(ComboRules.BurnoutCost);
                    GameEvents.AttackActive?.Invoke(gameObject, move.id, center, facing);
                }
                FoeNow(out bool dazed, out float foeStagger, out float foeHealth);
                blowPower = PowerNow(airborne, dazed, foeHealth);
                blowStagger = Flow.StaggerTimes(foeStagger);
                if (echo != null) echo.RecordBlow(hitIndex, window, center, facing, airborne, blowPower * (1f + ComboBonus), blowStagger);
                StrikeAt(move.id, window, center, facing, critical, airborne, staggerScale, IsCharged, struck, false);
                blowPower = blowStagger = 1f;
                if (State != PlayerState.Attacking) return;
                if (moveTime < window.time + window.duration) return;
                hitIndex++;
                hitOpen = false;
            }
        }

        /// <summary>What a blow has to know about the boss he fights.</summary>
        private void FoeNow(out bool dazed, out float stagger, out float health)
        {
            dazed = foe is IStaggerable s && s.IsStaggered;
            stagger = foe is IFoe f && !dazed ? f.StaggerShare : 0f;
            health = foe is BossController boss && boss != null && boss.definition != null && boss.definition.maxHealth > 0f ? boss.Health / boss.definition.maxHealth : 1f;
        }

        /// <param name="repeated">An echo strikes: whatever Funky is doing meanwhile goes on.</param>
        private void StrikeAt(string attackId, HitWindow window, Vector2 center, float facing, bool isCritical, bool airborne, float staggerTimes, bool charged,
            HashSet<IDamageable> already, bool repeated)
        {
            PlayerState before = State;
            LateCut cut = striking;
            bool own = !repeated && cut == null && State == PlayerState.Attacking;   // not an echo, not the landing of a Move Tech, not a cut he has left behind
            Physics2D.OverlapBox(center, window.size, 0f, Filter(tuning.hitMask, true), overlaps);
            foreach (Collider2D target in overlaps)
            {
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                if (damageable == null || damageable.Team == Team.Player || !damageable.IsAlive || !already.Add(damageable)) continue;

                var hit = new DamageInfo
                {
                    AttackId = attackId,
                    Team = Team.Player,
                    Amount = window.damage * (isCritical ? BuildBonuses.CriticalMultiplier : 1f) * (1f + DamageBonus + (airborne ? AirBonus : 0f) + (own ? ComboBonus : 0f)) * blowPower,
                    Airborne = airborne,
                    Critical = isCritical,
                    Charged = charged,
                    Echo = repeated,
                    OnStaggered = damageable is IStaggerable dazed && dazed.IsStaggered,
                    Stagger = window.stagger * staggerTimes * StaggerTimes * blowStagger,
                    StaggerTimes = StaggerTimes,
                    Point = target.ClosestPoint(center),
                    Direction = new Vector2(facing, 0f),
                    Knockback = window.knockback,
                    Hitstop = window.hitstop * (repeated ? 0.5f : 1f),
                    Heavy = window.heavy && !repeated,
                    Source = gameObject
                };
                bool isFoe = damageable is IFoe;
                bool committed = damageable is IFoe reader && reader.IsCommitted;
                if (own && isFoe) hit.Amount += Flow.ClaimAnswer();
                else if (cut != null && isFoe)
                {
                    hit.Amount += cut.Answer;
                    cut.Answer = 0f;
                }
                HitOutcome outcome = damageable.ReceiveHit(hit);
                if (isFoe) Watch(damageable);
                if (own && isFoe && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) Landed(hit.Amount, committed);
                if (cut != null && isFoe && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) LandedLate(cut, hit.Amount, committed);
                if (outcome == HitOutcome.Hit)
                {
                    if (!IsPractice(damageable)) vitals.EarnFlask(hit.Amount);
                    if (relics.Poison > 0f && damageable is IPoisonable victim) victim.Poison(hit.Amount * relics.Poison, relics.PoisonSeconds);
                }
                if (outcome != HitOutcome.Ignored)
                    GameEvents.HitResolved?.Invoke(hit, outcome, ((Component)damageable).gameObject);
                if (State != before) return;
            }
        }

        /// <summary>Everything that makes all his blows stronger, 0.05 is 5%.</summary>
        private float DamageBonus => relics.Damage + gearDamage + royalties + (ShowtimeBonus + UnderdogBonus + SpotlightBonus) * 0.01f + (costumeLeft > 0f ? RemixAttacks.CostumeDamage : 0f)
            + (config == BuildConfig.SoloAct ? BuildConfigs.SoloActDamage : config == BuildConfig.Supergroup ? BuildConfigs.SupergroupDamage : 0f);

        /// <summary>For everything he does off the ground.</summary>
        private float AirBonus => relics.AirDamage + gearAir;
        /// <summary>Extra critical chance in percent after Funky Explosion, otherwise 0. A relic that switches criticals off wins.</summary>
        public int ExplosionBonus => explosionLeft > 0f && !relics.NoCriticals ? RemixAttacks.ExplosionCritical : 0;

        /// <summary>For the blows of the guest move itself, and for an echo of them.</summary>
        private float GuestBonus => guestPlays ? BuildConfigs.GuestDamage : 0f;

        /// <summary>Famous Last Words: for every blow of the Closer.</summary>
        private float LastWordsBonus => moveSlot == ComboSlot.Closer ? lastWordsPercent * 0.01f : 0f;

        /// <summary>What the move in progress adds to its own blows, to their echoes and to a cut it leaves behind.</summary>
        private float ComboBonus => Flow.VolumeDamage + GuestBonus + LastWordsBonus + StillnessBonus * 0.01f;

        private float PowerNow(bool airborne, bool dazed, float foeHealth)
        {
            Flow.TechRecharging = moveTech.Ready < 1f;
            return Flow.DamageTimes(airborne, dazed, foeHealth);
        }

        /// <summary>Moves him along with everything around him, in the middle of whatever he is doing.</summary>
        public void Carry(Vector2 by)
        {
            body.position += by;
            transform.position += (Vector3)by;
            flightStart += by.x;
            settledAt += by;
            ForgetLateCuts();
            foreach (AttackEcho e in echoes) if (e != null) e.Clear();
            echo = null;
            TakeBackThrown();
        }

        private void Landed(float damage, bool committed)
        {
            Flow.Land(damage, committed);
            if (Flow.Refraining && sequencer.Next != ComboSlot.Opener)
            {
                sequencer.Repeat(ComboSlot.Opener);
                GameEvents.ComboRefrained?.Invoke(gameObject);
            }
            GainMeter(damage);
            CountMove();
        }

        private void GainMeter(float damage) => AddMeter(damage / RemixAttacks.DamagePerPoint * Mathf.Max(0f, 1f + relics.RemixGain + gearRemix + (config == BuildConfig.Supergroup ? BuildConfigs.SupergroupMeter : 0f)));

        /// <summary>Keeps an eye on the boss he fights, to notice when he is staggered.</summary>
        private void Watch(IDamageable target)
        {
            if (!(target is IFoe) || foe == target) return;
            foe = target;
            foeWasStaggered = false;
            if (beatsLeft > 0) ExpectBeats(beatsLeft);
        }

        // ---------- Remix Attack ----------

        /// <summary>He stands at the practice dummy: the Remix Meter is always full and throwing costs no charge.</summary>
        public bool Practicing { get; set; }

        private void KeepReady()
        {
            FillRemixMeter();
            if (offHandCharges < offHand.Charges) FillOffHand();
        }

        private static bool IsPractice(IDamageable target) => target is IFoe foe && foe.IsPractice;

        /// <summary>Null or an unknown id leaves him without one.</summary>
        public void EquipRemixAttack(string id)
        {
            remixAttack = RemixAttacks.Find(id);
            ShowMeter();
        }

        private float meterLost, meterLostAt = -1f;   // what blows took in this step

        /// <summary>A full meter is locked: only his Remix Attack empties it. If the last point and a blow come in the same step, the point wins.</summary>
        private void AddMeter(float points)
        {
            if (remixAttack == null || points == 0f || MeterFull) return;
            bool sameStep = meterLostAt == Time.fixedTime;
            float next = Mathf.Max(0f, meter + points);
            if (points > 0f && next + (sameStep ? meterLost : 0f) >= RemixAttacks.MeterMax - MeterSlack) next = RemixAttacks.MeterMax;
            if (points < 0f)
            {
                meterLost = (sameStep ? meterLost : 0f) + meter - next;
                meterLostAt = Time.fixedTime;
            }
            if (next == meter) return;
            meter = next;
            ShowMeter();
        }

        private const float MeterSlack = 0.01f;   // sums of small shares may miss the last point by a hair
        private bool MeterFull => meter >= RemixAttacks.MeterMax;

        /// <summary>For tests, rewards and the tutorial. Adds this share of a full meter.</summary>
        public void FillRemixMeter(float share = 1f) => AddMeter(RemixAttacks.MeterMax * share);

        private void ShowMeter() => GameEvents.RemixMeterChanged?.Invoke(RemixMeter, remixAttack != null);

        private void TickSpecials(float dt)
        {
            bool gone = foe == null || foe as UnityEngine.Object == null;
            // What a Remix Attack lends him does not run out while nobody can be hurt.
            bool idle = !controlEnabled || !gone && foe.IsAlive && foe is IFoe away && !away.CanBeReached;
            if (driveLeft > 0f && !idle) driveLeft -= dt;
            if (costumeLeft > 0f && !idle) costumeLeft -= dt;
            if (explosionLeft > 0f && !idle) explosionLeft -= dt;
            bool staggered = !gone && foe is IStaggerable s && s.IsStaggered;
            if (staggered && !foeWasStaggered && !IsPractice(foe))
                for (int i = 0; i < relics.FlasksOnStagger; i++) vitals.RefillFlask();
            foeWasStaggered = staggered;
            if (feathersOwed > 0 && controlEnabled && !gone && foe is IFoe back && foe.IsAlive && back.CanBeReached) LetFeathersLoose((Component)foe);

            if (beatsLeft > 0) TickEncore(gone, dt);
            if (screamIn <= 0f || !gone && foe is IFoe hidden && foe.IsAlive && !hidden.CanBeReached) return;   // it waits while he is out of reach
            screamIn -= dt;
            if (screamIn <= 0f && !gone && foe.IsAlive && vitals.IsAlive) RemixBlow(foe, screamDamage, 0f, true);
        }

        private void ExpectBeats(int beats)
        {
            beatsLeft = beats;
            if (foe as UnityEngine.Object != null && foe is IFoe told) told.ExpectBeats(beats);
        }

        /// <summary>Greatest Hits goes on by itself: one beat after another, each in the style of one rival. It waits while he is out of reach.</summary>
        private void TickEncore(bool gone, float dt)
        {
            if (gone || !foe.IsAlive || !vitals.IsAlive) { ExpectBeats(0); return; }
            if (foe is IFoe hidden && !hidden.CanBeReached) return;
            nextBeat -= dt;
            if (nextBeat > 0f) return;
            nextBeat = RemixAttacks.HitEvery;
            string style = BossIds.Standard[BossIds.Standard.Length - beatsLeft];
            ExpectBeats(beatsLeft - 1);
            GameEvents.EncoreBeat?.Invoke(gameObject, style, (Vector2)((Component)foe).transform.position + new Vector2(0f, 1.2f));
            RemixBlow(foe, RemixAttacks.HitDamage * RemixTimes, 0f, true, true);
        }

        private bool TryRemix()
        {
            if (!remixPress.Pending) return false;
            if (remixAttack == null) { remixPress.Clear(); return false; }
            if (State != PlayerState.Grounded && State != PlayerState.Airborne && State != PlayerState.Attacking && State != PlayerState.OnWall) return false;
            remixPress.Clear();
            IDamageable target = MeterFull ? RemixTarget() : null;
            if (target == null)
            {
                GameEvents.RemixAttackDenied?.Invoke(gameObject);
                return false;
            }
            StopAction();
            sequencer.Reset();
            ClearPresses();
            EnterNeutral();
            meterLostAt = -1f;
            meter = 0f;
            readyOwed = true;
            ShowMeter();
            lostLately = vitals.LostLately(RemixAttacks.DiarySeconds);   // before the scene takes its time
            Watch(target);
            Face(((Component)target).transform.position.x - body.position.x);
            RemixAttack played = remixAttack;
            bool cinematic = RemixCinematics;
            float damage = RemixDamage(played), shown = target is IFoe one ? one.RemixLoss(damage) : damage;
            ShowStage stage = SetStage(target);
            if (performance == null) performance = gameObject.AddComponent<RemixPerformance>();
            vitals.GrantSafety(0.6f);   // the world may take one more step before it stands still
            GameEvents.RemixAttackStarted?.Invoke(gameObject, played.Id, cinematic ? RemixPerformance.CinematicImpact : RemixPerformance.ShortImpact, cinematic);
            performance.Begin(cinematic, RemixShows.Find(played.Id), stage, spriteRenderer, animator, () => GameEvents.RemixAttackImpact?.Invoke(gameObject, played.Id),
                (share, at) => GameEvents.RemixShowHit?.Invoke(((Component)target).gameObject, Mathf.Floor(shown * share), at), () => LandRemix(played, target, damage, stage));
            return true;
        }

        private float lostLately;
        private static readonly Vector2 RemixReach = new Vector2(80f, 60f);

        /// <summary>The boss of this fight if he can be hurt right now. Distance does not matter.</summary>
        private IDamageable RemixTarget()
        {
            Physics2D.OverlapBox(body.position, RemixReach, 0f, Filter(tuning.hitMask, true), overlaps);
            foreach (Collider2D c in overlaps)
            {
                IDamageable found = c.GetComponentInParent<IDamageable>();
                if (found is IFoe reader && found.IsAlive && reader.CanBeRemixed) return found;
            }
            return null;
        }

        /// <summary>Everything the first blow is worth. Nothing changes it while the world stands still.</summary>
        private float RemixDamage(RemixAttack played)
        {
            float damage = RemixAttacks.Damage * RemixTimes;
            return played.Id != RemixAttacks.GarbageDayId ? damage : damage * (1f + RemixAttacks.GarbageDay * BuildBonuses.UnderdogAt(1, vitals.maxHealth > 0f ? vitals.Health / vitals.maxHealth : 1f));
        }

        private void LandRemix(RemixAttack played, IDamageable target, float damage, in ShowStage stage)
        {
            TakePlace(stage.Home);
            TakeSwordFromPicture();
            Face(stage.Way);
            GameEvents.RemixAttackEnded?.Invoke(gameObject, played.Id);
            vitals.GrantSafety(AfterShowSafety);
            if (target as UnityEngine.Object == null || !target.IsAlive) return;
            float stagger = RemixAttacks.Stagger;
            switch (played.Id)
            {
                case RemixAttacks.DearDiary: vitals.Heal(lostLately * RemixAttacks.DiaryShare); break;
                case RemixAttacks.LastWord: stagger = RemixAttacks.LastWordStagger; break;
                case RemixAttacks.GuestList: Flow.StoreVolume(RemixAttacks.GuestListVolume); break;
                case RemixAttacks.MidnightConvertible:
                    driveLeft = RemixAttacks.DriveSeconds;
                    for (int i = 0; i < 4; i++) moveTech.TickCooldown(this, 60f);   // every charge is back
                    break;
                case RemixAttacks.GreatestHits:
                    ExpectBeats(BossIds.Standard.Length);
                    nextBeat = RemixAttacks.HitDelay;
                    break;
                case RemixAttacks.Unplugged:
                    Flow.MarkDiscord();
                    screamIn = RemixAttacks.ScreamDelay;
                    screamDamage = damage * RemixAttacks.ScreamShare;
                    break;
            }
            HitOutcome outcome = RemixBlow(target, damage, stagger * StaggerTimes, false);
            if (outcome == HitOutcome.Hit && played.Id == RemixAttacks.HellOfASolo && target is IPoisonable victim) victim.Poison(RemixAttacks.BurnDamage * RemixTimes, RemixAttacks.BurnSeconds);
            if (played.Id == RemixAttacks.CostumeChange) costumeLeft = RemixAttacks.CostumeSeconds;
            if (played.Id == RemixAttacks.FunkyExplosion) explosionLeft = RemixAttacks.ExplosionSeconds;
            if (played.Id != RemixAttacks.DearDiary) return;
            feathersOwed = RemixAttacks.Feathers;
            if (target is IFoe back && target.IsAlive && back.CanBeReached) LetFeathersLoose((Component)target);   // otherwise they come out when he can be reached again
        }

        /// <summary>What relics and outfit make of everything a Remix Attack does.</summary>
        private float RemixTimes => Mathf.Max(0f, 1f + relics.RemixDamage + relics.Damage + gearDamage);

        private HitOutcome RemixBlow(IDamageable target, float damage, float stagger, bool echoed, bool beat = false)
        {
            Vector2 at = (Vector2)((Component)target).transform.position + new Vector2(0f, 1.2f);
            var hit = new DamageInfo
            {
                AttackId = remixAttack != null ? remixAttack.Id : "special", Team = Team.Player, Amount = damage, Stagger = stagger, StaggerTimes = StaggerTimes, Point = at,
                Direction = new Vector2(Facing, 0f), Knockback = beat ? 0f : 4f, Hitstop = beat ? 0.02f : 0.1f, Heavy = !beat, Remix = true, Echo = echoed,
                OnStaggered = target is IStaggerable dazed && dazed.IsStaggered, Source = gameObject
            };
            HitOutcome outcome = target.ReceiveHit(hit);
            if (outcome != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, outcome, ((Component)target).gameObject);
            return outcome;
        }

        // ---------- Transitions ----------

        /// <summary>Ends whatever Funky is doing without choosing the next state.</summary>
        private void StopAction()
        {
            attackQueued = jumpQueued = healQueued = dropQueued = false;
            EndSwordPose();
            bool leftACut = State == PlayerState.Attacking && DetachLateCut();   // it takes the echo along
            if (echo != null) echo.StopRecording();
            echo = null;
            if (State == PlayerState.Attacking)
            {
                // An attack cancelled before its first swing does not count as a combo step.
                if (!leftACut && hitIndex == 0 && !hitOpen)
                {
                    sequencer.Repeat(moveSlot);
                    Flow.TakeBack();
                }
                sequencer.OpenWindow(moveSlot == ComboSlot.Closer && sequencer.Next == ComboSlot.Opener ? 0f : WindowAfter(move));
            }
            else if (State == PlayerState.MoveTech)
            {
                moveTech.Cancel();
                vitals.IsEvading = false;
                vitals.DamageTaken = 1f;
            }
        }

        // The Closer has no window of its own, so a cancelled one keeps the previous move's allowance.
        private float WindowAfter(MoveDefinition ended)
        {
            if (moveSlot != ComboSlot.Closer) return ended.comboContinueWindow;
            MoveDefinition previous = library.Find(loadout[ComboSlot.Solo]);
            return previous != null ? previous.comboContinueWindow : 0f;
        }

        private void LeaveToNeutral()
        {
            StopAction();
            EnterNeutral();
        }

        private void EnterNeutral() => SetState(!controlEnabled ? PlayerState.Locked : IsGrounded ? PlayerState.Grounded : PlayerState.Airborne);

        private void SetState(PlayerState next)
        {
            if (State == next) return;
            if (State == PlayerState.MoveTech && next != PlayerState.Dead && next != PlayerState.Locked) SpotlightOn();
            State = next;
            stateTime = 0f;
            homeIn = 0f;
            EndSwordPose();
        }

        private void OnDamaged(DamageInfo hit)
        {
            float dazed = State == PlayerState.Staggered ? staggeredFor - stateTime : 0f;
            StopAction();
            DropLateCuts();
            sequencer.Reset();
            ClearPresses();
            jumpRising = false;
            SetState(PlayerState.Hurt);
            stateTime = 0f;
            RestartShowtime();
            AddMeter(-hit.Amount * RemixAttacks.LostPerDamage);
            float away = hit.Direction.x != 0f ? Mathf.Sign(hit.Direction.x) : -Facing;
            PushBody(new Vector2(away * hit.Knockback * tuning.knockbackSpeed, hit.Knockback > 0f ? tuning.hurtLift : 0f));
            Play("hurt", tuning.hurtDuration);
            if (dazed <= tuning.hurtDuration) return;
            // A blow does not help him back on his feet.
            staggeredFor = dazed;
            SetState(PlayerState.Staggered);
            Play(HasClip(DizzyClip) ? DizzyClip : "hurt", dazed);
        }

        private void OnEvaded(DamageInfo hit)
        {
            if (State == PlayerState.Attacking) Flow.Evade();
        }

        /// <summary>He lost his balance. Comes right after OnDamaged.</summary>
        private void OnStaggered(float seconds)
        {
            staggeredFor = seconds;
            SetState(PlayerState.Staggered);
            stateTime = 0f;
            Play(HasClip(DizzyClip) ? DizzyClip : "hurt", seconds);
            GameEvents.PlayerStaggered?.Invoke(gameObject, seconds);
        }

        private const string DizzyClip = "dizzy";

        private void OnDied()
        {
            StopAction();
            DropLateCuts();
            sequencer.Reset();
            ClearPresses();
            jumpRising = false;
            SetState(PlayerState.Dead);
            PushBody(new Vector2(0f, body.linearVelocity.y));
            Play("death");
        }

        private void OnRefilled()
        {
            RestartShowtime();
            DropLateCuts();
            ClearEchoes();
            Flow.Clear();
            meterLostAt = -1f;
            meter = driveLeft = screamIn = costumeLeft = explosionLeft = aimLeft = 0f;
            calm = 0f;
            ExpectBeats(0);
            stillnessPays = false;
            SpotlightOut();
            foe = null;
            ShowMeter();
            ClearThrown();
            feathersOwed = 0;
            FillOffHand();
            if (State == PlayerState.Dead)
            {
                SwordOut = false;
                EnterNeutral();
            }
            vitals.IsProtected = !controlEnabled;
        }

        // Hits arrive outside or inside our own step, so both copies of the velocity are written.
        private void PushBody(Vector2 next)
        {
            velocity = next;
            body.linearVelocity = next;
        }

        // ---------- Physics ----------

        private void ApplyGravity(float dt)
        {
            float gravity = tuning.gravity * (velocity.y < 0f && !IsGrounded ? tuning.fallGravityMultiplier : 1f);
            if (State == PlayerState.Attacking && velocity.y < 0f) gravity *= move.fallGravity;
            velocity.y = Mathf.Max(velocity.y - gravity * dt, -tuning.maxFallSpeed);
        }

        private void UpdateGround(float dt)
        {
            bool was = IsGrounded;
            FindSupports();
            IsGrounded = supports.Count > 0 && velocity.y <= 0.1f;
            if (IsGrounded)
            {
                if (!was && airTime > 0.1f)
                {
                    landPoseLeft = tuning.landPoseTime;
                    GameEvents.PlayerLanded?.Invoke(gameObject);
                }
                airTime = 0f;
                airJumpsUsed = 0;
                flipping = false;
                coyoteLeft = tuning.coyoteTime;
                jumpRising = false;
            }
            else
            {
                airTime += dt;
                coyoteLeft -= dt;
            }
        }

        // The probe starts just above the feet and ignores anything it starts inside,
        // so a one-way platform passing through Funky's body is never mistaken for ground.
        private void FindSupports()
        {
            supports.Clear();
            Bounds bounds = bodyCollider.bounds;
            var origin = new Vector2(bounds.center.x, bounds.min.y + GroundProbeInset + 0.01f);
            var size = new Vector2(bounds.size.x * 0.9f, 0.02f);
            int count = Physics2D.BoxCast(origin, size, 0f, Vector2.down, Filter(tuning.groundMask, false), castHits, GroundProbeInset + GroundProbeReach);
            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = castHits[i];
                if (hit.distance > 0f && hit.normal.y > 0.5f && !droppedPlatforms.Contains(hit.collider)) supports.Add(hit.collider);
            }
        }

        private bool DropThroughPlatform()
        {
            foreach (Collider2D support in supports)
                if ((tuning.oneWayMask & (1 << support.gameObject.layer)) == 0) return false;
            if (supports.Count == 0) return false;

            StopAction();
            foreach (Collider2D support in supports)
            {
                Physics2D.IgnoreCollision(bodyCollider, support, true);
                droppedPlatforms.Add(support);
            }
            dropLeft = tuning.dropThroughTime;
            velocity.y = -2f;
            LeaveGround();
            return true;
        }

        private void RestoreDroppedPlatforms(float dt)
        {
            if (droppedPlatforms.Count == 0) return;
            dropLeft -= dt;
            if (dropLeft > 0f) return;
            for (int i = droppedPlatforms.Count - 1; i >= 0; i--)
            {
                Collider2D platform = droppedPlatforms[i];
                if (platform != null)
                {
                    if (platform.isActiveAndEnabled && bodyCollider.Distance(platform).isOverlapped) continue;
                    Physics2D.IgnoreCollision(bodyCollider, platform, false);
                }
                droppedPlatforms.RemoveAt(i);
            }
        }

        public float ClearDistance(Vector2 direction, float maxDistance)
        {
            const float skin = 0.02f;
            int count = bodyCollider.Cast(direction, Filter(tuning.wallMask, false), castHits, maxDistance + skin);
            float clear = maxDistance;
            for (int i = 0; i < count; i++)
                if (Vector2.Dot(castHits[i].normal, direction) < -0.5f)
                    clear = Mathf.Min(clear, Mathf.Max(0f, castHits[i].distance - skin));
            return clear;
        }

        private static ContactFilter2D Filter(LayerMask mask, bool triggers)
        {
            var filter = new ContactFilter2D { useTriggers = triggers };
            filter.SetLayerMask(mask);
            return filter;
        }

        // ---------- Animation ----------

        private const string AirJumpClip = "air_jump";
        private bool HasClip(string clip) => animator != null && animator.set != null && animator.set.Find(clip) != null;

        private void Play(string clip, float duration = 0f)
        {
            string look = Look(clip);
            if (animator != null) animator.Play(look, duration, true);
            FollowClip(clip, look, duration);
        }

        private void Animate(float dt)
        {
            if (landPoseLeft > 0f) landPoseLeft -= dt;
            if (animator == null) return;
            if (throwPose > 0f && (State == PlayerState.Grounded || State == PlayerState.Airborne)) return;
            switch (State)
            {
                case PlayerState.Grounded:
                    if (KeepsSwordPose()) break;
                    if (plunging) animator.Play(Look("fall"));
                    else if (Mathf.Abs(velocity.x) > 0.5f && moveInput.x != 0f) animator.Play(Look("run"));
                    else if (landPoseLeft > 0f) animator.Play(Look("land"));
                    else Idle(dt);
                    break;
                case PlayerState.Airborne:
                    if (flipping && (Shows(AirJumpClip) || animator.Current == WallJumpClip) && !animator.Finished) break;
                    flipping = false;
                    animator.Play(Look(velocity.y > 0f ? "jump" : "fall"));
                    break;
                case PlayerState.OnWall: AnimateWall(); break;
                case PlayerState.Locked:
                    if (KeepsSwordPose()) break;
                    if (!IsGrounded || plunging) animator.Play(Look("fall"));
                    else if (string.IsNullOrEmpty(pose)) animator.Play(Look("idle"));
                    else if (SwordOut && Look(pose) == pose) PutAway();   // first the blade goes home, then he poses
                    else animator.Play(Look(pose));
                    break;
            }
        }

        // Left alone for a while, Funky gets restless.
        private void Idle(float dt)
        {
            if (Shows("idle")) idleTime += dt;
            else if (!Shows("idle_fidget") || animator.Finished) idleTime = 0f;
            else return;
            // With the blade out he only fidgets if there is a clip for it, or the sword would jump into the sheath.
            bool fidgets = idleTime >= tuning.fidgetAfter && (!SwordOut || Look("idle_fidget") != "idle_fidget");
            animator.Play(Look(fidgets ? "idle_fidget" : "idle"));
        }

        private void OnDrawGizmosSelected()
        {
            if (State != PlayerState.Attacking || move == null || hitIndex >= move.hits.Count) return;
            HitWindow window = move.hits[hitIndex];
            Gizmos.color = hitOpen ? Color.red : Color.yellow;
            Gizmos.DrawWireCube(transform.position + new Vector3(window.offset.x * Facing, window.offset.y), window.size);
        }
    }
}

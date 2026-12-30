using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Electro Pop Flamingo, in five acts. She puts Funky in the spotlight, and she is never alone: a thin outline of light is where
    /// something will happen, a filled one is where it happens.
    /// 1: opening number. 2: the dance floor, where the light is the only safe place. 3: her holograms. 4: searchlights.
    /// 5: encore. See Docs/Production/19-electro-pop-flamingo.md.
    /// </summary>
    public class ElectroPopFlamingoBoss : StagedBoss
    {
        public const string SpotlightStep = "spotlight_step", FlashDance = "flash_dance", GlitterBurst = "glitter_burst", PrismFan = "prism_fan", StarSpin = "star_spin",
            FollowSpot = "follow_spot", Copycat = "copycat", Searchlights = "searchlights", StarlightCascade = "starlight_cascade", SupernovaFinale = "supernova_finale", Paparazzi = "paparazzi";
        /// <summary>Warning id for the spot where she comes down.</summary>
        public const string NovaLanding = "supernova_finale_land";
        public const int StudioAct = 1, FloorAct = 2, PrismAct = 3, SkyAct = 4, EncoreAct = 5;
        /// <summary>From the moment a step has found its spot to the kick. Never anything else.</summary>
        public const float StepLock = 0.32f;

        [Header("Choreography")]
        [Tooltip("Longest chain, by act.")] public int[] chain = { 2, 1, 3, 4, 4 };
        [Tooltip("Quick, quick, slow: how long the warnings of a chain are, compared to the first.")] public float[] beats = { 1f, 0.8f, 0.8f, 1.25f };
        public float shortestTelegraph = 0.38f;

        [Header("Steps")]
        public float stepBehind = 1.8f, stepSeconds = 0.15f, stepHeight = 1.1f;
        [Tooltip("From the third act on she steps twice: behind him, and then into his way. In the last act once more behind him. Seconds from one to the next, and the length of the attack before that.")] public float secondStep = 0.72f, singleStep = 0.6f;
        [Tooltip("While the searchlights wander she steps in herself: when, in the fourth act once, in the fifth twice.")] public float[] beamSteps = { 1.2f, 2.4f };
        [Tooltip("Room Funky has to every light before she dares to.")] public float beamRoom = 0.6f;

        [Header("Glitter")]
        public float starsLeave = 0.42f, starFlight = 0.35f, starHang = 0.9f, starDamage = 13f;
        [Tooltip("From the third act on she does not wait for her stars: seconds after which her next move may come.")] public float leavesStars = 0.8f;
        public Vector2 burstSize = new Vector2(2.2f, 2.2f);
        [Tooltip("Where the stars hang, on both sides of her.")] public Vector2[] starSpots = { new Vector2(2.3f, 0.9f), new Vector2(5.7f, 0.9f), new Vector2(4f, 3.1f), new Vector2(1.3f, 4.1f) };

        [Header("Prism fan")]
        public Vector2 fanAt = new Vector2(1.1f, 2.7f);
        [Tooltip("Degrees, seen to her front. Between the second and the third there is room to stand.")] public float[] rayAngles = { -72f, -39f, -11.5f, 6f, 28f };
        public float rayWarning = 0.55f, rayEvery = 0.14f, rayBurn = 0.13f, rayLength = 12f, rayThick = 0.3f, rayDamage = 14f;

        [Header("Star spin")]
        public float spinSpeed = 20f, spinHigh = 2f, spinStart = 0.2f, spinPause = 0.4f, spinDamage = 16f;
        public Vector2 spinSize = new Vector2(2.4f, 1.3f);

        [Header("The dance floor")]
        public DanceFloor floor;
        public int hitsNeeded = 6;
        public float panelWidth = 3.4f;
        [Tooltip("Seconds until the flash, by hits so far.")] public float[] fill = { 1.5f, 1.5f, 1.35f, 1.2f, 1.2f, 1.05f };
        public float betweenSpots = 0.35f, patienceSeconds = 0.4f, missDamage = 10f, dropSeconds = 0.6f, felledSeconds = 3.4f;
        [Tooltip("How fast somebody is trusted to get to the next light.")] public float trustedSpeed = 6.3f;
        public float floorStarSpeed = 9f, floorStarWarning = 0.6f, floorStarDamage = 6f;
        public Vector2 floorStarSize = new Vector2(0.7f, 0.7f);

        [Header("Holograms")]
        public SpriteAnimSet holoAnims;
        [Tooltip("The stars that count who kicks when: lit for the next one, dark for those who wait.")] public Sprite countStar, countWaits;
        [Tooltip("Room between the three of them.")] public float castApart = 3.4f;
        [Tooltip("How far in front of Funky a dancer lands who steps in his way.")] public float copyAhead = 2.6f;
        public float firstCue = 0.5f, cueEvery = 0.75f, kickSeconds = 0.1f, copyDamage = 14f, stumbleSeconds = 1.6f;

        [Header("Searchlights")]
        public float beamAhead = 0.5f, beamSpeed = 5f, beamWidth = 2.2f, beamDamage = 13f, beamsFrom = 0.3f;

        [Header("Cascade")]
        public float[] snaps = { 0.26f, 0.99f, 1.43f };
        public float petalSpeed = 11f, petalWarning = 0.25f, petalDamage = 13f;
        public Vector2 petalSize = new Vector2(0.9f, 1f);
        public float slowTo = 0.45f, slowSeconds = 1.6f;
        [Tooltip("After slow motion nobody is slowed again for so long.")] public float slowImmunity = 3f;

        [Header("Supernova")]
        public float leapAt = 1.51f, novaLock = 0.7f, markSpeed = 9f, novaRayDamage = 13f;
        public float[] novaRays = { 0f, 5.6f, 8.6f };
        public float novaRayEvery = 0.35f, novaRayWidth = 1.4f;

        [Header("Growth")]
        public float[] flashes = { 1f, 1.75f, 2.85f };
        public float poseRing = 0.6f, dazzleDamage = 10f, dazzleSeconds = 1.2f;
        public float twistHang = 0.45f, twistFlight = 0.35f, twistWarning = 0.7f, twistNear = 0.35f;
        public float spotlitSeconds = 4f, spotlitBonus = 0.2f;

        private const float Sky = 14f;   // above the top of every picture

        /// <summary>Flashes Funky stood in.</summary>
        public int Hits { get; private set; }
        public bool IsConducting => Act == FloorAct && State == BossState.Attacking;
        /// <summary>The next light: middle of the panel. Only true while one is on its way.</summary>
        public bool HasSpot => IsConducting && show == Show.Light;
        public float SpotX => PanelX(panel);
        public float SpotSeconds => HasSpot ? showLeft : 0f;
        /// <summary>She has leapt out of the picture.</summary>
        public bool IsGone { get; private set; }
        /// <summary>The cameras are up. Nothing else may force Funky to move.</summary>
        public bool IsPosing { get; private set; }
        public bool IsSpotlit => spotlitLeft > 0f;
        public IReadOnlyList<PopHologram> Copies => copies;

        private enum Show { None, Wait, Light, Drop }
        private struct Homing { public float x, y; public float left; }

        private Show show;
        private float showLeft, fillSeconds = 1f, annoyedLeft, clock, slowReadyAt, spotlitLeft, spinEnd, spinTop, waitUntil, beamWay, stillFor;
        private int stepsTaken, panel = -1, spots, misses, fired, mine, novaStage;
        private bool listening, felled, spinsHighFirst, stepped, stepLanded, stepKicked;
        private float stepCue = -1f;
        private Vector2 from, to, seen;
        private readonly HashSet<IDamageable> met = new HashSet<IDamageable>();
        private readonly List<PopHologram> copies = new List<PopHologram>();
        private readonly List<BossHazard> outlines = new List<BossHazard>(), beams = new List<BossHazard>();
        private readonly List<Homing> homing = new List<Homing>();
        private readonly PopHologram[] cast = new PopHologram[3];   // null is she herself
        private StarCount count;
        private BossHazard mark;
        private Collider2D body;
        private ISlowable dancer;

        internal float TargetX => TargetPosition.x;
        /// <summary>Where her last leap or step came down.</summary>
        public float LandingX => landing.x;
        private float Middle => (MinX + MaxX) * 0.5f;

        protected override int ShowAct => FloorAct;
        protected override string ShowAttack => FollowSpot;
        protected override bool ClimbsToShow => false;
        protected override bool CanStagger => Act != FloorAct;
        public override bool ShowsBarrier => !IsGone && Act != FloorAct && State != BossState.PhaseTransition;
        public override bool CanBeReached => base.CanBeReached && !IsGone;
        public override bool CanBeRemixed => base.CanBeRemixed && Act != FloorAct && !IsGone;
        /// <summary>Nothing may beat her, or end the act, while nobody can see her.</summary>
        protected override bool PoisonWaits => base.PoisonWaits || IsGone;
        public override float StaggerShare => Act == FloorAct && hitsNeeded > 0 ? Mathf.Clamp01(Hits / (float)hitsNeeded) : base.StaggerShare;
        public override bool ShowsStagger => Act == FloorAct && IsFighting && State != BossState.PhaseTransition || base.ShowsStagger;
        protected override float PassiveDamage => IsSpotlit ? 1f + spotlitBonus : 1f;
        protected override int MaxChain => chain.Length > 0 ? chain[Mathf.Clamp(Act - 1, 0, chain.Length - 1)] : 1;
        protected override float LandingHeight() => GroundUnderTarget();
        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == StarSpin || base.LoopsWhileActive(attack);

        // ---------------------------------------------------------------- every step

        protected override void OnTick(float dt)
        {
            Listen();
            clock += dt;
            // Somebody who stands still has not moved for a moment, not just between two steps.
            if ((TargetPosition - seen).sqrMagnitude > 0.0004f) stillFor = 0f; else stillFor += dt;
            seen = TargetPosition;
            if (spotlitLeft > 0f && (spotlitLeft -= dt) <= 0f) SpotlightOff();
            if (!CanAct) return;
            for (int i = 0; i < copies.Count; i++) copies[i].Tick(dt);
            for (int i = homing.Count - 1; i >= 0; i--)
            {
                Homing h = homing[i];
                h.left -= dt;
                homing[i] = h;
                if (h.left > 0f) continue;
                homing.RemoveAt(i);
                ReturnHome(h);
            }
        }

        /// <summary>Everything she has set in motion ends with the state it belongs to.</summary>
        private void Listen()
        {
            if (listening) return;
            listening = true;
            StateChanged += OnState;
            if (hazards != null) hazards.Struck += OnHazardStruck;
        }

        private void OnState(BossState next)
        {
            if (next == BossState.Attacking) return;
            HideCopies();
            PutOutBeams();
            if (IsPosing) { IsPosing = false; GameEvents.PoseCalled?.Invoke(0f); }
            SetGone(false);
            if (mark != null) { if (mark.InUse && mark.Spec.Kind == BossHazardKind.NovaMark) hazards.Release(mark); mark = null; }
            show = Show.None;
            if (floor != null) floor.Off();
            if (next != BossState.Staggered && next != BossState.PhaseTransition && next != BossState.Defeated && IsFighting) return;
            homing.Clear();
            SpotlightOff();
            if (next == BossState.Staggered) ClearHazards();   // the opening is a real one
        }

        private void SpotlightOff()
        {
            if (spotlitLeft == 0f) return;
            spotlitLeft = 0f;
            GameEvents.BossSpotlit?.Invoke(gameObject, 0f);
        }

        private void SetGone(bool gone)
        {
            IsGone = gone;
            if (body == null) body = GetComponent<Collider2D>();
            if (body != null) body.enabled = !gone;
        }

        // ---------------------------------------------------------------- telegraphs

        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) =>
            ChainLength > 1 && beats.Length > 0 ? Mathf.Max(shortestTelegraph, usual * beats[Mathf.Min(ChainLength, beats.Length) - 1]) : usual;

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            base.OnTelegraphStarted(attack, seconds);
            Listen();
            if (attack.id == FollowSpot && floor != null) floor.Perch(RaisedStage);
            if (attack.id != StarSpin) return;
            spinsHighFirst = Rng.Next(2) == 0;
            spinEnd = Facing > 0 ? MaxX : MinX;
            MarkSpin(Position.x, spinEnd, spinsHighFirst, seconds + spinStart);
        }

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            if (attack.id == FollowSpot) Position = Arc(moveFrom, RaisedStage, 1f, time / Mathf.Max(0.01f, seconds));
            else base.OnTelegraphTick(attack, time, seconds, dt);
        }

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            fired = 0;
            novaStage = 0;
            stepped = false;
            met.Clear();
            stepCue = -1f;
            stepsTaken = 0;
            base.OnAttackStarted(attack);
            from = to = Position;
            switch (attack.id)
            {
                case SpotlightStep:
                    Play("attack_" + SpotlightStep, singleStep);
                    Cue(gameObject, true);
                    break;
                case FollowSpot:
                    Hits = spots = misses = 0;
                    panel = -1;
                    annoyedLeft = 0f;
                    Into(Show.Wait, betweenSpots);
                    break;
                case Copycat: CastCopies(); break;
                case Paparazzi:
                    IsPosing = true;
                    GameEvents.PoseCalled?.Invoke(attack.active);
                    break;
            }
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case SpotlightStep: return StepTwice(attack, time);
                case FlashDance: Dance(attack, time, dt, 3); break;
                case GlitterBurst:
                    if (fired == 0 && time >= starsLeave) { fired++; Scatter(attack); }
                    return Act >= PrismAct && time >= leavesStars;
                case PrismFan:
                    if (fired == 0) { fired++; OpenFan(attack); }
                    break;
                case StarSpin: return Spin(attack, time, dt);
                case FollowSpot: Conduct(attack, dt); break;
                case Copycat:
                    PlayCopies(attack, time);
                    return fired >= 9 && LeadsOn(attack, time);
                case Searchlights:
                    Sweep(attack, time);
                    StepIntoTheBeams(attack, time);
                    break;
                case StarlightCascade:
                    if (fired < snaps.Length && time >= snaps[fired]) { fired++; Cascade(attack); }
                    break;
                case SupernovaFinale: Supernova(attack, time, dt); break;
                case Paparazzi: if (CanAct) Photograph(attack, time); break;
            }
            return false;
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id == SpotlightStep && GrowthLevel >= BossGrowth.Passive)
            {
                spotlitLeft = spotlitSeconds;
                GameEvents.BossSpotlit?.Invoke(gameObject, spotlitSeconds);
            }
            return base.OnAttackEnded(attack);
        }

        // ---------------------------------------------------------------- the step

        /// <summary>A spot next to Funky: at his back, or in front of him. On the other side if there is a wall.</summary>
        private Vector2 Spot(bool behind, float ahead)
        {
            float looks = target != null && target.TryGetComponent(out PlayerController funky) ? funky.Facing < 0f ? -1f : 1f : TargetPosition.x >= Position.x ? -1f : 1f;
            float side = behind ? -looks : looks, away = behind ? stepBehind : ahead, x = TargetPosition.x + side * away;
            if (x < MinX || x > MaxX) x = TargetPosition.x - side * away;
            return Clamped(x, GroundUnderTarget());
        }

        /// <summary>From here on the spot stays where it is, and the kick is StepLock away.</summary>
        private void Cue(GameObject who, bool behind)
        {
            from = Position;
            to = landing = Spot(behind, copyAhead);
            GameEvents.StepMarked?.Invoke(who, to, StepLock);
        }

        private void StepTo(float time)
        {
            Position = Arc(from, to, stepHeight, time / stepSeconds);
            if (stepped || time < stepSeconds) return;
            stepped = true;
            FaceTarget();
        }

        /// <summary>One step in the first act. Later a second one follows, in front of him: whoever turns around and stays, or runs on, meets it. The last act has a third.</summary>
        private bool StepTwice(BossAttackDefinition attack, float time)
        {
            if (stepCue < 0f && fired == 0) StepTo(time);
            if (Act < PrismAct) return time >= singleStep;
            int more = Act > SkyAct ? 2 : 1;
            if (fired < more && time >= secondStep * (fired + 1)) { fired++; StepIn(time, fired == 2); }
            if (fired > 0) TickStep(attack, time);
            return time >= secondStep * more + singleStep;
        }

        /// <summary>A step in the middle of something else, marked and timed like every other one.</summary>
        private void StepIn(float time, bool behind)
        {
            Cue(gameObject, behind);
            stepCue = time;
            stepLanded = stepKicked = false;
            Play("step", stepSeconds);
        }

        private void TickStep(BossAttackDefinition attack, float time)
        {
            if (stepCue < 0f) return;
            float t = time - stepCue;
            if (!stepLanded)
            {
                Position = Arc(from, to, stepHeight, t / stepSeconds);
                if (t < stepSeconds) return;
                stepLanded = true;
                FaceTarget();
                Play("attack_" + SpotlightStep, singleStep);
            }
            if (t < StepLock) return;
            BossAttackDefinition kick = definition.FindAttack(SpotlightStep);
            if (kick == null) { stepCue = -1f; return; }
            Vector2 at = WorldPoint(new Vector2(1.3f, 1f));
            if (!stepKicked)
            {
                stepKicked = true;
                met.Clear();
                GameEvents.AttackActive?.Invoke(gameObject, SpotlightStep, at, Facing);
            }
            else if (t >= StepLock + kickSeconds) { stepCue = -1f; return; }
            HitOutcome outcome = BossHits.Strike(at, new Vector2(2.8f, 1f), MakeHit(kick, kick.damage), Position, met);
            if (outcome != HitOutcome.Ignored) OnSwingAnswered(attack, outcome);
        }

        // ---------------------------------------------------------------- flash dance

        /// <summary>Kicks forward, each announced by its place in the rhythm. She turns to Funky before every one.</summary>
        private void Dance(BossAttackDefinition attack, float time, float dt, int kicks)
        {
            for (int i = 0; i < kicks; i++)
            {
                BossHitWindow w = attack.windows[i];
                if (fired == i && time >= w.start - 0.25f) { fired++; if (i > 0) FaceTarget(); }
                if (time < w.start - 0.08f || time > w.end) continue;
                if (attack.id == SupernovaFinale || DistanceToTarget > 1.4f) Advance(attack.moveSpeed * dt);
            }
        }

        // ---------------------------------------------------------------- glitter burst

        private void Scatter(BossAttackDefinition attack)
        {
            bool home = GrowthLevel >= BossGrowth.Twist;
            Vector2 center = Position + new Vector2(0f, 1.2f);
            for (int side = -1; side <= 1; side += 2)
                foreach (Vector2 spot in starSpots)
                {
                    var at = new Vector2(Position.x + side * spot.x, FloorY + spot.y);
                    BossHazard star = Hazard(BossHazardKind.Star, attack, 0f, at, Vector2.zero, Vector2.one * 0.6f, starFlight + (home ? twistHang : starHang), 0.05f, harmless: true);
                    if (star == null) continue;   // it left the picture
                    star.Lob(center, starFlight, 0.3f);
                    if (home) homing.Add(new Homing { x = at.x, y = at.y, left = starFlight + twistHang });
                    else Hazard(BossHazardKind.StarBurst, attack, starDamage, at, Vector2.zero, burstSize, starFlight + starHang, 0.16f, 0.2f);
                }
        }

        /// <summary>Grown: a star flies back to her first and goes off there.</summary>
        private void ReturnHome(Homing h)
        {
            BossAttackDefinition attack = definition.FindAttack(GlitterBurst);
            if (attack == null) return;
            var at = new Vector2(Mathf.Clamp(Mathf.Lerp(Position.x, h.x, twistNear), MinX, MaxX), Mathf.Lerp(FloorY + 0.9f, h.y, 0.6f));
            BossHazard star = Hazard(BossHazardKind.Star, attack, 0f, at, Vector2.zero, Vector2.one * 0.6f, twistFlight + twistWarning, 0.05f, harmless: true);
            if (star != null) star.Lob(new Vector2(h.x, h.y), twistFlight, 0.3f);
            Hazard(BossHazardKind.StarBurst, attack, starDamage, at, Vector2.zero, burstSize, twistFlight + twistWarning, 0.16f, 0.2f);
        }

        // ---------------------------------------------------------------- prism fan

        /// <summary>Where a ray crosses the space Funky needs to stand: distances in front of the fan. For the tests.</summary>
        public Vector2 FloorSpan(int ray, float height)
        {
            float slope = Mathf.Tan(-rayAngles[ray] * Mathf.Deg2Rad), thick = rayThick * 0.5f / Mathf.Max(0.01f, Mathf.Sin(Mathf.Abs(rayAngles[ray]) * Mathf.Deg2Rad));
            return slope <= 0f ? new Vector2(float.MaxValue, float.MaxValue) : new Vector2((fanAt.y - height) / slope - thick, fanAt.y / slope + thick);
        }

        private void OpenFan(BossAttackDefinition attack)
        {
            bool fromBelow = Rng.Next(2) == 0;
            Vector2 at = WorldPoint(fanAt);
            at.x = Mathf.Clamp(at.x, MinX - EdgeReach, MaxX + EdgeReach);
            for (int i = 0; i < rayAngles.Length; i++)
            {
                int turn = fromBelow ? i : rayAngles.Length - 1 - i;
                float angle = Facing > 0 ? rayAngles[i] : 180f - rayAngles[i];
                Vector2 way = Quaternion.Euler(0f, 0f, angle) * Vector2.right;
                Hazard(BossHazardKind.Ray, attack, rayDamage, at, Vector2.zero, new Vector2(rayLength, rayThick), rayWarning + turn * rayEvery, rayBurn, 0.12f, way * (rayLength * 0.5f), angle: angle);
            }
        }

        // ---------------------------------------------------------------- star spin

        private void MarkSpin(float start, float end, bool high, float seconds)
        {
            float y = FloorY + (high ? spinHigh : 0f) + spinSize.y * 0.5f;
            GameEvents.BossDashMarked?.Invoke(gameObject, new Vector2(start, y), new Vector2(end, y), seconds);
        }

        /// <summary>Across to the edge at one height, a breath, and all the way back at the other.</summary>
        private bool Spin(BossAttackDefinition attack, float time, float dt)
        {
            if (fired == 0)
            {
                spinTop = FloorY + (spinsHighFirst ? spinHigh : 0f);
                Position = Vector2.Lerp(from, new Vector2(from.x, spinTop), time / spinStart);
                if (time < spinStart) return false;
                fired = 1;
            }
            if (fired == 2)
            {
                float turn = 1f - (waitUntil - time) / spinPause;
                Position = new Vector2(Position.x, Mathf.Lerp(from.y, spinTop, turn));
                if (time < waitUntil) return false;
                fired = 3;
                met.Clear();
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 0.65f), Facing);
            }
            Position = new Vector2(Mathf.MoveTowards(Position.x, spinEnd, spinSpeed * dt), spinTop);
            BossHits.Strike(Position + new Vector2(0f, spinSize.y * 0.5f), spinSize, MakeHit(attack, spinDamage), Position - new Vector2(Facing, 0f), met);
            if (State != BossState.Attacking || Mathf.Abs(Position.x - spinEnd) > 0.01f) return false;
            if (fired == 3) return true;
            fired = 2;
            from = Position;
            waitUntil = time + spinPause;
            spinTop = FloorY + (spinsHighFirst ? 0f : spinHigh);
            Face(-Facing);
            spinEnd = Facing > 0 ? MaxX : MinX;
            MarkSpin(Position.x, spinEnd, !spinsHighFirst, spinPause);
            return false;
        }

        // ---------------------------------------------------------------- the dance floor

        public const int Panels = 7;
        public float PanelX(int index) => Middle + (index - (Panels - 1) * 0.5f) * panelWidth;

        private void Into(Show next, float seconds)
        {
            show = next;
            showLeft = seconds;
        }

        private void Conduct(BossAttackDefinition attack, float dt)
        {
            if (!CanAct) return;
            showLeft -= dt;
            if (annoyedLeft > 0f && (annoyedLeft -= dt) <= 0f && show != Show.Drop) Play("conduct");
            switch (show)
            {
                case Show.Wait:
                    if (showLeft <= 0f) NextSpot(attack);
                    return;
                case Show.Light:
                    if (floor != null) floor.Fill(1f - showLeft / fillSeconds);
                    if (showLeft <= 0f) Flash(attack);
                    return;
                case Show.Drop:
                {
                    float t = Mathf.Clamp01(1f - showLeft / dropSeconds);
                    Position = Vector2.Lerp(from, Clamped(from.x, FloorY), t * t);
                    if (floor != null) floor.Lower(Position);
                    if (showLeft <= 0f) BeginNextAct();
                    return;
                }
            }
        }

        private float FillSeconds => fill[Mathf.Clamp(Hits, 0, fill.Length - 1)] + (misses >= 3 ? patienceSeconds : 0f);

        /// <summary>Another panel, at most three away from the last one, and always one Funky can still reach.</summary>
        private void NextSpot(BossAttackDefinition attack)
        {
            float seconds = FillSeconds, reach = Mathf.Max(0f, seconds - 0.15f) * trustedSpeed, me = TargetPosition.x;
            var fit = new List<int>();
            int nearest = -1;
            for (int i = 0; i < Panels; i++)
            {
                if (i == panel || panel >= 0 && Mathf.Abs(i - panel) > 3) continue;
                float way = Mathf.Abs(PanelX(i) - me);
                if (nearest < 0 || way < Mathf.Abs(PanelX(nearest) - me)) nearest = i;
                // Where he already stands is no dance, unless there is nothing else.
                if (way > panelWidth * 0.5f && way - panelWidth * 0.5f + 0.3f <= reach) fit.Add(i);
            }
            panel = fit.Count > 0 ? fit[Rng.Next(fit.Count)] : nearest;
            // He is far from the last light: then the next one takes the time he needs.
            if (fit.Count == 0) seconds = Mathf.Max(seconds, 0.15f + (Mathf.Abs(PanelX(panel) - me) - panelWidth * 0.5f + 0.3f) / trustedSpeed);
            fillSeconds = seconds;
            spots++;
            Into(Show.Light, seconds);
            if (floor != null) floor.Point(panel);
            Face(PanelX(panel) >= Position.x ? 1 : -1);
            GameEvents.SpotMoved?.Invoke(new Vector2(PanelX(panel), FloorY), seconds);
            if (spots >= 3) ThrowFloorStar(attack, TargetPosition.x < Middle ? 1f : -1f);
            if (spots >= 5) ThrowFloorStar(attack, TargetPosition.x < Middle ? -1f : 1f);
        }

        /// <summary>A star runs in from this side of the floor.</summary>
        private void ThrowFloorStar(BossAttackDefinition attack, float side)
        {
            float x = side > 0f ? MaxX + EdgeReach : MinX - EdgeReach;
            // Not out of the wall right into him.
            if (Mathf.Abs(x - TargetPosition.x) < 3.5f) return;
            Hazard(BossHazardKind.FloorStar, attack, floorStarDamage, new Vector2(x, FloorY + 0.4f), new Vector2(-side * floorStarSpeed, 0f), floorStarSize, floorStarWarning, 6f);
        }

        private void Flash(BossAttackDefinition attack)
        {
            float x = PanelX(panel), half = panelWidth * 0.5f;
            bool lit = Mathf.Abs(TargetPosition.x - x) <= half + 0.1f;
            if (lit) { Hits++; misses = 0; } else misses++;
            if (floor != null) floor.Flash();
            Into(Show.Wait, betweenSpots);
            GameEvents.SpotFlashed?.Invoke(new Vector2(x, FloorY), lit, Hits);
            if (!lit)
            {
                if (misses > 3) misses = 1;   // slower once, then she starts to count again
                met.Clear();
                DamageInfo hit = MakeHit(attack, missDamage);
                hit.FromStage = true;
                float left = MinX - 3f, right = MaxX + 3f;
                BossHits.Strike(new Vector2((left + x - half - 0.1f) * 0.5f, FloorY + 6f), new Vector2(x - half - 0.1f - left, 14f), hit, new Vector2(x, FloorY), met);
                if (State == BossState.Attacking) BossHits.Strike(new Vector2((right + x + half + 0.1f) * 0.5f, FloorY + 6f), new Vector2(right - x - half - 0.1f, 14f), hit, new Vector2(x, FloorY), met);
                return;
            }
            if (Hits < hitsNeeded)
            {
                annoyedLeft = 0.5f;
                Play("annoyed", 0.5f);
                return;
            }
            // Her own star comes down with her.
            felled = true;
            from = Position;
            ClearHazards();
            Into(Show.Drop, dropSeconds);
            Play("tumble");
        }

        // ---------------------------------------------------------------- holograms

        /// <summary>Two copies step out of her. Who goes first is written in stars over their heads.</summary>
        private void CastCopies()
        {
            mine = Rng.Next(3);
            // One on each side of her. With a wall there, both on the other side.
            float left = Position.x - castApart, right = Position.x + castApart;
            if (left < MinX) left = Position.x + 2f * castApart;
            else if (right > MaxX) right = Position.x - 2f * castApart;
            for (int turn = 0, copy = 0; turn < 3; turn++)
            {
                cast[turn] = null;
                if (turn == mine) continue;
                PopHologram hologram = Copy(copy);
                cast[turn] = hologram;
                float x = Mathf.Clamp(copy == 0 ? left : right, MinX, MaxX);
                hologram.Appear(Position, new Vector2(x, FloorY), Facing, turn + 1);
                GameEvents.CopyAppeared?.Invoke(hologram.gameObject, new Vector2(x, FloorY));
                copy++;
            }
            if (count == null) count = StarCount.Over(transform, countStar, countWaits);
            count.Show(mine + 1);
            CallNext(0);
        }

        /// <summary>The stars of whoever kicks next are gold and bounce, the others wait in the dark, and who has danced has none.</summary>
        private void CallNext(int turn)
        {
            while (turn < 3 && turn != mine && (cast[turn] == null || !cast[turn].IsThere)) turn++;
            count.Call(mine == turn, mine < turn);
            for (int i = 0; i < 3; i++) if (cast[i] != null && cast[i].IsThere) cast[i].Count.Call(i == turn, i < turn);
        }

        private PopHologram Copy(int index)
        {
            while (copies.Count <= index) copies.Add(PopHologram.Create(this, holoAnims, countStar, countWaits));
            return copies[index];
        }

        private void HideCopies()
        {
            foreach (PopHologram copy in copies) if (copy != null) copy.Vanish();
            if (count != null) count.Show(0);
        }

        /// <summary>Somebody cut one. All of them gone before the number is over: she loses the beat.</summary>
        internal void CopyBroken(PopHologram copy)
        {
            GameEvents.CopyBroken?.Invoke(copy.gameObject, copy.Middle);
            if (State != BossState.Attacking || CurrentAttackId != Copycat) return;
            foreach (PopHologram other in copies)
                if (other.IsThere) { CallNext(fired / 3); return; }
            EnterStagger(stumbleSeconds);
        }

        private void PlayCopies(BossAttackDefinition attack, float time)
        {
            int turn = fired / 3;
            if (turn >= 3) return;
            float cue = firstCue + turn * cueEvery, kick = cue + StepLock;
            PopHologram who = cast[turn];
            bool gone = turn != mine && (who == null || !who.IsThere);
            if (fired % 3 == 0)
            {
                if (time < cue) return;
                fired++;
                if (gone) return;
                // One in his way, one at his back, one in his way again: running on is no answer.
                if (turn == mine) { Cue(gameObject, turn == 1); Play("step", stepSeconds); }
                else
                {
                    Vector2 spot = Spot(turn == 1, copyAhead);
                    who.StepTo(spot, stepSeconds, stepHeight);
                    GameEvents.StepMarked?.Invoke(who.gameObject, spot, StepLock);
                }
                return;
            }
            if (fired % 3 == 1)
            {
                if (turn == mine)
                {
                    float t = (time - cue) / stepSeconds;
                    Position = Arc(from, to, stepHeight, t);
                    if (t >= 1f && !stepped) { stepped = true; FaceTarget(); Play("attack_" + SpotlightStep, 0.6f); }
                }
                if (time < kick) return;
                fired++;
                met.Clear();
                if (!gone) GameEvents.AttackActive?.Invoke(turn == mine ? gameObject : who.gameObject, attack.id, turn == mine ? WorldPoint(new Vector2(1.3f, 1f)) : who.Kick, turn == mine ? Facing : who.Facing);
            }
            if (!gone)
            {
                Vector2 origin = turn == mine ? Position : who.Feet, at = turn == mine ? WorldPoint(new Vector2(1.3f, 1f)) : who.Kick;
                BossHits.Strike(at, new Vector2(2.8f, 1f), MakeHit(attack, copyDamage), origin, met);
            }
            if (State != BossState.Attacking) return;
            if (time < kick + kickSeconds) return;
            fired = (turn + 1) * 3;
            CallNext(turn + 1);
        }

        /// <summary>The number is over. In the last act she adds a beat of her own, behind him, marked like the others.</summary>
        /// <returns>True when that is over too.</returns>
        private bool LeadsOn(BossAttackDefinition attack, float time)
        {
            if (Act <= SkyAct) return true;
            float from = firstCue + 3f * cueEvery;
            if (stepsTaken == 0 && time >= from) { stepsTaken++; StepIn(time, true); }
            TickStep(attack, time);
            return time >= from + singleStep;
        }

        // ---------------------------------------------------------------- searchlights

        /// <summary>He stands on something, or is in the air right over it: the light stops there.</summary>
        private bool IsSheltered => GroundUnderTarget() > FloorY + 1f;

        /// <summary>
        /// Three beams move like the teeth of a comb. The gaps between them, and at both walls, never close, they only wander.
        /// The outline is always exactly where the light will be in a moment.
        /// </summary>
        private void Sweep(BossAttackDefinition attack, float time)
        {
            if (time < beamsFrom) return;
            float half = MaxX - Middle, room = half - beamWidth * 0.5f - 1.6f, apart = room * 0.752f, swing = room - apart, since = time - beamsFrom;
            if (fired == 0)
            {
                fired++;
                beamWay = Rng.Next(2) == 0 ? -1f : 1f;
                for (int i = -1; i <= 1; i++)
                {
                    var at = new Vector2(Middle + i * apart, FloorY);
                    var size = new Vector2(beamWidth, 11f);
                    var up = new Vector2(0f, 5.5f);
                    float life = attack.active - time;
                    BossHazard line = Hazard(BossHazardKind.Searchlight, attack, 0f, at, Vector2.zero, size, 0f, life, 0f, up, harmless: true);
                    BossHazard beam = Hazard(BossHazardKind.Searchlight, attack, beamDamage, at, Vector2.zero, size, beamAhead, life - beamAhead, 0f, up);
                    if (line != null) outlines.Add(line);
                    if (beam != null) beams.Add(beam);
                }
            }
            bool safe = IsSheltered;
            for (int i = 0; i < outlines.Count; i++) if (outlines[i].InUse) outlines[i].CarryTo(new Vector2(Middle + (i - 1) * apart + beamWay * Wander(since, swing), FloorY));
            for (int i = 0; i < beams.Count; i++)
            {
                if (!beams[i].InUse) continue;
                beams[i].CarryTo(new Vector2(Middle + (i - 1) * apart + beamWay * Wander(since - beamAhead, swing), FloorY));
                if (beams[i].Launched) beams[i].Spare(safe);
            }
        }

        /// <summary>A light is here, or will be within half a second: everything between it and the line that runs ahead.</summary>
        private bool LightComes(float x)
        {
            for (int i = 0; i < beams.Count && i < outlines.Count; i++)
            {
                if (!beams[i].InUse || !outlines[i].InUse) continue;
                float reach = beamWidth * 0.5f + beamRoom, light = beams[i].Position.x, line = outlines[i].Position.x;
                if (x > Mathf.Min(light, line) - reach && x < Mathf.Max(light, line) + reach) return true;
            }
            return false;
        }

        /// <summary>She joins her own lights, but only while no light is close to him: two dangers, never both at once in the same place.</summary>
        private void StepIntoTheBeams(BossAttackDefinition attack, float time)
        {
            if (stepCue >= 0f) { TickStep(attack, time); return; }
            int step = stepsTaken;
            if (step >= Mathf.Min(beamSteps.Length, Act - SkyAct + 1) || time < beamSteps[step] || time > attack.active - StepLock - kickSeconds - 0.1f) return;
            if (LightComes(TargetPosition.x)) return;
            stepsTaken++;
            StepIn(time, step % 2 == 0);
        }

        /// <summary>Out to one side, across to the other, and so on, always at the same speed.</summary>
        private float Wander(float time, float swing) => time <= 0f ? 0f : Mathf.PingPong(time * beamSpeed + swing, swing * 2f) - swing;

        private void PutOutBeams()
        {
            foreach (BossHazard h in outlines) if (h != null && h.InUse && h.Spec.Kind == BossHazardKind.Searchlight) hazards.Release(h);
            foreach (BossHazard h in beams) if (h != null && h.InUse && h.Spec.Kind == BossHazardKind.Searchlight) hazards.Release(h);
            outlines.Clear();
            beams.Clear();
        }

        // ---------------------------------------------------------------- starlight cascade

        private void Cascade(BossAttackDefinition attack)
        {
            for (int side = -1; side <= 1; side += 2)
                Hazard(BossHazardKind.Petals, attack, petalDamage, new Vector2(Position.x + side * 0.9f, FloorY), new Vector2(side * petalSpeed, 0f), petalSize, petalWarning, 4f, 0f, new Vector2(0f, petalSize.y * 0.5f));
        }

        private void OnHazardStruck(BossHazard hazard, HitOutcome outcome)
        {
            if (hazard.Spec.Kind == BossHazardKind.Petals && outcome == HitOutcome.Hit) SlowFunky(slowSeconds);
        }

        /// <summary>Shimmering slow motion, never twice in a row.</summary>
        public bool SlowFunky(float seconds)
        {
            if (target == null || clock < slowReadyAt) return false;
            if (dancer == null) dancer = target.GetComponent<ISlowable>();
            if (dancer == null) return false;
            slowReadyAt = clock + seconds + slowImmunity;
            dancer.Slow(slowTo, seconds);
            GameEvents.FunkySlowed?.Invoke(target.gameObject, seconds);
            return true;
        }

        // ---------------------------------------------------------------- supernova

        private void Supernova(BossAttackDefinition attack, float time, float dt)
        {
            const float rise = 0.3f, fall = 0.2f;
            float slam = attack.windows[3].start;
            if (time < leapAt) { Dance(attack, time, dt, 3); return; }
            if (novaStage == 0)
            {
                novaStage = 1;
                from = Position;
                mark = Hazard(BossHazardKind.NovaMark, attack, 0f, new Vector2(Position.x, FloorY + 0.1f), Vector2.zero, Vector2.one, slam - novaLock - time, novaLock, harmless: true);
            }
            if (time < leapAt + rise) Position = Vector2.Lerp(from, new Vector2(from.x, FloorY + Sky), (time - leapAt) / rise);
            else if (time < slam - fall && !IsGone) SetGone(true);

            if (time < slam - novaLock)
            {
                if (mark != null && mark.InUse) mark.CarryTo(new Vector2(Mathf.Clamp(Mathf.MoveTowards(mark.Position.x, TargetPosition.x, markSpeed * dt), MinX, MaxX), GroundUnderTarget() + 0.1f));
                return;
            }
            if (novaStage == 1)
            {
                novaStage = 2;
                landing = mark != null ? new Vector2(mark.Position.x, mark.Position.y - 0.1f) : Clamped(TargetPosition.x, GroundUnderTarget());
                GameEvents.BossTelegraph?.Invoke(gameObject, NovaLanding, slam - time);
                for (int i = 0; i < novaRays.Length; i++)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        if (novaRays[i] == 0f && side > 0) continue;
                        Hazard(BossHazardKind.NovaRay, attack, novaRayDamage, new Vector2(landing.x + side * novaRays[i], FloorY), Vector2.zero, new Vector2(novaRayWidth, 11f), slam - time + i * novaRayEvery, 0.15f, 0.2f, new Vector2(0f, 5.5f));
                    }
            }
            if (time < slam - fall) { Position = new Vector2(landing.x, FloorY + Sky); return; }
            if (IsGone) { SetGone(false); FaceTarget(); }
            float t = Mathf.Clamp01((time - (slam - fall)) / fall);
            Position = Vector2.Lerp(new Vector2(landing.x, FloorY + Sky), landing, t * t);
        }

        // ---------------------------------------------------------------- paparazzi

        /// <summary>He holds a pose: feet still, no swing, no trick.</summary>
        private bool IsStill
        {
            get
            {
                if (stillFor < 0.08f) return false;
                if (target == null || !target.TryGetComponent(out PlayerController funky)) return true;
                return funky.State != PlayerState.Attacking && funky.State != PlayerState.MoveTech && funky.State != PlayerState.Airborne;
            }
        }

        private void Photograph(BossAttackDefinition attack, float time)
        {
            int turn = fired / 2;
            if (turn >= flashes.Length) return;
            if (fired % 2 == 0)
            {
                if (time < flashes[turn] - poseRing) return;
                fired++;
                GameEvents.PoseTaken?.Invoke(target.gameObject, false, flashes[turn] - time);
                return;
            }
            if (time < flashes[turn]) return;
            fired++;
            bool still = IsStill;
            GameEvents.PoseTaken?.Invoke(target.gameObject, still, 0f);
            if (still) return;
            DamageInfo hit = MakeHit(attack, dazzleDamage);
            hit.FromStage = true;
            met.Clear();
            if (BossHits.Strike(TargetPosition + new Vector2(0f, 0.8f), new Vector2(1f, 1.6f), hit, Position, met) == HitOutcome.Hit) SlowFunky(dazzleSeconds);
        }

        // ---------------------------------------------------------------- acts

        protected override void OnGrown(int level) => ElectroPopFlamingoContent.Learn(definition, level);

        protected override void OnTransitionStarted()
        {
            base.OnTransitionStarted();
            if (felled) Play("stagger");
        }

        protected override void OnActStarted()
        {
            if (Act == PrismAct && felled)
            {
                felled = false;
                EnterStagger(felledSeconds);   // still dizzy
                return;
            }
            base.OnActStarted();
        }

        private void OnDestroy()
        {
            foreach (PopHologram copy in copies)
            {
                if (copy == null) continue;
                if (Application.isPlaying) Destroy(copy.gameObject); else DestroyImmediate(copy.gameObject);
            }
        }
    }
}

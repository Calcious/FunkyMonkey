using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>One thing on the owl's bridge or on the parade. The course moves it.</summary>
    [Serializable]
    public class BridgePiece
    {
        public BridgePieceKind kind;
        [Tooltip("Units along the way, measured to the middle.")] public float distance;
        public float halfWidth = 1f, top;
        public Transform body;
        [Tooltip("The way itself has one collider per span instead.")] public Collider2D solid;
        [Tooltip("Censer only: links of the chain, from the top.")] public Transform[] chain;
        [Tooltip("Censer only: share of the swing it starts at.")] public float phase;
        [Tooltip("Parade only: how far a lift goes up, or how fast a cannon or drum throws.")] public float power;
        [Tooltip("Parade only: at rest, in use, and for a tile switched off.")] public Sprite[] frames;

        [NonSerialized] public float cracking = -1f, falling = -1f, forget;
        [NonSerialized] public Vector3 home;
        [NonSerialized] public readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        public bool Gone => falling >= 0f;
    }

    /// <summary>Solid ground from one gap to the next: one collider, so that feet never catch on a seam.</summary>
    [Serializable]
    public class BridgeSpan
    {
        public float from, to;
        [Tooltip("Above the floor. The owl's bridge is all at 0.")] public float top;
        [Tooltip("Pressing plant only: a belt that runs against the way at this speed.")] public float push;
        public BoxCollider2D box;
        [NonSerialized] public float start;   // where it still stands
    }

    /// <summary>
    /// The run over the owl's bridge while it comes down. The edge of the collapse follows Funky at a speed that adapts to him,
    /// like the goat in his hallway. Whoever is caught or falls pays with a little health and is carried on to the next solid slab,
    /// so there is no way to be stuck. Nothing here can take the last of his health. BossStages ticks it during the trip.
    /// </summary>
    public class BridgeCourse : MonoBehaviour
    {
        public int direction = 1;
        public float length = BridgeLayout.Length;
        public List<BridgeSpan> spans = new List<BridgeSpan>();
        public List<BridgePiece> pieces = new List<BridgePiece>();
        public List<float> dives = new List<float>();
        public Sprite[] rubble;
        [Tooltip("One puff from its first frame to its last.")] public Sprite[] dust;

        [Header("The collapse")]
        [Tooltip("It holds this speed at the comfortable distance, and speeds up when Funky is farther away.")] public float speed = 7f;
        public float speedPerUnit = 1.1f, minSpeed = 2.6f, maxSpeed = 11f;
        [Tooltip("The comfortable distance at the start and at the end of the bridge.")] public float comfortFirst = 4.6f, comfortLast = 4f;
        public float startGap = 9f, startDelay = 0.4f, catchReach = 0.6f, holdAfter = 0.9f;
        [Tooltip("The slabs this far in front of the edge already fall.")] public float crumbling = 1f;
        [Tooltip("After a fall it is at most this far behind him, so it is in the picture again at once.")] public float restGap = 7.5f;

        [Header("Being caught or falling")]
        [Tooltip("As much as a trap in the goat's hallway.")] public float damage = 5f;
        public float fallDepth = 3.2f, carrySeconds = 0.6f, carryHeight = 3f, carrySpeed = 6.3f, safeSeconds = 1.2f;

        [Header("Obstacles")]
        public float crackSeconds = 0.5f, dropGravity = 26f;
        public float chainLength = 9f, chainTop = 10.5f, swingDegrees = 30f, swingSeconds = 2.6f;
        public Vector2 censerSize = new Vector2(0.95f, 1f);

        [Header("The owl")]
        public float flyHeight = 5.4f, flySpeed = 15f;
        [Tooltip("He gets ahead of Funky this long before the glint can come.")] public float diveLead = 9f;
        public float diveAhead = 8.5f, diveSeconds = 0.36f, diveHeight = 4.6f;
        public Vector2 diveSize = new Vector2(2f, 1.1f);

        /// <summary>How far the collapse has come.</summary>
        public float Edge { get; protected set; }
        public bool Finished { get; private set; }
        public bool Carrying => carry >= 0f;
        public int Falls { get; private set; }
        public int Catches { get; private set; }
        public bool Diving => flight == Flight.Glint || flight == Flight.Dive;
        /// <summary>From here on Funky has arrived.</summary>
        public float Goal { get; private set; }

        private enum Flight { Beside, Ahead, Glint, Dive }

        protected PlayerController funky;
        protected Rigidbody2D body;
        protected BossController owl;
        protected float clock, floor, pace;
        private float holdLeft, lastSafe;
        private float carry = -1f, carryTime;
        private Vector2 carryFrom, carryTo;
        private Flight flight;
        private float flightTime;
        private int nextDive, tilesGone;
        private Vector2 owlAt, diveFrom, diveThrough, diveTo;
        private readonly HashSet<IDamageable> met = new HashSet<IDamageable>();

        private const string CenserId = "bridge_censer", DiveId = "bridge_dive";
        protected virtual string FallId => "bridge_fall";
        protected virtual string CollapseId => "bridge_collapse";
        /// <summary>No relic, bonus or stance makes a blow more than this many times stronger.</summary>
        private const float WorstCase = 4f;
        private const float Gone = 6f;   // units below the way

        public float Along(float worldX) => (worldX - transform.position.x) * direction;
        public float WorldX(float distance) => transform.position.x + distance * direction;
        protected Vector2 World(float distance, float height) => new Vector2(WorldX(distance), floor + height);

        /// <summary>The trip is over: what was falling still falls.</summary>
        protected virtual void Update()
        {
            if (!Finished) return;
            TickPieces(Time.deltaTime, 0f, 100f);
        }

        // ---------------------------------------------------------------- the ground takes him along

        private Vector2 taken;

        /// <summary>Moves him with what he stands on. Only the body, in the physics step: his picture lags a little behind, and writing to it would take back what he has just walked.</summary>
        protected void Shift(Vector2 by) => taken += by;

        private void FixedUpdate()
        {
            if (taken.x == 0f && taken.y == 0f) return;
            if (body != null && !Carrying) body.position += taken;
            taken = Vector2.zero;
        }

        // ---------------------------------------------------------------- start

        /// <param name="goal">How far he has to come, a few steps into the next place.</param>
        public virtual void Begin(PlayerController player, BossController boss, float goal)
        {
            funky = player;
            body = player.GetComponent<Rigidbody2D>();
            owl = boss;
            Goal = goal;
            floor = transform.position.y;
            Finished = false;
            clock = 0f;
            lastSafe = -100f;
            holdLeft = startDelay;
            Edge = Mathf.Min(-4f, Along(player.transform.position.x) - startGap);
            owlAt = boss.Position;
            foreach (BridgeSpan s in spans) s.start = s.from;
            foreach (BridgePiece p in pieces) if (p.body != null) p.home = p.body.localPosition;
        }

        /// <summary>Speed for a gap to Funky: it closes in on the slow and hangs back a little from the fast.</summary>
        public float EdgeSpeed(float gap, float share) =>
            Mathf.Clamp(speed + (gap - Mathf.Lerp(comfortFirst, comfortLast, share)) * speedPerUnit, minSpeed, maxSpeed);

        /// <summary>The next solid slab ahead, or the end of the way.</summary>
        public virtual float SafeAfter(float distance)
        {
            foreach (BridgeSpan s in spans) if (s.from > distance - 0.5f) return s.from + BridgeLayout.SafeInset;
            return Goal + 0.2f;
        }

        private float TopAt(float distance)
        {
            foreach (BridgeSpan s in spans) if (distance >= s.from && distance <= s.to) return s.top;
            return 0f;
        }

        // ---------------------------------------------------------------- every frame

        public void Tick(float dt)
        {
            if (Finished || funky == null || dt <= 0f) return;
            clock += dt;
            float me = Along(funky.transform.position.x), height = funky.transform.position.y - floor;
            pace = Mathf.Max(0f, body.linearVelocity.x * direction);

            if (Carrying) TickCarry(dt);
            else if (me >= Goal || !funky.Vitals.IsAlive) { Finish(); return; }
            else
            {
                MoveEdge(dt, me);
                if (height < -fallDepth) { Falls++; Punish(FallId, me); }
                else if (me - Edge < catchReach) { Catches++; Punish(CollapseId, me); }
            }
            Collapse(dt);
            TickPieces(dt, me, height);
            TickRubble(dt);
            TickDust(dt);
            TickBoss(dt, me);
        }

        protected virtual void TickBoss(float dt, float me) => TickOwl(dt, me);

        protected virtual void Finish()
        {
            Finished = true;
            foreach (Falling f in loose) f.view.enabled = false;
            foreach (Falling f in puffs) f.view.enabled = false;
        }

        private void MoveEdge(float dt, float me)
        {
            if (holdLeft > 0f) { holdLeft -= dt; return; }
            Edge = Mathf.Min(Edge + EdgeSpeed(me - Edge, Mathf.Clamp01(me / length)) * dt, Mathf.Max(Edge, me));
        }

        // ---------------------------------------------------------------- the price

        /// <summary>He pays every time, or falling right after a fall would be the quickest way across. Then the wind carries him on.</summary>
        private void Punish(string id, float me)
        {
            PlayerVitals vitals = funky.Vitals;
            // A Move Tech or a moment of safety keeps blows away, but the ground is gone all the same.
            if (funky.State == PlayerState.MoveTech || !Strike(id, vitals)) vitals.Spend(damage);
            carry = 0f;
            carryFrom = funky.transform.position;
            // Never the same stone twice, so whoever only runs back still gets across.
            float safe = SafeAfter(me);
            if (safe <= lastSafe + 0.01f) safe = SafeAfter(lastSafe);
            lastSafe = safe;
            carryTo = World(safe, TopAt(safe) + 0.05f);
            // Never faster than on foot: falling is no way to save time.
            carryTime = Mathf.Max(carrySeconds, (safe - me) / carrySpeed);
            CatchUp(safe - restGap);
            vitals.GrantSafety(carryTime + safeSeconds);
            holdLeft = holdAfter;
        }

        /// <summary>He is carried on: the edge comes after him, at least this far.</summary>
        protected virtual void CatchUp(float to) => Edge = Mathf.Max(Edge, to);

        private DamageInfo Blow(string id, PlayerVitals vitals) => new DamageInfo
        {
            AttackId = id, Team = Team.Boss, FromStage = true, Hitstop = 0.05f, Source = owl.gameObject, Point = (Vector2)funky.transform.position + new Vector2(0f, 0.8f),
            Direction = new Vector2(direction, 0f), Amount = Mathf.Min(damage, Mathf.Max(0f, vitals.Health - 1f) / WorstCase)
        };

        private bool Strike(string id, PlayerVitals vitals)
        {
            DamageInfo hit = Blow(id, vitals);
            HitOutcome outcome = vitals.ReceiveHit(hit);
            if (outcome != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, outcome, funky.gameObject);
            return outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded;
        }

        private void TickCarry(float dt)
        {
            carry += dt / Mathf.Max(0.01f, carryTime);
            float t = Mathf.Clamp01(carry), way = Mathf.SmoothStep(0f, 1f, t);
            Vector2 at = Vector2.Lerp(carryFrom, carryTo, way) + new Vector2(0f, 4f * carryHeight * way * (1f - way));
            funky.Carry(at - (Vector2)funky.transform.position);
            body.linearVelocity = Vector2.zero;
            funky.Face(direction);
            if (t < 1f) return;
            carry = -1f;
        }

        // ---------------------------------------------------------------- what falls

        private void Collapse(float dt)
        {
            float front = Edge + crumbling;
            foreach (BridgeSpan s in spans)
            {
                if (s.start >= s.to || front < s.start + BridgeLayout.SlabTile) continue;
                s.start = Mathf.Min(s.to, s.start + BridgeLayout.SlabTile * Mathf.Floor((front - s.start) / BridgeLayout.SlabTile));
                if (s.start >= s.to) { s.box.enabled = false; continue; }
                // From the outer side of the last slab: it lies on the floor of the next place.
                float outer = Along(s.box.transform.TransformPoint(s.box.offset + new Vector2(direction * s.box.size.x * 0.5f, 0f)).x);
                s.box.size = new Vector2(outer - s.start, s.box.size.y);
                s.box.offset = new Vector2(direction * (outer + s.start) * 0.5f, s.box.offset.y);
            }
            foreach (BridgePiece p in pieces)
            {
                if (p.kind == BridgePieceKind.Censer || p.Gone) continue;
                float near = p.distance - p.halfWidth, far = p.distance + p.halfWidth;
                if (front >= far)
                {
                    Drop(p);
                    if (p.kind != BridgePieceKind.Slab || tilesGone++ % 3 == 0) GameEvents.SceneryBroken?.Invoke(World(p.distance, 0.3f));
                }
                else if (p.kind == BridgePieceKind.Slab && front >= near - 1.2f) Shake(p);
            }
        }

        protected virtual void Shake(BridgePiece p)
        {
            // Whole pixels only.
            if (p.body != null) p.body.localPosition = p.home + new Vector3(Mathf.Sign(Mathf.Sin(clock * 55f + p.distance)) / 32f, 0f, 0f);
        }

        private void Drop(BridgePiece p)
        {
            p.falling = 0f;
            if (p.solid != null) p.solid.enabled = false;
        }

        private void TickPieces(float dt, float me, float height)
        {
            foreach (BridgePiece p in pieces)
            {
                if (p.Gone)
                {
                    if (p.body == null || !p.body.gameObject.activeSelf) continue;
                    p.falling += dt;
                    float down = 0.5f * dropGravity * p.falling * p.falling;
                    p.body.localPosition = p.home + new Vector3(0f, -down, 0f);
                    if (down > Gone) p.body.gameObject.SetActive(false);
                    continue;
                }
                if (Finished) continue;
                Move(p, dt, me, height);
            }
        }

        /// <summary>What a piece does as long as it still stands.</summary>
        protected virtual void Move(BridgePiece p, float dt, float me, float height)
        {
            if (p.kind == BridgePieceKind.Censer) Swing(p, dt);
            else if (p.kind == BridgePieceKind.Crumble) Crumble(p, dt, me, height);
        }

        private void Crumble(BridgePiece p, float dt, float me, float height)
        {
            if (p.cracking < 0f)
            {
                if (Carrying || !funky.IsGrounded || Mathf.Abs(me - p.distance) > p.halfWidth + 0.4f || Mathf.Abs(height - p.top) > 0.25f) return;
                p.cracking = 0f;
            }
            p.cracking += dt;
            Shake(p);
            if (p.cracking < crackSeconds) return;
            Drop(p);
            GameEvents.SceneryBroken?.Invoke(World(p.distance, p.top));
        }

        /// <summary>Middle of the censer, seen from the way, after so many seconds.</summary>
        public Vector2 CenserAt(BridgePiece p, float seconds)
        {
            float angle = swingDegrees * Mathf.Deg2Rad * Mathf.Sin((seconds / swingSeconds + p.phase) * Mathf.PI * 2f);
            return new Vector2(p.distance + Mathf.Sin(angle) * chainLength, chainTop - Mathf.Cos(angle) * chainLength);
        }
        public Vector2 CenserIn(BridgePiece p, float seconds) => CenserAt(p, clock + seconds);

        private void Swing(BridgePiece p, float dt)
        {
            Vector2 at = CenserAt(p, clock), from = new Vector2(p.distance, chainTop);
            if (p.body != null) p.body.localPosition = PixelMath.Snap(new Vector3(at.x * direction, at.y, 0f));
            for (int i = 0; i < p.chain.Length; i++)
            {
                Vector2 link = Vector2.Lerp(from, at, (i + 0.5f) / p.chain.Length);
                p.chain[i].localPosition = PixelMath.Snap(new Vector3(link.x * direction, link.y, 0f));
            }
            p.forget -= dt;
            if (p.forget <= 0f) p.struck.Clear();
            if (Carrying || p.struck.Count > 0) return;
            Touch(CenserId, World(at.x, at.y), censerSize, p.struck);
            if (p.struck.Count > 0) p.forget = 1f;
        }

        protected void Touch(string id, Vector2 center, Vector2 size, HashSet<IDamageable> already)
        {
            DamageInfo hit = Blow(id, funky.Vitals);
            hit.Knockback = 4f;
            // The push always goes along the way, never back to the collapse.
            BossHits.Strike(center, size, hit, center - new Vector2(direction * 100f, 0f), already);
        }

        // ---------------------------------------------------------------- stones from above

        private sealed class Falling { public SpriteRenderer view; public float speed; public bool used; }
        private readonly List<Falling> loose = new List<Falling>();
        private float nextStone;

        /// <summary>What hung above comes down along the edge, so the danger is seen in the nave as well, where the floor stays.</summary>
        private void TickRubble(float dt)
        {
            if (rubble == null || rubble.Length == 0) return;
            nextStone -= dt;
            if (nextStone <= 0f)
            {
                nextStone = 0.08f;
                Falling free = loose.Find(f => !f.used);
                if (free == null && loose.Count < 20)
                {
                    free = new Falling { view = new GameObject("Stone").AddComponent<SpriteRenderer>() };
                    free.view.transform.SetParent(transform, false);
                    loose.Add(free);
                }
                if (free != null)
                {
                    free.used = free.view.enabled = true;
                    free.speed = 0f;
                    free.view.sprite = rubble[UnityEngine.Random.Range(0, rubble.Length)];
                    free.view.sortingOrder = UnityEngine.Random.value < 0.3f ? 13 : 7;
                    free.view.transform.rotation = Quaternion.Euler(0f, 0f, 90f * UnityEngine.Random.Range(0, 4));
                    free.view.transform.position = World(Edge + UnityEngine.Random.Range(-2.6f, 0.9f), 10.6f);
                }
            }
            foreach (Falling f in loose)
            {
                if (!f.used) continue;
                f.speed += dropGravity * dt;
                f.view.transform.position += Vector3.down * f.speed * dt;
                if (f.view.transform.position.y > floor - Gone) continue;
                f.used = f.view.enabled = false;
            }
        }

        private readonly List<Falling> puffs = new List<Falling>();
        private float nextPuff;
        private const float PuffSeconds = 0.55f;

        /// <summary>Dust stands over the edge like a wall. It is the first thing one sees of the collapse.</summary>
        private void TickDust(float dt)
        {
            if (dust == null || dust.Length == 0) return;
            nextPuff -= dt;
            if (nextPuff <= 0f)
            {
                nextPuff = 0.05f;
                Falling free = puffs.Find(f => !f.used);
                if (free == null && puffs.Count < 16)
                {
                    free = new Falling { view = new GameObject("Dust").AddComponent<SpriteRenderer>() };
                    free.view.transform.SetParent(transform, false);
                    free.view.sortingOrder = 12;
                    puffs.Add(free);
                }
                if (free != null)
                {
                    free.used = free.view.enabled = true;
                    free.speed = 0f;   // its age
                    free.view.flipX = UnityEngine.Random.value < 0.5f;
                    float height = UnityEngine.Random.value;
                    free.view.transform.position = World(Edge + crumbling * 0.5f + UnityEngine.Random.Range(-1.8f, 0.5f) - height, -0.6f + 3.4f * height * height);
                }
            }
            foreach (Falling f in puffs)
            {
                if (!f.used) continue;
                f.speed += dt;
                f.view.transform.position += Vector3.up * 1.4f * dt;
                if (f.speed >= PuffSeconds) { f.used = f.view.enabled = false; continue; }
                f.view.sprite = dust[Mathf.Min(dust.Length - 1, (int)(f.speed / PuffSeconds * dust.Length))];
            }
        }

        // ---------------------------------------------------------------- the owl

        /// <summary>He glides along, gets ahead when a quiet slab comes, and dives across it. The glint tells when, as always.</summary>
        private void TickOwl(float dt, float me)
        {
            flightTime += dt;
            switch (flight)
            {
                case Flight.Beside:
                    // Up beside and a little behind him, never quite still.
                    Fly(World(me - 2.4f + 1.6f * Mathf.Sin(clock * 0.7f), flyHeight + 0.45f * Mathf.Sin(clock * 2.1f)), dt);
                    owl.Carry(owlAt, "glide", direction);
                    // A dive he flew past while he was carried is over.
                    while (nextDive < dives.Count && me > dives[nextDive] + 1.5f) nextDive++;
                    if (nextDive < dives.Count && !Carrying && me >= dives[nextDive] - diveLead)
                    {
                        Into(Flight.Ahead);
                        GameEvents.BossTelegraph?.Invoke(owl.gameObject, EmoOwlBoss.MidnightWaltz, 0.9f);
                    }
                    return;
                case Flight.Ahead:
                    Fly(World(me + diveAhead, diveHeight), dt);
                    owl.Carry(owlAt, "telegraph_" + EmoOwlBoss.MidnightWaltz, -direction);
                    if (Carrying || me > dives[nextDive] + 4f) { nextDive++; Into(Flight.Beside); return; }
                    if (me < dives[nextDive] || flightTime < 0.5f || Along(owlAt.x) < me + 5f) return;
                    nextDive++;
                    Into(Flight.Glint);
                    diveFrom = owlAt;
                    GameEvents.BossGlint?.Invoke(owl.gameObject, owlAt + new Vector2(-direction * 0.9f, 1.5f), EmoOwlBoss.Glint);
                    return;
                case Flight.Glint:
                    owl.Carry(owlAt, null, -direction);
                    if (flightTime < EmoOwlBoss.Glint) return;
                    // Aimed at where Funky will be when he crosses.
                    float cross = Mathf.Min(me + pace * diveSeconds * 0.5f, Along(diveFrom.x) - 2f);
                    diveThrough = World(cross, 0f);
                    diveTo = World(cross - 8f, flyHeight);
                    met.Clear();
                    Into(Flight.Dive);
                    GameEvents.AttackActive?.Invoke(owl.gameObject, EmoOwlBoss.MidnightWaltz, owlAt + new Vector2(0f, 0.8f), -direction);
                    return;
                case Flight.Dive:
                    float t = Mathf.Clamp01(flightTime / diveSeconds);
                    Vector2 pull = diveThrough * 2f - (diveFrom + diveTo) * 0.5f;
                    owlAt = (1f - t) * (1f - t) * diveFrom + 2f * t * (1f - t) * pull + t * t * diveTo;
                    owlAt.y = Mathf.Max(owlAt.y, floor);
                    owl.Carry(owlAt, "glide", -direction);
                    if (!Carrying) Touch(DiveId, owlAt + new Vector2(0f, 0.8f), diveSize, met);
                    if (t >= 1f) Into(Flight.Beside);
                    return;
            }
        }

        private void Into(Flight next) { flight = next; flightTime = 0f; }

        /// <summary>Quick when he is far away, soft when he arrives.</summary>
        private void Fly(Vector2 to, float dt)
        {
            Vector2 way = to - owlAt;
            float far = way.magnitude;
            owlAt = far < 0.001f ? to : owlAt + way / far * Mathf.Min(far * Mathf.Min(1f, 6f * dt), (flySpeed + funky.tuning.runSpeed * funky.Rush) * dt);
        }
    }
}

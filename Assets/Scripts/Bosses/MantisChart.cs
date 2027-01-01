using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The pictures of the chart. Strips of eight are sorted by number, number one first.</summary>
    [Serializable]
    public class MantisChartArt
    {
        public Sprite[] body = new Sprite[0], cap = new Sprite[0], capLit = new Sprite[0], capLitDown = new Sprite[0], plate = new Sprite[0];
        [Tooltip("0 to 3 up, 4 to 7 down.")] public Sprite[] marker = new Sprite[0];
    }

    [Serializable]
    public class MantisChartBar
    {
        public Rigidbody2D root;
        public Collider2D solid;
        [Tooltip("Holds all pictures of the bar.")] public Transform look;
        public SpriteRenderer cap, plate, marker;
        public SpriteRenderer[] rows = new SpriteRenderer[0];
    }

    /// <summary>
    /// Act 6: eight bars come out of the floor and he sits on number one. Climb up and hit him, three times. The chart moves the
    /// bars and carries whoever stands on them; the boss only ticks it. When he stops doing that, for whatever reason, it sinks
    /// back into the floor by itself.
    /// </summary>
    public class MantisChart : MantisGimmick
    {
        public const string RecordId = MainstreamMantisBoss.NumberOne + "_skull";
        private const int Columns = MantisChartRules.Columns;

        public MantisChartArt art = new MantisChartArt();
        public MantisChartBar[] bars = new MantisChartBar[0];
        [Tooltip("Close the gaps between the outer bars and the walls.")] public Collider2D[] edges = new Collider2D[0];

        [Header("Rounds")]
        public int hitsNeeded = 3;
        public float limitSeconds = 30f;
        [Tooltip("Lit caps and arrows before anything moves.")] public float warnSeconds = 0.8f;
        [Tooltip("Seconds in which the whole chart changes.")] public float moveSeconds = 1.2f;
        public float sinkSeconds = 1f;
        [Tooltip("The third hit: he falls off his records, then off the chart.")] public float fallSeconds = 0.88f, tumbleSeconds = 0.55f;
        [Tooltip("How high he leaps over the chart.")] public float leapHeight = 1.4f;
        [Tooltip("Where a blow finds him while he sits on his records. The offset is seen from his feet when he looks to the right.")] public Vector2 seatedSize = new Vector2(1.6f, 3.6f), seatedMiddle = new Vector2(-0.3f, 1.8f);

        [Header("Surge: every bar but his goes somewhere else")]
        [Tooltip("Seconds of rest before the next one is announced.")] public float surgeEvery = 2f;
        public float surgeSeconds = 0.7f;

        [Header("Records")]
        [Tooltip("Seconds between two throws, by hits taken.")] public float[] recordEvery = { 1.5f, 1.13f, 0.87f };
        [Tooltip("Share of the attack's damage. Thirty seconds without a step cost about half of the health.")] public float recordShare = 0.67f;
        [Tooltip("For each growth level: how much sooner the next record and the next surge come, and how much faster records roll.")] public float grownSooner = 0.15f, grownFaster = 0.08f;
        public float firstRecord = 0.43f, recordWarning = 0.7f, recordSpeed = 5.5f, recordGravity = 30f, recordHop = 0.9f, recordSize = 0.8f, recordLife = 6f, recordKnockback = 4f;
        [Tooltip("Whoever is this close to him gets no record.")] public float recordSpares = 2f;
        public Vector2 hand = new Vector2(1.2f, 2.9f);

        private enum Phase { Hidden, Warning, Moving, Sitting, Falling, Tumbling, Sinking }

        private sealed class Record
        {
            public BossHazard hazard;
            public Vector2 at, velocity;
            public float wait, gravity;
            public bool glinted;
        }

        private readonly List<Record> records = new List<Record>();
        private readonly float[] heights = new float[Columns], from = new float[Columns], to = new float[Columns], before = new float[Columns];
        private readonly int[] ranks = new int[Columns], moves = new int[Columns];
        private int[] goal = MantisChartRules.Layouts[0];
        private MainstreamMantisBoss boss;
        private BossAttackDefinition attack;
        private GameObject funky;
        private BoxCollider2D hisBox;
        private Vector2 standingSize, standingMiddle;
        private Rigidbody2D funkyBody;
        private Collider2D funkyBox;
        private System.Random rng;
        private Phase phase = Phase.Hidden;
        private float clock, phaseTime, nextRecord, nextSurge, surgeTime, arrowTime;
        private const float Rest = 0.015f;
        private int seat, lastSeat = -1;
        private Vector2 leapFrom;
        private bool finished, surging;
        // Pictures between two physics steps.
        private Transform funkyLook, hisLook;
        private Vector3 funkyRest, hisRest;
        private Vector2 hisBefore;
        private float lifted;

        public int Hits { get; private set; }
        public override bool Finished => finished;
        /// <summary>He sits up there and a blow counts.</summary>
        public bool IsOpen => phase == Phase.Sitting;
        public bool IsShown => phase != Phase.Hidden;
        public int Seat => seat;
        public int Rank(int column) => ranks[column];
        public float Height(int column) => heights[column];
        /// <summary>1 it is about to rise or rising, -1 the other way, 0 it stays.</summary>
        public int Moves(int column) => moves[column];
        /// <summary>Bars move right now, not only announced.</summary>
        public bool IsMoving => phase == Phase.Moving || phase == Phase.Sinking || surging && surgeTime >= warnSeconds;
        public int RecordCount => records.Count;
        public Vector2 RecordAt(int index) => records[index].at;
        public Vector2 RecordVelocity(int index) => records[index].wait > 0f ? Vector2.zero : records[index].velocity;

        private float Wait => 1f - grownSooner * boss.GrowthLevel;
        private Vector2 Home => transform.position;
        public float XOf(int column) => Home.x + MantisChartRules.CenterOf(column);
        private int ColumnAt(float x) => MantisChartRules.ColumnAt(x - Home.x);
        private float FunkyX => funky != null ? funky.transform.position.x : boss.Position.x;

        // ---------------------------------------------------------------- called by the boss

        private void Awake()
        {
            if (phase == Phase.Hidden) Hide();
        }

        private void OnDisable() => Hide();

        public override void Begin(MainstreamMantisBoss who)
        {
            Hide();
            boss = who;
            boss.StateChanged += OnBossState;
            attack = boss.definition.FindAttack(MainstreamMantisBoss.NumberOne);
            rng = new System.Random(boss.seed != 0 ? boss.seed : Environment.TickCount);
            funky = GameObject.FindGameObjectWithTag("Player");
            funkyBody = funky != null ? funky.GetComponent<Rigidbody2D>() : null;
            PlayerController player = funky != null ? funky.GetComponent<PlayerController>() : null;
            funkyBox = player != null ? player.bodyCollider : null;
            clock = 0f;
            Hits = 0;
            finished = false;
            lastSeat = -1;
            hisBox = boss.GetComponent<BoxCollider2D>();
            funkyLook = player != null && player.spriteRenderer != null && player.spriteRenderer.transform != funky.transform ? player.spriteRenderer.transform : null;
            if (funkyLook != null) funkyRest = funkyLook.localPosition;
            hisLook = boss.spriteRenderer != null && boss.spriteRenderer.transform != boss.transform ? boss.spriteRenderer.transform : null;
            if (hisLook != null) hisRest = hisLook.localPosition;
            hisBefore = boss.Position;
            lifted = 0f;
            if (hisBox != null) { standingSize = hisBox.size; standingMiddle = hisBox.offset; }
            Array.Clear(heights, 0, Columns);
            Array.Clear(before, 0, Columns);
            foreach (MantisChartBar bar in bars) bar.root.gameObject.SetActive(true);
            Reshuffle();
            Place();
            Draw();
        }

        public override void Tick(float dt)
        {
            if (boss == null || dt <= 0f) return;
            hisBefore = boss.Position;
            lifted = 0f;
            if (finished) { Array.Copy(heights, before, Columns); return; }
            clock += dt;
            phaseTime += dt;
            arrowTime += dt;
            CloseEdges(dt);
            Array.Copy(heights, before, Columns);
            switch (phase)
            {
                case Phase.Warning:
                    if (phaseTime >= warnSeconds)
                    {
                        Stand();
                        leapFrom = boss.Position;
                        Into(Phase.Moving);
                    }
                    break;
                case Phase.Moving: TickMove(); break;
                case Phase.Sitting:
                    TickSurge(dt);
                    TickThrow(dt);
                    break;
                case Phase.Falling:
                    if (phaseTime < fallSeconds) break;
                    Stand();
                    leapFrom = boss.Position;
                    Into(Phase.Tumbling);
                    break;
                case Phase.Tumbling: TickTumble(); break;
            }
            Place();
            CarryFunky();
            if (phase == Phase.Sitting) Seated("throne");
            TickRecords(dt);
            Draw();
            if (clock >= limitSeconds) finished = true;
        }

        public override void Struck(in DamageInfo hit)
        {
            // The rest of the same move, an echo or a blow at him in the air is only a blow.
            if (!IsOpen || hit.Echo) return;
            Hits++;
            ClearRecords();
            if (Hits < hitsNeeded)
            {
                Reshuffle();
                Seated("throne_hit");
                return;
            }
            Settle();
            Into(Phase.Falling);
            Seated("throne_fall");
        }

        /// <summary>He was beaten, the fight was stopped, or the act is over: whatever comes, the floor becomes a floor again.</summary>
        private void OnBossState(BossState next)
        {
            if (next == BossState.Attacking || phase == Phase.Hidden) return;
            Forget();
            ClearRecords();
            surging = false;
            Array.Clear(moves, 0, Columns);
            Array.Copy(heights, from, Columns);
            Into(Phase.Sinking);
        }

        private void FixedUpdate()
        {
            if (phase == Phase.Hidden) return;
            if (phase != Phase.Sinking)
            {
                if (boss == null) Hide();
                return;
            }
            Sink(Time.fixedDeltaTime);
        }

        /// <summary>One step on the way back into the floor.</summary>
        public void Sink(float dt)
        {
            if (phase != Phase.Sinking) return;
            phaseTime += dt;
            Array.Copy(heights, before, Columns);
            float share = Mathf.SmoothStep(0f, 1f, phaseTime / Mathf.Max(0.01f, sinkSeconds));
            for (int i = 0; i < Columns; i++) heights[i] = from[i] * (1f - share);
            Place();
            CarryFunky();
            Draw();
            if (phaseTime >= sinkSeconds) Hide();
        }

        private void Into(Phase next)
        {
            phase = next;
            phaseTime = 0f;
        }

        private void Forget()
        {
            if (boss is object) boss.StateChanged -= OnBossState;
            Stand();
            hisBox = null;
            if (hisLook != null) hisLook.localPosition = hisRest;
            hisLook = null;
        }

        private void Hide()
        {
            Forget();
            ClearRecords();
            if (funkyLook != null) funkyLook.localPosition = funkyRest;
            funkyLook = null;
            boss = null;
            surging = false;
            Array.Clear(heights, 0, Columns);
            Array.Clear(moves, 0, Columns);
            foreach (MantisChartBar bar in bars) if (bar.root != null) bar.root.gameObject.SetActive(false);
            foreach (Collider2D edge in edges) if (edge != null) edge.enabled = false;
            Into(Phase.Hidden);
        }

        // ---------------------------------------------------------------- the bars

        /// <summary>New numbers for everybody. First they light up, then they go there.</summary>
        private void Reshuffle()
        {
            surging = false;
            goal = MantisChartRules.Pick(rng, ColumnAt(FunkyX), lastSeat);
            seat = MantisChartRules.Leader(goal);
            for (int i = 0; i < Columns; i++) Send(i, MantisChartRules.HeightOf(goal[i]));
            arrowTime = 0f;
            Into(Phase.Warning);
        }

        private void Send(int column, float height)
        {
            from[column] = heights[column];
            to[column] = height;
            moves[column] = Mathf.Abs(height - heights[column]) < 0.01f ? 0 : height > heights[column] ? 1 : -1;
        }

        private void TickMove()
        {
            float share = Mathf.Clamp01(phaseTime / moveSeconds);
            Shift(share);
            var goalPoint = new Vector2(XOf(seat), Home.y + MantisChartRules.Top);
            Vector2 at = Vector2.Lerp(leapFrom, goalPoint, Mathf.SmoothStep(0f, 1f, share)) + new Vector2(0f, 4f * leapHeight * share * (1f - share));
            boss.Carry(at, Hits == 0 ? "phase" : "tumble", goalPoint.x >= leapFrom.x ? 1 : -1);
            if (share < 1f) return;
            Array.Clear(moves, 0, Columns);
            lastSeat = seat;
            nextRecord = firstRecord * Wait;
            nextSurge = surgeEvery * 0.6f * Wait;
            Into(Phase.Sitting);
        }

        private void Shift(float share)
        {
            float soft = Mathf.SmoothStep(0f, 1f, share);
            for (int i = 0; i < Columns; i++) heights[i] = Mathf.Lerp(from[i], to[i], soft);
        }

        private void TickSurge(float dt)
        {
            if (!surging)
            {
                nextSurge -= dt;
                if (nextSurge > 0f) return;
                nextSurge = surgeEvery * Wait;
                goal = MantisChartRules.Surge(rng, goal, ColumnAt(FunkyX));
                for (int i = 0; i < Columns; i++) Send(i, MantisChartRules.HeightOf(goal[i]));
                surging = true;
                surgeTime = arrowTime = 0f;
                return;
            }
            surgeTime += dt;
            if (surgeTime < warnSeconds) return;
            Shift(Mathf.Clamp01((surgeTime - warnSeconds) / surgeSeconds));
            if (surgeTime >= warnSeconds + surgeSeconds) Settle();
        }

        /// <summary>How high a bar will be so many seconds from now. A surge is announced longer than any record flies, so this holds.</summary>
        private float HeightIn(int column, float seconds) => !surging ? heights[column]
            : Mathf.Lerp(from[column], to[column], Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((surgeTime + seconds - warnSeconds) / surgeSeconds)));

        /// <summary>What was moving stays where it is announced to go only if it is there already.</summary>
        private void Settle()
        {
            surging = false;
            Array.Clear(moves, 0, Columns);
        }

        /// <summary>Puts the bars where they belong.</summary>
        private void Place()
        {
            MantisChartRules.Rank(heights, goal, ranks);
            for (int i = 0; i < bars.Length; i++)
            {
                Vector2 at = new Vector2(XOf(i), Home.y + heights[i]);
                bars[i].root.position = at;
                bars[i].root.transform.position = at;
            }
        }

        /// <summary>
        /// Bars, he and whoever is carried are put into place in physics steps, and Unity only smooths what moves by its own speed. So
        /// the pictures slide from step to step here. They are never further than one step behind the solid part.
        /// </summary>
        private void LateUpdate()
        {
            if (phase == Phase.Hidden) return;
            float share = Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            for (int i = 0; i < bars.Length; i++)
                if (bars[i].look != null) bars[i].look.localPosition = new Vector3(0f, (before[i] - heights[i]) * (1f - share), 0f);
            if (funkyLook != null) funkyLook.localPosition = funkyRest + new Vector3(0f, -lifted * (1f - share), 0f);
            if (hisLook != null) hisLook.localPosition = hisRest + (Vector3)((hisBefore - boss.Position) * (1f - share));
        }

        // ---------------------------------------------------------------- Funky

        /// <summary>
        /// Bars are moved by hand, so whoever stands on one is moved by the same step. A bar that comes up under his feet lifts him.
        /// </summary>
        private void CarryFunky()
        {
            lifted = 0f;
            if (funkyBody == null || funkyBox == null) return;
            Bounds b = funkyBox.bounds;
            float feet = b.min.y - Home.y, old = float.NegativeInfinity, now = float.NegativeInfinity;
            for (int i = 0; i < Columns; i++)
            {
                float overlap = Mathf.Min(b.max.x, XOf(i) + MantisChartRules.Width * 0.5f) - Mathf.Max(b.min.x, XOf(i) - MantisChartRules.Width * 0.5f);
                // Beside a bar he only touches it. This deep inside of one he has to get out, upwards.
                bool under = overlap > 0.05f && before[i] <= feet + 0.15f, inside = overlap > 0.25f;
                if (!under && !inside) continue;
                if (under) old = Mathf.Max(old, before[i]);
                now = Mathf.Max(now, heights[i]);
            }
            if (float.IsNegativeInfinity(now)) return;
            bool stands = feet - old < 0.12f && funkyBody.linearVelocity.y <= 0.2f;
            float by = stands && now - old < 0.5f ? now - old : feet < now ? now + Rest - feet : 0f;
            if (Mathf.Abs(by) < 0.0001f) return;
            lifted = by;
            funkyBody.position += new Vector2(0f, by);
            funky.transform.position += new Vector3(0f, by, 0f);
        }

        /// <summary>Nobody falls between the chart and the wall. If he stands there he is pushed onto the first bar.</summary>
        private void CloseEdges(float dt)
        {
            float left = Home.x + MantisChartRules.CenterOf(0) - MantisChartRules.Width * 0.5f, right = Home.x + MantisChartRules.CenterOf(Columns - 1) + MantisChartRules.Width * 0.5f;
            if (edges.Length < 2 || edges[0].enabled) return;
            if (funkyBody != null && funkyBox != null)
            {
                Bounds b = funkyBox.bounds;
                float by = b.min.x < left ? Mathf.Min(left + 0.02f - b.min.x, 12f * dt) : b.max.x > right ? Mathf.Max(right - 0.02f - b.max.x, -12f * dt) : 0f;
                if (by != 0f)
                {
                    funkyBody.position += new Vector2(by, 0f);
                    funky.transform.position += new Vector3(by, 0f, 0f);
                    return;
                }
            }
            foreach (Collider2D edge in edges) edge.enabled = true;
        }

        // ---------------------------------------------------------------- what he does up there

        private void Seated(string clip)
        {
            // The clip of a blow plays to its end before he sits still again.
            if (clip == "throne" && boss.animator != null && boss.animator.Current == "throne_hit" && !boss.animator.Finished) clip = null;
            boss.Carry(new Vector2(boss.Position.x, Home.y + heights[ColumnAt(boss.Position.x)]), clip, FunkyX >= boss.Position.x ? 1 : -1);
            if (hisBox == null) return;
            hisBox.size = seatedSize;
            hisBox.offset = new Vector2(seatedMiddle.x * boss.Facing, seatedMiddle.y);
        }

        private void Stand()
        {
            if (hisBox == null) return;
            hisBox.size = standingSize;
            hisBox.offset = standingMiddle;
        }

        /// <summary>Off his records, head over heels past the whole chart and down to the floor.</summary>
        private void TickTumble()
        {
            float share = Mathf.Clamp01(phaseTime / tumbleSeconds);
            boss.Carry(new Vector2(leapFrom.x + 3f * (seat >= Columns / 2 ? -1 : 1) * share, Mathf.Lerp(leapFrom.y, Home.y, share * share)), "tumble", 0);
            if (share >= 1f) finished = true;
        }

        private void TickThrow(float dt)
        {
            nextRecord -= dt;
            if (nextRecord > 0f || boss.hazards == null || attack == null) return;
            float away = FunkyX - boss.Position.x;
            if (Mathf.Abs(away) < recordSpares) return;
            nextRecord = (recordEvery.Length > 0 ? recordEvery[Mathf.Min(Hits, recordEvery.Length - 1)] : 3f) * Wait;
            int side = away > 0f ? 1 : -1;
            Vector2 at = boss.Position + new Vector2(hand.x * side, hand.y);
            float damage = attack.damage * recordShare;
            BossHazard hazard = boss.hazards.Spawn(new BossHazardSpec
            {
                Kind = BossHazardKind.Skull, Position = at, Size = Vector2.one * recordSize, ArmDelay = recordWarning, Life = recordLife, Flip = side < 0,
                Bounds = Rect.MinMaxRect(Home.x - 3f, Home.y - 3f, Home.x + 29f, Home.y + 20f),
                Hit = new DamageInfo
                {
                    AttackId = RecordId, Team = Team.Boss, Amount = damage, Knockback = recordKnockback, Hitstop = 0.05f, FromStage = true, Source = boss.gameObject,
                    Stagger = BossBlows.Stagger(boss.definition.id, damage, false)
                }
            });
            records.Add(new Record { hazard = hazard, at = at, wait = recordWarning, velocity = new Vector2(side * recordSpeed * (1f + grownFaster * boss.GrowthLevel), 0f) });
        }

        /// <summary>They hop from the middle of a bar to the middle of the next. No bar ever stands in their way: each hop knows how high it has to go.</summary>
        private void TickRecords(float dt)
        {
            for (int i = records.Count - 1; i >= 0; i--)
            {
                Record r = records[i];
                if (!r.hazard.InUse || r.hazard.Spec.Hit.AttackId != RecordId) { records.RemoveAt(i); continue; }
                if (r.wait > 0f)
                {
                    if (!r.glinted && r.wait <= MainstreamMantisBoss.Glint)
                    {
                        r.glinted = true;
                        GameEvents.BossGlint?.Invoke(boss.gameObject, boss.Position + new Vector2(boss.Facing * 0.3f, 2.9f), r.wait);
                    }
                    r.wait -= dt;
                    if (r.wait <= 0f) Throw(r);
                    continue;
                }
                Roll(r, dt);
                float x = r.at.x - Home.x, edge = MantisChartRules.CenterOf(0) - MantisChartRules.Width * 0.5f;
                if (x < edge || x > MantisChartRules.CenterOf(Columns - 1) + MantisChartRules.Width * 0.5f) { boss.hazards.Release(r.hazard); records.RemoveAt(i); continue; }
                r.hazard.CarryTo(r.at);
            }
        }

        /// <summary>From his hand over the next bar onto the second, or hard onto the next one if that is in the way.</summary>
        private void Throw(Record r)
        {
            int side = r.velocity.x > 0f ? 1 : -1, first = ColumnAt(r.at.x) + side, second = first + side;
            if (second >= 0 && second < Columns)
            {
                Aim(r, second, recordGravity);
                float edge = (XOf(first) + side * MantisChartRules.Width * 0.5f - r.at.x) / r.velocity.x;
                float low = r.at.y - Home.y - recordSize * 0.5f + r.velocity.y * edge - 0.5f * r.gravity * edge * edge;
                if (low > HeightIn(first, edge) + 0.1f) return;
            }
            Aim(r, first, recordGravity);
        }

        /// <summary>The upward speed that brings it down in the middle of this bar, wherever the bar is by then.</summary>
        private void Aim(Record r, int column, float gravity)
        {
            float time = (XOf(column) - r.at.x) / r.velocity.x, top = HeightIn(Mathf.Clamp(column, 0, Columns - 1), time);
            r.gravity = gravity;
            r.velocity.y = (Home.y + top + recordSize * 0.5f - r.at.y) / time + 0.5f * gravity * time;
        }

        private void Roll(Record r, float dt)
        {
            float radius = recordSize * 0.5f;
            r.velocity.y -= r.gravity * dt;
            r.at += r.velocity * dt;
            int here = ColumnAt(r.at.x);
            float top = heights[here];
            if (r.at.y - radius - Home.y > top) return;
            r.at.y = Home.y + top + radius;
            if (r.velocity.y > 0f) return;
            int next = here + (r.velocity.x > 0f ? 1 : -1);
            // Over the edge between the two with room to spare, and down in the middle: the higher the wall, the harder it bounces.
            float time = (XOf(next) - r.at.x) / r.velocity.x, edge = ((XOf(here) + XOf(next)) * 0.5f - r.at.x) / r.velocity.x, gravity = recordGravity;
            if (next >= 0 && next < Columns && edge > 0.02f)
            {
                float rise = HeightIn(next, time) - top, clear = Mathf.Max(HeightIn(next, edge), HeightIn(here, edge)) - top + recordHop;
                gravity = Mathf.Max(gravity, 2f * (clear - rise * edge / time) / (edge * (time - edge)));
            }
            Aim(r, next, gravity);
        }

        private void ClearRecords()
        {
            foreach (Record r in records)
                if (r.hazard != null && r.hazard.InUse && r.hazard.Spec.Hit.AttackId == RecordId && boss != null && boss.hazards != null) boss.hazards.Release(r.hazard);
            records.Clear();
        }

        // ---------------------------------------------------------------- pictures

        private void Draw()
        {
            int step = Mathf.FloorToInt(arrowTime * 10f) % 4;
            for (int i = 0; i < bars.Length; i++)
            {
                MantisChartBar bar = bars[i];
                int look = ranks[i] - 1;
                Show(bar.cap, moves[i] == 0 ? art.cap : moves[i] < 0 && art.capLitDown.Length > 0 ? art.capLitDown : art.capLit, look);
                Show(bar.plate, art.plate, look);
                // Only what sticks out of the floor.
                for (int k = 0; k < bar.rows.Length; k++)
                {
                    bar.rows[k].enabled = heights[i] - 1f - k > 0f;
                    Show(bar.rows[k], art.body, look);
                }
                bar.marker.enabled = moves[i] != 0;
                bar.marker.transform.localPosition = new Vector3(0f, funky != null && ColumnAt(FunkyX) == i ? MarkerOverFunky : MarkerHeight, 0f);
                Show(bar.marker, art.marker, (moves[i] < 0 ? 4 : 0) + step);
            }
        }

        private static void Show(SpriteRenderer view, Sprite[] frames, int index)
        {
            if (frames.Length > index) view.sprite = frames[index];
        }

        // ---------------------------------------------------------------- how it is put together

        private const int RowOrder = -12, CapOrder = -11, PlateOrder = -10, MarkerOrder = -4;   // the arrow stays behind the fighters
        private const float MarkerHeight = 0.95f, MarkerOverFunky = 2.7f;

        /// <summary>Builds the whole object, in the editor or in a test. The parent stands where the arena has its left end and its floor.</summary>
        public static MantisChart Assemble(Transform parent, Vector2 origin, MantisChartArt art)
        {
            var root = new GameObject("Number One chart");
            root.transform.SetParent(parent, false);
            root.transform.position = origin;
            var chart = root.AddComponent<MantisChart>();
            chart.art = art;
            chart.bars = new MantisChartBar[Columns];
            for (int i = 0; i < Columns; i++)
            {
                var go = new GameObject("Bar " + (i + 1)) { layer = BossHits.GroundLayer };
                go.transform.SetParent(root.transform, false);
                go.transform.localPosition = new Vector3(MantisChartRules.CenterOf(i), 0f, 0f);
                var body = go.AddComponent<Rigidbody2D>();
                body.bodyType = RigidbodyType2D.Kinematic;
                body.sleepMode = RigidbodySleepMode2D.NeverSleep;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(MantisChartRules.Width, MantisChartRules.Top + 1f);
                box.offset = new Vector2(0f, -box.size.y * 0.5f);
                Transform look = new GameObject("Look").transform;
                look.SetParent(go.transform, false);
                var bar = new MantisChartBar
                {
                    root = body, solid = box, look = look, rows = new SpriteRenderer[Mathf.CeilToInt(MantisChartRules.Top)],
                    cap = View(look, "Cap", null, CapOrder, Vector2.zero), plate = View(look, "Plate", null, PlateOrder, new Vector2(0f, -1.36f)),
                    marker = View(look, "Marker", null, MarkerOrder, new Vector2(0f, MarkerHeight))
                };
                for (int k = 0; k < bar.rows.Length; k++) bar.rows[k] = View(look, "Row " + k, null, RowOrder, new Vector2(0f, -1f - k));
                chart.bars[i] = bar;
            }
            float end = MantisChartRules.CenterOf(Columns - 1) + MantisChartRules.Width * 0.5f;
            chart.edges = new Collider2D[] { Edge(root.transform, "Edge left", MantisChartRules.First - MantisChartRules.Width * 0.5f - 0.5f), Edge(root.transform, "Edge right", end + 0.5f) };
            chart.Hide();
            return chart;
        }

        private static Collider2D Edge(Transform parent, string name, float x)
        {
            var go = new GameObject(name) { layer = BossHits.GroundLayer };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, 14f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1f, 32f);
            box.enabled = false;
            return box;
        }

        private static SpriteRenderer View(Transform parent, string name, Sprite sprite, int order, Vector2 at)
        {
            var view = new GameObject(name).AddComponent<SpriteRenderer>();
            view.transform.SetParent(parent, false);
            view.transform.localPosition = at;
            view.sprite = sprite;
            view.sortingOrder = order;
            return view;
        }
    }
}

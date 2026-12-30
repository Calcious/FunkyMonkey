using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>A press over a belt. It is open for most of the bar, warns with light, stamps on its beat, and is a wall while it is down.</summary>
    [Serializable]
    public class PlantPress
    {
        public float distance, beat;
        [Tooltip("Its lower edge is the pivot. Raised, coming, down.")] public SpriteRenderer head;
        public SpriteRenderer mark;
        [Tooltip("Links of the rod, from the head up.")] public SpriteRenderer[] rod;
        public BoxCollider2D solid;
        [NonSerialized] public float bottom;
        [NonSerialized] public bool stamped, open, gone, held;
        [NonSerialized] public readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
    }

    [Serializable]
    public class PlantTray
    {
        public Transform body;
        public Collider2D solid;
        [NonSerialized] public float at, top;
    }

    /// <summary>Trays on an endless chain over a pit. They come down at the far side, run toward Funky, and leave upward.</summary>
    [Serializable]
    public class PlantLine
    {
        public float from, to, low, high;
        public PlantTray[] trays;
        [NonSerialized] public bool gone;
    }

    /// <summary>
    /// Act 3 of Mainstream Mantis, the pressing plant. The rules of the owl's bridge hold (what follows adapts to him, a mistake costs a
    /// little and he is carried on), but here the machines close behind Funky, and the ground itself runs against him.
    /// Mantis rides on them, bored, and strikes himself only where the ground is quiet.
    /// </summary>
    public class PlantCourse : BridgeCourse
    {
        [Header("The machines that close")]
        public SpriteRenderer closer;
        public Sprite[] closerFrames;
        public float closerFps = 14f;

        [Header("Belts and presses")]
        public float push = PlantLayout.Push;
        public List<PlantPress> presses = new List<PlantPress>();
        public Sprite[] headFrames, markFrames, burstFrames;
        [Tooltip("Seconds from the start of the course to the first beat of a bar. The song starts with the trip, 0.55 s earlier, and its first beat is at 0.03 s.")] public float firstBeat = -0.52f;
        public float raised = 4.6f, dipped = 4.1f;
        [Tooltip("In beats after the stamp: it stays, then it is up again.")] public float stays = 0.7f, isUp = 1.5f;
        [Tooltip("In beats before the stamp: the light, then the fall.")] public float warns = 1.5f, falls = 0.25f;

        [Header("Trays")]
        public List<PlantLine> lines = new List<PlantLine>();
        public float traySpeed = 1.6f, traySpacing = 3.8f, trayHalf = 1.3f;
        [Tooltip("So close to the banks they go up and out of the way.")] public float trayTurn = 1.4f;

        [Header("Records")]
        public List<float> rollAt = new List<float>();
        public List<float> rollFrom = new List<float>(), drops = new List<float>();
        public Sprite[] rollFrames, fallFrames, dropMark;
        public float rollSpeed = 6.5f, rollSize = 0.8f;
        public Vector2 dropSize = new Vector2(0.9f, 1.1f);

        [Header("Mantis")]
        public List<float> strikes = new List<float>();
        public SpriteRenderer perch;
        public float perchHeight = 2.4f, perchAhead = 1f;
        public Vector2 strikeAt = new Vector2(3.2f, 1.55f), strikeSize = new Vector2(5.8f, 1.3f);

        public List<float> rests = new List<float>();

        protected override string FallId => "plant_fall";
        protected override string CollapseId => "plant_closer";
        private const string PressId = "plant_press", RecordId = "plant_record", StrikeId = "plant_strike";
        public const float Telegraph = 0.55f, StrikeFrom = 0.08f, StrikeTo = 0.26f;
        private const float StrikeSeconds = 0.4f, ReturnSeconds = 0.5f, Dive = 0.3f;

        /// <summary>A press has stamped here. For sound and shake.</summary>
        public static event Action<Vector2> Stamped;

        public int Stamps { get; private set; }
        public int Rolled { get; private set; }
        public int Dropped { get; private set; }
        public int Struck { get; private set; }

        // ---------------------------------------------------------------- time

        private const float Bar = PlantLayout.Bar;
        /// <summary>0 is the stamp, then beats until the next one at 4.</summary>
        public float BeatOf(PlantPress p, float later = 0f)
        {
            float b = (clock + later - firstBeat) / PlantLayout.Beat - p.beat;
            return b - Mathf.Floor(b / Bar) * Bar;
        }

        /// <summary>The lower edge of a press at a beat after its stamp.</summary>
        public float PressBottom(float beat)
        {
            if (beat < stays) return 0f;
            if (beat < isUp) return Mathf.SmoothStep(0f, raised, (beat - stays) / (isUp - stays));
            float left = Bar - beat;
            if (left > warns) return raised;
            if (left > falls) return Mathf.Lerp(raised, dipped, (warns - left) / 0.25f);
            return Mathf.Lerp(0f, dipped, left / falls);
        }

        /// <summary>Would his head be hit or his way be barred at this beat?</summary>
        public bool IsShut(float beat) => beat < isUp && PressBottom(beat) < 1.7f || Bar - beat < falls + 0.05f;

        // ---------------------------------------------------------------- start and end

        /// <summary>Tuned for this place: more room behind him, because he often has to wait, and a slower ride after a mistake.</summary>
        public PlantCourse()
        {
            comfortFirst = 5.4f;
            comfortLast = 4.8f;
            carrySpeed = 4.6f;
            crumbling = -0.5f;
            minSpeed = 1.6f;
        }

        private readonly Dictionary<BridgePiece, SpriteRenderer> views = new Dictionary<BridgePiece, SpriteRenderer>();
        private float slide, catchUp = -100f;
        private bool leaving;

        private void OnEnable() => GameEvents.TravelStarted += Withdraw;
        private void OnDisable() => GameEvents.TravelStarted -= Withdraw;

        /// <summary>The next ride starts out of the dock; the machines must not stick out into its shaft.</summary>
        private void Withdraw(PassageKind kind) => leaving = Finished;

        public override void Begin(PlayerController player, BossController boss, float goal)
        {
            base.Begin(player, boss, goal);
            at = from = boss.Position;
            Into(Act.Mount);
            foreach (BridgePiece p in pieces) if (p.body != null) views[p] = p.body.GetComponent<SpriteRenderer>();
            slide = 4f;
            leaving = letIn = false;
            if (closer != null) closer.enabled = true;
            if (perch != null) perch.enabled = true;
            foreach (PlantPress p in presses) Place(p, PressBottom(BeatOf(p)));
            foreach (PlantLine l in lines) MoveTrays(l);
        }

        protected override void Update()
        {
            base.Update();
            float dt = Time.deltaTime;
            TickBursts(dt);
            if (!Finished) return;
            // They come as far as the wall of the dock and stop there.
            clock += dt;
            Edge = leaving ? Edge - 9f * dt : Mathf.MoveTowards(Edge, length - 1.2f, 5f * dt);
            if (leaving && closer != null && Edge < length - 12f) closer.enabled = false;
            Close();
        }

        protected override void Finish()
        {
            base.Finish();
            foreach (PlantPress p in presses) End(p);
            foreach (Record r in records) r.Hide();
            records.Clear();
            if (perch != null) perch.enabled = false;
        }

        public override float SafeAfter(float distance)
        {
            foreach (float r in rests) if (r > distance + 0.5f) return r;
            return Goal + 0.2f;
        }

        /// <summary>The machines never pass him while he is carried; they come along behind.</summary>
        protected override void CatchUp(float to) => catchUp = to;

        // ---------------------------------------------------------------- every frame

        protected override void TickBoss(float dt, float me)
        {
            float height = funky.transform.position.y - floor;
            if (Carrying) Edge = Mathf.Max(Edge, Mathf.Min(catchUp, me - 1.5f));
            BridgeSpan under = spans.Find(s => me >= s.from && me <= s.to);
            bool belt = under != null && under.push > 0f;
            // What follows is as fast as he can be on this ground.
            speed = Mathf.MoveTowards(speed, funky.tuning.runSpeed - (belt ? push : 0f), 8f * dt);
            if (belt && !Carrying && funky.IsGrounded && height < 0.2f) Shift(new Vector2(-direction * push * dt, 0f));
            foreach (PlantPress p in presses) Tick(p, me);
            foreach (PlantLine l in lines) Tick(l, me, height);
            TickRecords(dt, me);
            slide = Mathf.MoveTowards(slide, 0f, 6f * dt);
            Close();
            TickMantis(dt, me);
        }

        private void Close()
        {
            if (closer == null) return;
            // Column 264 of 288 is where the jaws bite.
            closer.transform.position = PixelMath.Snap(World(Edge - slide + 0.3f - 3.75f, 4f));
            if (closerFrames != null && closerFrames.Length > 0) closer.sprite = closerFrames[(int)(clock * closerFps) % closerFrames.Length];
        }

        /// <summary>The belts run. Everything else on the way stands still.</summary>
        protected override void Move(BridgePiece p, float dt, float me, float height)
        {
            if (p.kind != BridgePieceKind.Slab || p.frames == null || p.frames.Length == 0) return;
            // Two pixels a picture: 16 of them are one unit.
            if (views.TryGetValue(p, out SpriteRenderer view)) view.sprite = p.frames[(int)(clock * push * 16f) % p.frames.Length];
        }

        // ---------------------------------------------------------------- presses

        private void End(PlantPress p)
        {
            p.gone = true;
            if (p.solid != null) p.solid.enabled = false;
        }

        private void Place(PlantPress p, float bottom)
        {
            p.bottom = bottom;
            if (p.head == null) return;
            Vector3 way = new Vector3(p.distance * direction, bottom, 0f);
            p.head.transform.localPosition = PixelMath.Snap(way);
            for (int i = 0; i < p.rod.Length; i++)
            {
                p.rod[i].transform.localPosition = PixelMath.Snap(way + new Vector3(0f, 2.4f + i, 0f));
                p.rod[i].enabled = bottom + 2.4f + i < 7f;   // above that it is inside of the frame
            }
        }

        private bool letIn;

        private void Show(PlantPress p, int look)
        {
            if (p.head != null && headFrames.Length > look) p.head.sprite = headFrames[look];
            if (p.mark != null && markFrames.Length > look) p.mark.sprite = markFrames[look];
        }

        /// <summary>Asked when its light would come on: is he under it, or at it, while it is down?</summary>
        private bool MeetsRunner(PlantPress p, float me)
        {
            const float room = 0.8f;
            if (me > p.distance + PlantLayout.PressHalf + room) return false;
            float left = Bar - BeatOf(p), from = (left - falls) * PlantLayout.Beat, to = (left + isUp) * PlantLayout.Beat;
            return AfterRunning(me, to) > p.distance - PlantLayout.PressHalf - room && AfterRunning(me, from) < p.distance + PlantLayout.PressHalf + room;
        }

        /// <summary>Where he is after so many seconds of running, the belt under his feet included.</summary>
        private float AfterRunning(float me, float seconds)
        {
            float pace = funky.tuning.runSpeed;
            foreach (BridgeSpan s in spans)
            {
                if (s.push <= 0f || s.to < me) continue;
                float until = Mathf.Max(0f, s.from - me) / pace;
                return seconds <= until ? me + seconds * pace : Mathf.Max(me, s.from) + (seconds - until) * (pace - push);
            }
            return me + seconds * pace;
        }

        private void Tick(PlantPress p, float me)
        {
            if (p.gone) return;
            if (Edge > p.distance + PlantLayout.PressHalf) { End(p); return; }
            float beat = BeatOf(p), before = p.bottom, left = Bar - beat;
            // The first one lets him in: once, it leaves out the stamp that would meet whoever simply runs, and comes down behind him instead.
            if (!letIn && p == presses[0] && left < warns && !p.held && MeetsRunner(p, me)) p.held = letIn = true;
            if (p.held && beat >= isUp && left > warns) p.held = false;
            if (p.held) { Place(p, raised); Show(p, 0); p.stamped = false; if (p.solid != null) p.solid.enabled = false; return; }
            Place(p, PressBottom(beat));
            bool falling = left < falls, down = beat < stays;
            int look = down ? PresentationSettings.ReducedFlashing ? 1 : 2 : left < warns ? 1 : 0;   // calm: no white blaze on every stamp
            Show(p, look);
            bool near = Mathf.Abs(me - p.distance) < PlantLayout.PressHalf + 0.4f;
            if (falling) p.stamped = false;
            if (!p.stamped && (falling || down) && !Carrying)
            {
                // All it has passed since the last frame, or a slow frame would let him through.
                float top = Mathf.Max(before, p.bottom) + 1f;
                Touch(PressId, World(p.distance, (top + p.bottom) * 0.5f), new Vector2(PlantLayout.PressHalf * 2f - 0.3f, top - p.bottom), p.struck);
            }
            if (down && !p.stamped)
            {
                p.stamped = true;
                p.open = near;   // whoever slipped through is not locked in
                p.struck.Clear();
                if (Mathf.Abs(me - p.distance) < 16f)
                {
                    Stamps++;
                    Vector2 foot = World(p.distance, 0f);
                    Burst(foot);
                    Stamped?.Invoke(foot);
                }
            }
            if (p.solid == null) return;
            bool shut = down && !p.open && !Carrying || p.solid.enabled && beat < isUp && p.bottom < 1.7f && !Carrying;
            if (shut && !p.solid.enabled && near) { p.open = true; shut = false; }
            if (p.solid.enabled != shut) p.solid.enabled = shut;
        }

        // ---------------------------------------------------------------- trays

        /// <summary>Where a tray hangs after so many seconds: distance and top.</summary>
        public Vector2 TrayAt(PlantLine l, int i, float seconds)
        {
            float loop = traySpacing * l.trays.Length, run = seconds * traySpeed + i * traySpacing;
            float along = l.to + trayHalf + 0.5f - (run - Mathf.Floor(run / loop) * loop);
            float inside = Mathf.Min(along - l.from, l.to - along);
            float up = Mathf.Clamp01((trayTurn - inside) / (trayTurn + trayHalf));
            return new Vector2(along, (i % 2 == 0 ? l.low : l.high) + 9f * up * up);
        }
        /// <summary>So many trays that the chain never shows a hole.</summary>
        public int TraysFor(float width) => Mathf.CeilToInt((width + 2f * trayHalf + 1f) / traySpacing * 0.5f) * 2;
        public Vector2 TrayIn(PlantLine l, int i, float seconds) => TrayAt(l, i, clock + seconds);

        private void MoveTrays(PlantLine l)
        {
            for (int i = 0; i < l.trays.Length; i++)
            {
                PlantTray t = l.trays[i];
                Vector2 to = TrayAt(l, i, clock);
                t.at = to.x;
                t.top = to.y;
                if (t.body != null) t.body.localPosition = new Vector3(to.x * direction, to.y, 0f);
            }
        }

        private void Tick(PlantLine l, float me, float height)
        {
            if (l.gone) return;
            if (Edge > l.to)
            {
                l.gone = true;
                foreach (PlantTray t in l.trays) if (t.body != null) t.body.gameObject.SetActive(false);
                return;
            }
            PlantTray on = null;
            Vector2 was = default;
            if (!Carrying && funky.IsGrounded)
                foreach (PlantTray t in l.trays)
                    if (Mathf.Abs(me - t.at) < trayHalf + 0.35f && Mathf.Abs(height - t.top) < 0.3f) { on = t; was = new Vector2(t.at, t.top); }
            MoveTrays(l);
            if (on == null || Mathf.Abs(on.at - was.x) > 1f) return;
            Shift(new Vector2((on.at - was.x) * direction, on.top - was.y));
        }

        // ---------------------------------------------------------------- records

        private sealed class Record
        {
            public SpriteRenderer view, mark;
            public float at, height, land = -1f, sinking;
            public bool rolls, used;
            public readonly HashSet<IDamageable> met = new HashSet<IDamageable>();
            public void Hide()
            {
                used = true;
                if (view != null) view.enabled = false;
                if (mark != null) mark.enabled = false;
            }
        }
        private readonly List<Record> records = new List<Record>();
        private int nextRoll, nextDrop;

        /// <summary>What comes toward him: distance, height, and seconds until it lands (less than 0 if it rolls). For the pilot of the tests.</summary>
        public IEnumerable<(float at, float height, float lands)> Records()
        {
            foreach (Record r in records) if (!r.used) yield return (r.at, r.height, r.rolls ? -1f : r.land - clock);
        }

        private SpriteRenderer Picture(string name, Sprite sprite, int order)
        {
            var view = new GameObject(name).AddComponent<SpriteRenderer>();
            view.transform.SetParent(transform, false);
            view.sprite = sprite;
            view.sortingOrder = order;
            return view;
        }

        private static Sprite First(Sprite[] frames) => frames != null && frames.Length > 0 ? frames[0] : null;

        private void TickRecords(float dt, float me)
        {
            // He was carried past it: then it does not come any more.
            while (nextRoll < rollAt.Count && me > rollAt[nextRoll] + 2f) nextRoll++;
            if (nextRoll < rollAt.Count && !Carrying && me >= rollAt[nextRoll])
            {
                records.Add(new Record { rolls = true, at = rollFrom[nextRoll++], height = 0.85f, view = Picture("Rolling record", First(rollFrames), 11) });
                Rolled++;
            }
            while (nextDrop < drops.Count && me > drops[nextDrop] + 2f) nextDrop++;
            if (nextDrop < drops.Count && !Carrying && me >= drops[nextDrop])
            {
                // Where he will be on the next beats if he just runs on.
                float start = drops[nextDrop++];
                for (int i = 2; i <= 4; i++)
                {
                    float seconds = i * PlantLayout.Beat;
                    records.Add(new Record
                    {
                        at = start + funky.tuning.runSpeed * seconds, height = 12f, land = clock + seconds,
                        view = Picture("Falling record", First(fallFrames), 11), mark = Picture("Drop mark", First(dropMark), 8)
                    });
                    Dropped++;
                }
            }
            foreach (Record r in records)
            {
                if (r.used) continue;
                if (r.rolls) Roll(r, dt); else Fall(r);
            }
            records.RemoveAll(r => r.used);
        }

        private void Roll(Record r, float dt)
        {
            r.at -= rollSpeed * dt;
            bool ground = spans.Exists(s => r.at >= s.from && r.at <= s.to);
            if (!ground || r.sinking > 0f) { r.sinking += dropGravity * dt; r.height -= r.sinking * dt; }
            if (r.at < Edge - 1f || r.height < -6f) { r.Hide(); return; }
            r.view.transform.position = PixelMath.Snap(World(r.at, r.height));
            Turn(r, rollFrames, 14f);
            if (!Carrying) Touch(RecordId, World(r.at, r.height), new Vector2(rollSize, rollSize), r.met);
        }

        private void Fall(Record r)
        {
            float left = r.land - clock;
            r.mark.transform.position = World(r.at, 0f);
            if (dropMark != null && dropMark.Length > 1) r.mark.sprite = dropMark[left < 0.4f ? 1 : 0];
            float t = Mathf.Clamp01(left / 0.5f);
            r.height = 0.55f + 11f * (1f - (1f - t) * (1f - t));
            r.view.transform.position = PixelMath.Snap(World(r.at, r.height));
            Turn(r, fallFrames, 18f);
            if (left > 0.05f) return;
            if (!Carrying) Touch(RecordId, World(r.at, dropSize.y * 0.5f), dropSize, r.met);
            if (left > 0f) return;
            r.Hide();
            GameEvents.SceneryBroken?.Invoke(World(r.at, 0.3f));
        }

        private void Turn(Record r, Sprite[] frames, float fps)
        {
            if (frames != null && frames.Length > 0) r.view.sprite = frames[(int)(clock * fps) % frames.Length];
        }

        // ---------------------------------------------------------------- the burst under a press

        private sealed class Puff { public SpriteRenderer view; public float age = 9f; }
        private readonly List<Puff> steam = new List<Puff>();
        private const float BurstFps = 18f;

        private void Burst(Vector2 foot)
        {
            if (burstFrames == null || burstFrames.Length == 0) return;
            Puff free = steam.Find(b => b.age * BurstFps >= burstFrames.Length);
            if (free == null) steam.Add(free = new Puff { view = Picture("Steam", burstFrames[0], 12) });
            free.age = PresentationSettings.ReducedFlashing ? 2.01f / BurstFps : 0f;   // calm: without the two white pictures
            free.view.enabled = true;
            free.view.sprite = burstFrames[Mathf.Min((int)(free.age * BurstFps), burstFrames.Length - 1)];
            free.view.transform.position = foot;
        }

        private void TickBursts(float dt)
        {
            foreach (Puff b in steam)
            {
                if (!b.view.enabled) continue;
                b.age += dt;
                int frame = (int)(b.age * BurstFps);
                if (frame >= burstFrames.Length) b.view.enabled = false; else b.view.sprite = burstFrames[frame];
            }
        }

        // ---------------------------------------------------------------- Mantis

        private enum Act { Mount, Ride, Warn, Strike, Return }
        private Act act;
        private float actTime, lift;
        private bool glinted;
        private int nextStrike;
        private Vector2 at, from;
        private readonly HashSet<IDamageable> met = new HashSet<IDamageable>();

        /// <summary>Seconds until his claw comes, or less than 0. For the pilot of the tests.</summary>
        public float ClawIn => act == Act.Warn ? Telegraph + StrikeFrom - actTime : -1f;

        private void Into(Act next) { act = next; actTime = 0f; }

        /// <summary>The machines carry him on a tray, over belts and pits alike. To strike he lets himself down to the floor.</summary>
        private void TickMantis(float dt, float me)
        {
            actTime += dt;
            float along = Edge - slide + perchAhead;
            switch (act)
            {
                case Act.Mount:
                    lift = perchHeight;
                    float t = Mathf.Clamp01(actTime / 0.5f);
                    at = Vector2.Lerp(from, World(along, lift), t) + new Vector2(0f, 4f * 1.6f * t * (1f - t));
                    owl.Carry(at, "idle", direction);
                    if (t >= 1f) Into(Act.Ride);
                    Perch(along);
                    return;
                case Act.Ride:
                    lift = perchHeight;
                    while (nextStrike < strikes.Count && me > strikes[nextStrike] + 2f) nextStrike++;
                    if (nextStrike < strikes.Count && !Carrying && me >= strikes[nextStrike])
                    {
                        nextStrike++;
                        glinted = false;
                        Into(Act.Warn);
                        GameEvents.BossTelegraph?.Invoke(owl.gameObject, MainstreamMantisBoss.SignHere, Telegraph);
                    }
                    break;
                case Act.Warn:
                    lift = Mathf.Lerp(perchHeight, 0f, actTime / Dive);
                    if (!glinted && actTime >= Dive)
                    {
                        glinted = true;
                        GameEvents.BossGlint?.Invoke(owl.gameObject, World(along + 0.3f, lift + 2.6f), Telegraph - Dive);
                    }
                    if (actTime < Telegraph) break;
                    met.Clear();
                    Struck++;
                    Into(Act.Strike);
                    GameEvents.AttackActive?.Invoke(owl.gameObject, MainstreamMantisBoss.SignHere, World(along + strikeAt.x, strikeAt.y), direction);
                    break;
                case Act.Strike:
                    lift = 0f;
                    if (!Carrying && actTime >= StrikeFrom && actTime <= StrikeTo) Touch(StrikeId, World(along + strikeAt.x, strikeAt.y), strikeSize, met);
                    if (actTime >= StrikeSeconds) Into(Act.Return);
                    break;
                case Act.Return:
                    lift = Mathf.SmoothStep(0f, perchHeight, actTime / ReturnSeconds);
                    if (actTime >= ReturnSeconds) Into(Act.Ride);
                    break;
            }
            at = World(along, lift);
            owl.Carry(at, act == Act.Warn ? "telegraph_" + MainstreamMantisBoss.SignHere : act == Act.Strike ? "attack_" + MainstreamMantisBoss.SignHere : "idle", direction);
            Perch(along);
        }

        private void Perch(float along)
        {
            if (perch != null) perch.transform.position = PixelMath.Snap(World(along, lift));
        }
    }
}

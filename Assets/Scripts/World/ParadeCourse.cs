using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The flamingo's parade: the same rules as on the owl's bridge (the edge follows, falling costs a little and he is carried on),
    /// but what comes is a giant mirror ball with her on top. Tiles light up under Funky and go dark in front of the ball.
    /// </summary>
    public class ParadeCourse : BridgeCourse
    {
        [Header("The mirror ball")]
        public SpriteRenderer ball;
        [Tooltip("One full turn.")] public Sprite[] ballFrames;
        public float ballRadius = 2.4f;
        [Tooltip("Its middle is this far behind the edge that catches Funky.")] public float ballBehind = 1.7f;
        public float hopHeight = 0.7f, hopPerUnit = 0.2f;

        [Header("Cannons, drums and lifts")]
        [Tooltip("He flies this much faster than he runs.")] public float flyRush = 1.65f;
        [Tooltip("Whoever slides past the cannon is still caught by its blast this far out.")] public float cannonReach = 3f;
        public float liftSpeed = 5.5f;
        public Sprite[] confetti;

        [Header("Star Spin")]
        public List<ParadeSpin> spins = new List<ParadeSpin>();
        [Tooltip("She leaps ahead this long before Funky is there.")] public float leapLead = 7.5f;
        public float leapSeconds = 0.5f, readySeconds = 0.4f, spinSpeed = 11f, spinHigh = 1.9f, mountSeconds = 0.45f;
        public Vector2 spinSize = new Vector2(1.9f, 1.2f);

        protected override string FallId => "parade_fall";
        protected override string CollapseId => "parade_ball";
        private const string SpinId = "parade_spin";

        private enum Act { Mount, Ride, Leap, Ready, Spin }

        private Act act;
        private float actTime, flying = -1f;
        private int nextSpin;
        private bool inAir;
        private Vector2 at, leapFrom;
        private ParadeSpin spin;
        private float dropSpeed;
        private readonly HashSet<IDamageable> met = new HashSet<IDamageable>();
        private readonly Dictionary<BridgePiece, SpriteRenderer> views = new Dictionary<BridgePiece, SpriteRenderer>();

        /// <summary>She stands ahead or comes at him, and whether over his head. For the pilot of the tests.</summary>
        public bool Spinning => act == Act.Spin;
        public bool SpinsHigh => spin.high;
        public float SpinAt => Along(at.x);
        /// <summary>A cannon has just shot him.</summary>
        public bool Flying => flying >= 0f;
        public int Shots { get; private set; }

        public float BallAt => Edge - ballBehind;

        public override void Begin(PlayerController player, BossController boss, float goal)
        {
            base.Begin(player, boss, goal);
            at = leapFrom = boss.Position;
            dark.Clear();
            fallen.Clear();
            lit = null;
            tiles = 0;
            Into(Act.Mount);
            foreach (BridgePiece p in pieces) if (p.body != null) views[p] = p.body.GetComponent<SpriteRenderer>();
            if (ball != null) ball.enabled = true;
            RollBall();
        }

        protected override void Update()
        {
            base.Update();
            float dt = Time.deltaTime;
            TickConfetti(dt);
            if (!Finished || ball == null || !ball.enabled) return;
            // Nothing holds it any more.
            dropSpeed += dropGravity * dt;
            ball.transform.position += Vector3.down * dropSpeed * dt;
            if (ball.transform.position.y < floor - 9f) ball.enabled = false;
        }

        // ---------------------------------------------------------------- the ball

        private float catchUp = -100f;

        /// <summary>The ball never rolls past him while he is carried; it comes along behind.</summary>
        protected override void CatchUp(float to) => catchUp = to;

        /// <summary>Lowest point of the ball over the floor: it rolls on every road and hops over every gap.</summary>
        public float BallHeight(float distance)
        {
            BridgeSpan before = null;
            foreach (BridgeSpan s in spans)
            {
                if (distance < s.from)
                {
                    if (before == null) return 0f;
                    float gap = s.from - before.to, t = (distance - before.to) / gap;
                    return Mathf.Lerp(before.top, s.top, t) + 4f * (hopHeight + hopPerUnit * gap) * t * (1f - t);
                }
                if (distance <= s.to) return s.top;
                before = s;
            }
            return 0f;
        }

        private bool OverGap(float distance) => distance > 0f && distance < length && !spans.Exists(s => distance >= s.from && distance <= s.to);

        private void RollBall()
        {
            if (ball == null) return;
            float middle = BallAt;
            ball.transform.position = PixelMath.Snap(World(middle, BallHeight(middle) + ballRadius));
            if (ballFrames != null && ballFrames.Length > 0)
            {
                float turn = middle / (2f * Mathf.PI * ballRadius);
                turn -= Mathf.Floor(turn);
                ball.sprite = ballFrames[Mathf.Min(ballFrames.Length - 1, (int)(turn * ballFrames.Length))];
            }
            bool over = OverGap(middle);
            if (inAir && !over)
            {
                GameEvents.SceneryBroken?.Invoke(World(middle, BallHeight(middle) + 0.3f));   // for the eye: dust and a shake
                Sound("land");
            }
            inAir = over;
        }

        /// <summary>A tile goes dark before it falls.</summary>
        protected override void Shake(BridgePiece p)
        {
            base.Shake(p);
            Show(p, 2);
            if (dark.Add(p)) Sound("dark");
        }

        private void Show(BridgePiece p, int frame)
        {
            if (p.frames == null || p.frames.Length <= frame || !views.TryGetValue(p, out SpriteRenderer view) || view == null) return;
            if (view.sprite != p.frames[frame]) view.sprite = p.frames[frame];
        }

        // ---------------------------------------------------------------- what one hears

        private const float FarAway = 8f, VeryNear = 1.5f, FarLevel = 0.3f, InAirLevel = 0.45f;
        private readonly HashSet<BridgePiece> dark = new HashSet<BridgePiece>(), fallen = new HashSet<BridgePiece>();
        private BridgePiece lit;    // the last tile he stepped on
        private int tiles;

        private static void Sound(string name) => AudioDirector.Play(AudioRoutes.Parade(name));

        /// <summary>How loud the ball rolls when the edge is this far behind him: soft at a distance, full when it is about to catch him.</summary>
        public static float RollLevel(float gap) => Mathf.Lerp(1f, FarLevel, Mathf.InverseLerp(VeryNear, FarAway, gap));

        private void Listen(float me)
        {
            foreach (BridgePiece p in pieces) if (p.Gone && fallen.Add(p)) Sound("crumble");
            if (AudioDirector.Instance != null) AudioDirector.Instance.SetAmbienceLevel(AudioRoutes.Parade("roll"), RollLevel(me - Edge) * (inAir ? InAirLevel : 1f));
        }

        // ---------------------------------------------------------------- what moves him

        private bool StandsOn(BridgePiece p, float me, float height, float top) =>
            !Carrying && body.linearVelocity.y <= 0.2f && Mathf.Abs(me - p.distance) < p.halfWidth + 0.35f && Mathf.Abs(height - top) < 0.3f;

        protected override void Move(BridgePiece p, float dt, float me, float height)
        {
            switch (p.kind)
            {
                case BridgePieceKind.Slab:
                    if (Edge + crumbling >= p.distance - p.halfWidth - 1.2f) return;
                    bool on = funky.IsGrounded && Mathf.Abs(me - p.distance) < p.halfWidth && Mathf.Abs(height - p.top) < 0.3f;
                    Show(p, on && !PresentationSettings.ReducedFlashing ? 1 : 0);   // calm: the floor does not blink with every step
                    if (!on || p == lit) return;
                    lit = p;
                    AudioDirector.Play(AudioRoutes.ParadeTile(tiles++));
                    return;
                case BridgePieceKind.Lift: Rise(p, dt, me, height); return;
                case BridgePieceKind.Cannon:
                case BridgePieceKind.Drum: Throw(p, dt, me, height); return;
            }
        }

        private void Rise(BridgePiece p, float dt, float me, float height)
        {
            float risen = Mathf.Max(0f, p.cracking), top = p.top + risen;
            bool on = StandsOn(p, me, height, top);
            if (p.cracking < 0f)
            {
                if (!on || !funky.IsGrounded) return;
                p.cracking = 0f;
                Show(p, 1);
                Sound("lift");
            }
            if (risen >= p.power) return;
            // Soft at both ends, never quite still.
            float share = risen / p.power, step = Mathf.Min(p.power - risen, liftSpeed * Mathf.Clamp(6f * Mathf.Min(share + 0.08f, 1.08f - share), 0.3f, 1f) * dt);
            p.cracking = risen + step;
            var up = new Vector3(0f, step, 0f);
            p.home += up;
            p.body.localPosition = p.home;
            if (p.solid != null && p.solid.transform != p.body) p.solid.transform.localPosition += up;
            if (!on) return;
            Shift(up);
        }

        private void Throw(BridgePiece p, float dt, float me, float height)
        {
            bool cannon = p.kind == BridgePieceKind.Cannon;
            p.forget -= dt;
            if (p.forget <= 0f) Show(p, 0);
            float past = me - p.distance;
            if (Carrying || p.forget > 0.1f || body.linearVelocity.y > 0.5f) return;
            if (cannon ? past < -0.4f || past > p.halfWidth + cannonReach || height > 0.9f || height < -1.6f : Mathf.Abs(past) > p.halfWidth + 0.1f || height > 0.6f || height < -0.3f) return;
            // During a Move Tech he cannot be thrown; the blast waits for him.
            if (!funky.Launch(p.power)) return;
            p.forget = 0.6f;
            if (!PresentationSettings.ReducedFlashing) Show(p, 1);
            if (cannon) { flying = 0f; Shots++; }
            Vector2 mouth = World(p.distance, 0.1f);
            Burst(mouth, cannon ? 26 : 8);
            GameEvents.PadBounced?.Invoke(mouth);
            Sound(cannon ? "cannon" : "drum");
        }

        // ---------------------------------------------------------------- confetti

        private sealed class Bit { public SpriteRenderer view; public Vector2 speed; public float left; }
        private readonly List<Bit> bits = new List<Bit>();

        private void Burst(Vector2 from, int count)
        {
            if (confetti == null || confetti.Length == 0) return;
            for (int i = 0; i < count; i++)
            {
                Bit bit = bits.Find(b => b.left <= 0f);
                if (bit == null)
                {
                    if (bits.Count >= 60) return;
                    bit = new Bit { view = new GameObject("Confetti").AddComponent<SpriteRenderer>() };
                    bit.view.transform.SetParent(transform, false);
                    bit.view.sortingOrder = 9;
                    bits.Add(bit);
                }
                bit.view.enabled = true;
                bit.view.sprite = confetti[UnityEngine.Random.Range(0, confetti.Length)];
                bit.view.transform.position = from;
                bit.speed = new Vector2(direction * UnityEngine.Random.Range(-1.5f, 9f), UnityEngine.Random.Range(8f, 21f));
                bit.left = UnityEngine.Random.Range(0.7f, 1.3f);
            }
        }

        private void TickConfetti(float dt)
        {
            foreach (Bit b in bits)
            {
                if (b.left <= 0f) continue;
                b.left -= dt;
                // Paper: it shoots up, then floats.
                b.speed = new Vector2(b.speed.x * Mathf.Max(0f, 1f - 1.6f * dt), Mathf.Max(b.speed.y - 32f * dt, -2.6f));
                b.view.transform.position += (Vector3)(b.speed * dt);
                if (b.left <= 0f) b.view.enabled = false;
            }
        }

        // ---------------------------------------------------------------- she

        private Vector2 Top() => World(BallAt, BallHeight(BallAt) + ballRadius * 2f - 0.08f);

        private static Vector2 Arc(Vector2 from, Vector2 to, float height, float t)
        {
            t = Mathf.Clamp01(t);
            return Vector2.Lerp(from, to, t) + new Vector2(0f, 4f * height * t * (1f - t));
        }

        /// <summary>She struts on the ball, leaps over Funky, and comes back through him as a spinning star. The line of light tells the height, as always.</summary>
        protected override void TickBoss(float dt, float me)
        {
            if (Carrying) Edge = Mathf.Max(Edge, Mathf.Min(catchUp, me - 1.5f));
            RollBall();
            Listen(me);
            Fly(dt);
            actTime += dt;
            switch (act)
            {
                case Act.Mount:
                    at = Arc(leapFrom, Top(), 1.6f, actTime / mountSeconds);
                    owl.Carry(at, "phase", direction);
                    if (actTime >= mountSeconds) Into(Act.Ride);
                    return;
                case Act.Ride:
                    at = Top();
                    owl.Carry(at, "walk", direction);
                    while (nextSpin < spins.Count && me > spins[nextSpin].at - 1f) nextSpin++;   // he was carried past it
                    if (nextSpin >= spins.Count || Carrying || me < spins[nextSpin].at - leapLead) return;
                    spin = spins[nextSpin++];
                    leapFrom = at;
                    Into(Act.Leap);
                    GameEvents.BossTelegraph?.Invoke(owl.gameObject, ElectroPopFlamingoBoss.StarSpin, leapSeconds + readySeconds);
                    return;
                case Act.Leap:
                    at = Arc(leapFrom, World(spin.from, spin.high ? spinHigh : 0f), 2.2f, actTime / leapSeconds);
                    owl.Carry(at, "tumble", direction);
                    if (actTime < leapSeconds) return;
                    Into(Act.Ready);
                    var line = new Vector2(0f, spinSize.y * 0.5f);
                    GameEvents.BossDashMarked?.Invoke(owl.gameObject, at + line, new Vector2(WorldX(spin.from - 17f), at.y) + line, Mathf.Max(readySeconds, (spin.at - me) / Mathf.Max(1f, funky.tuning.runSpeed)));
                    return;
                case Act.Ready:
                    owl.Carry(at, "telegraph_" + ElectroPopFlamingoBoss.StarSpin, -direction);
                    if (Carrying || me > spin.from - 3f) { Return(); return; }
                    if (me < spin.at || actTime < readySeconds) return;
                    met.Clear();
                    Into(Act.Spin);
                    GameEvents.AttackActive?.Invoke(owl.gameObject, ElectroPopFlamingoBoss.StarSpin, at + new Vector2(0f, 0.65f), -direction);
                    return;
                case Act.Spin:
                    at += new Vector2(-direction * spinSpeed * dt, 0f);
                    owl.Carry(at, "attack_" + ElectroPopFlamingoBoss.StarSpin, -direction);
                    if (!Carrying) Touch(SpinId, at + new Vector2(0f, spinSize.y * 0.5f), spinSize, met);
                    if (Along(at.x) < Mathf.Max(me - 5f, BallAt + 1.5f)) Return();
                    return;
            }
        }

        /// <summary>A shot carries him fast until he lands.</summary>
        private void Fly(float dt)
        {
            if (flying < 0f) return;
            flying += dt;
            if (Carrying || flying > 0.15f && funky.IsGrounded) { flying = -1f; return; }
            funky.Rush = flyRush;
        }

        private void Return()
        {
            leapFrom = at;
            Into(Act.Mount);
        }

        private void Into(Act next) { act = next; actTime = 0f; }
    }
}

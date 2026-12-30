using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum BossHazardKind { Skull, Shockwave, Spike, Pillar, Wave, Meteor, Flame,
        // Synth Hawk
        Bolt, Cross, Feather, Ripple, Column, Lane, Thunder, Beam,
        // Kurt Crowbain
        EchoCut, EchoSlam, WaveLow, WaveHigh, Bird, Surge, Girder, Ring,
        // Bass Peacock
        BarTall, BarLow,
        // MC Bamboo
        Word, Vinyl, SignalLow, SignalHigh, Tag, Fist, Train,
        // Punk Rat
        Lid, Cracker, Blast, Scrap, BinRat, BinBomb, Geyser, Bottle, Grenade, Crash, Billboard,
        // Emo Owl
        Quill, Moth, ArcH, ArcV, Ghost, Dark, Shade,
        // Electro Pop Flamingo
        Star, StarBurst, Ray, Petals, Searchlight, NovaRay, NovaMark, FloorStar,
        // Mainstream Mantis
        Print, Contract,
        /// <summary>Not thrown at the moment (his claws are body windows); the sound tables name it.</summary>
        Claw }

    public struct BossHazardSpec
    {
        public BossHazardKind Kind;
        public Vector2 Position;    // center
        public Vector2 Velocity;
        public Vector2 Size;
        public float ArmDelay;      // harmless warning time before it moves
        public float Life;          // seconds after arming
        public float Lead;          // its swing is already seen this long before the danger starts
        public float Fade;          // harmless time after Life, for the picture to finish
        public Vector2 HitOffset;   // middle of the danger, seen from Position
        public bool Flip;           // mirrored although it does not move
        public float Angle;         // degrees: a ray lies along it, and so does its danger
        public float TurnAfter;     // seconds of rolling before it stops and comes back; zero never does
        public float TurnPause, TurnSpeed;
        public float Gravity;       // pulls it down while it flies
        public bool Harmless;       // only a picture, for example something whose blast is a hazard of its own
        public Vector2 LobFrom;     // it is thrown from here and lies at Position after LobSeconds, all before the danger starts
        public float LobSeconds, LobHeight;
        public int Bounces;         // times it comes back from a wall; after the last one it ends where its thrower stands
        public float WallLeft, WallRight;
        public Rect Bounds;         // leaving this ends it
        public DamageInfo Hit;
    }

    /// <summary>One pooled boss projectile or floor danger. It has no Update of its own; the pool ticks it.</summary>
    public class BossHazard : MonoBehaviour, IDamageable
    {
        public SpriteRenderer spriteRenderer;

        public BossHazardSpec Spec { get; private set; }
        public bool InUse { get; private set; }
        public bool Launched { get; private set; }
        public Vector2 Position { get; private set; }
        /// <summary>Warning time left.</summary>
        public float SecondsToLaunch => Mathf.Max(0f, Spec.ArmDelay - age);

        /// <summary>A word can be knocked back, once, by any swing or parry.</summary>
        public bool CanReturn => InUse && !Returned && Spec.Kind == BossHazardKind.Word;
        public bool Returned { get; private set; }
        /// <summary>How much more than usual it staggers him, from whoever sent it back.</summary>
        public float ReturnStagger { get; private set; }
        private const float ReturnSpeed = 22f, ReachesBoss = 1.1f;
        private bool turned, bounces;
        private int bounced;

        Team IDamageable.Team => Team.Boss;
        bool IDamageable.IsAlive => CanReturn || IsFrail;
        HitOutcome IDamageable.ReceiveHit(in DamageInfo hit)
        {
            if (IsFrail && hit.Team == Team.Player)
            {
                Vector2 at = Position;
                bool paper = Spec.Kind == BossHazardKind.Contract;
                pool.Release(this);
                if (paper) GameEvents.MantisContractTorn?.Invoke(at); else GameEvents.MothCut?.Invoke(at);
                return HitOutcome.Ignored;
            }
            if (CanReturn && hit.Team == Team.Player && !hit.Thrown) Return(hit.Source, hit.StaggerTimes);
            return HitOutcome.Ignored;   // it is an answer, not a wound
        }

        private void Return(GameObject by, float staggerTimes)
        {
            Returned = true;
            ReturnStagger = staggerTimes > 0f ? staggerTimes : 1f;
            pool.NotifyReturned(this, by);
        }

        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private BossHazardPool pool;
        private float age;
        private Transform prey;
        private Vector2 preyOffset;
        private float preySpeed;

        // These break on whoever they hit; the rest pass through.
        private bool BreaksOnHit => Spec.Kind == BossHazardKind.Skull || Spec.Kind == BossHazardKind.Meteor || Spec.Kind == BossHazardKind.Bolt || Spec.Kind == BossHazardKind.Feather || Spec.Kind == BossHazardKind.Bird || Spec.Kind == BossHazardKind.Word || Spec.Kind == BossHazardKind.Bottle || Spec.Kind == BossHazardKind.Scrap || Spec.Kind == BossHazardKind.Quill || Spec.Kind == BossHazardKind.Moth;
        /// <summary>A moth or a contract. Any cut or anything thrown ends it.</summary>
        public bool IsFrail => InUse && (Spec.Kind == BossHazardKind.Moth || Spec.Kind == BossHazardKind.Contract);
        private float steering;

        /// <summary>It keeps following its prey, turning this fast.</summary>
        public void Follow(Transform target, Vector2 offset, float speed, float turn)
        {
            AimAt(target, offset, speed);
            steering = turn;
        }

        private void Steer(float dt)
        {
            BossHazardSpec spec = Spec;
            Vector2 wish = ((Vector2)prey.position + preyOffset - Position).normalized * preySpeed;
            // It flutters: never quite on the straight line.
            wish += new Vector2(-wish.y, wish.x) * (0.7f * Mathf.Sin(age * 5f + Spec.Position.x * 3f));
            spec.Velocity = Vector2.MoveTowards(spec.Velocity, wish, steering * dt);
            Spec = spec;
            spriteRenderer.flipX = spec.Velocity.x < 0f;
        }

        /// <summary>A quill always points where it will fly.</summary>
        private void Point(Vector2 way)
        {
            spriteRenderer.flipX = false;
            spriteRenderer.flipY = way.x < 0f;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        }

        /// <summary>It leaves towards wherever this is once its warning ends.</summary>
        public void AimAt(Transform target, Vector2 offset, float speed)
        {
            prey = target;
            preyOffset = offset;
            preySpeed = speed;
        }

        /// <summary>It rolls this long, stands still for a moment and comes back at another speed.</summary>
        public void TurnBack(float after, float pause, float speed)
        {
            BossHazardSpec spec = Spec;
            spec.TurnAfter = after;
            spec.TurnPause = pause;
            spec.TurnSpeed = speed;
            Spec = spec;
        }

        /// <summary>Thrown in an arc: it lands on its spot after this long and waits there for its moment.</summary>
        public void Lob(Vector2 from, float seconds, float height)
        {
            BossHazardSpec spec = Spec;
            spec.LobFrom = from;
            spec.LobSeconds = seconds;
            spec.LobHeight = height;
            Spec = spec;
            transform.position = from;
        }

        /// <summary>It comes back from both walls this many times, then returns to whoever threw it.</summary>
        public void Bounce(int times, float left, float right)
        {
            BossHazardSpec spec = Spec;
            spec.Bounces = times;
            spec.WallLeft = left;
            spec.WallRight = right;
            Spec = spec;
            bounced = 0;
            bounces = true;
        }

        public void Fall(float gravity)
        {
            BossHazardSpec spec = Spec;
            spec.Gravity = gravity;
            Spec = spec;
        }

        /// <summary>Grows or shrinks while it is still a warning.</summary>
        public void Resize(Vector2 size, float damage)
        {
            BossHazardSpec spec = Spec;
            spec.Size = size;
            spec.Hit.Amount = damage;
            Spec = spec;
            pool.Fit(this);
        }

        /// <summary>Its boss moves it by hand, for example a searchlight.</summary>
        public void CarryTo(Vector2 position)
        {
            Position = position;
            transform.position = position;
        }

        /// <summary>A picture of its own instead of the usual one of its kind.</summary>
        internal HazardArt Look { get; set; }

        private float grace;
        /// <summary>
        /// So long after it closes it still waits for an answer that is on its way: a button pressed just before reaches the body two or three
        /// steps later. Whoever answers within this time has answered; whoever does not is hit at its end.
        /// </summary>
        public void Forgive(float seconds) => grace = seconds;

        /// <summary>Harmless for as long as this is true. The picture stays the same.</summary>
        public void Spare(bool on)
        {
            BossHazardSpec spec = Spec;
            spec.Harmless = on;
            Spec = spec;
        }

        internal void Begin(BossHazardPool owner, in BossHazardSpec spec)
        {
            pool = owner;
            Spec = spec;
            Position = spec.Position;
            age = 0f;
            InUse = true;
            Launched = Returned = turned = bounces = false;
            struck.Clear();
            prey = null;
            steering = grace = 0f;
            Look = null;
            transform.position = Position;
        }

        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
            if (Returned) { FlyBack(dt); return; }
            if (Spec.Lead > 0f && age >= Spec.ArmDelay - Spec.Lead && age - dt < Spec.ArmDelay - Spec.Lead) pool.ShowStrike(this);
            if (age < Spec.ArmDelay)
            {
                if (Spec.Kind == BossHazardKind.Quill && prey != null) Point((Vector2)prey.position + preyOffset - Position);
                if (Spec.LobSeconds <= 0f) return;
                float t = Mathf.Clamp01(age / Spec.LobSeconds);
                transform.position = Vector2.Lerp(Spec.LobFrom, Position, t) + new Vector2(0f, 4f * Spec.LobHeight * t * (1f - t));
                return;
            }
            if (!Launched)
            {
                Launched = true;
                if (prey != null)
                {
                    BossHazardSpec aimed = Spec;
                    aimed.Velocity = ((Vector2)prey.position + preyOffset - Position).normalized * preySpeed;
                    Spec = aimed;
                    if (Spec.Kind == BossHazardKind.Quill) Point(aimed.Velocity); else spriteRenderer.flipX = aimed.Velocity.x < 0f;
                }
                pool.NotifyLaunched(this);
            }

            if (steering > 0f && prey != null) Steer(dt);
            if (Spec.TurnAfter > 0f) Turn();
            if (Spec.Gravity > 0f) Pull(dt);
            if (bounces && TickBounce()) { pool.Release(this); return; }
            Position += Spec.Velocity * dt;
            transform.position = Position;
            bool waits = grace > 0f && age < Spec.ArmDelay + grace && !BossHits.IsAnswered(Position + Spec.HitOffset, Spec.Size, Spec.Angle);
            HitOutcome outcome = Spec.Harmless || waits || Spec.Fade > 0f && age >= Spec.ArmDelay + Spec.Life ? HitOutcome.Ignored
                : BossHits.Strike(Position + Spec.HitOffset, Spec.Size, Spec.Hit, Position - Spec.Velocity, struck, Spec.Angle);
            if (outcome != HitOutcome.Ignored) pool.Struck?.Invoke(this, outcome);
            if (outcome == HitOutcome.Parried && CanReturn) { Return(Parrier(), ParrierStagger()); return; }
            bool spent = BreaksOnHit && (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded || outcome == HitOutcome.Killed || outcome == HitOutcome.Parried);
            Rect b = Spec.Bounds;
            bool outside = Position.x < b.xMin || Position.x > b.xMax || (Spec.Velocity.y < 0f && Position.y < b.yMin);
            // A hit can end the encounter, which clears this hazard before we get here.
            if (InUse && (spent || outside || age >= Spec.ArmDelay + Spec.Life + Spec.Fade)) pool.Release(this);
        }

        private void Pull(float dt)
        {
            BossHazardSpec spec = Spec;
            spec.Velocity.y -= spec.Gravity * dt;
            Spec = spec;
        }

        /// <returns>True when it is back with its thrower.</returns>
        private bool TickBounce()
        {
            float way = Mathf.Sign(Spec.Velocity.x);
            if (bounced >= Spec.Bounces && (pool.transform.position.x - Position.x) * way <= 0f) return true;
            if (way < 0f ? Position.x > Spec.WallLeft : Position.x < Spec.WallRight) return false;
            if (bounced >= Spec.Bounces) return true;
            bounced++;
            struck.Clear();
            BossHazardSpec spec = Spec;
            spec.Velocity.x = -spec.Velocity.x;
            Spec = spec;
            spriteRenderer.flipX = spec.Velocity.x < 0f;
            GameEvents.LidBounced?.Invoke(Position);
            return false;
        }

        private BoxCollider2D solid;

        /// <summary>Solid ones can be struck by swings. They still push nobody.</summary>
        internal void SetSolid(bool on)
        {
            if (solid == null)
            {
                if (!on) return;
                gameObject.layer = BossHits.BossLayer;
                solid = gameObject.AddComponent<BoxCollider2D>();
                solid.isTrigger = true;
            }
            solid.size = Spec.Kind == BossHazardKind.Moth ? new Vector2(1.3f, 1.3f) : new Vector2(2f, 2.2f);   // easier to hit than to be hit by
            solid.enabled = on;
        }

        private GameObject Parrier()
        {
            foreach (IDamageable who in struck) if (who is Component c) return c.gameObject;
            return null;
        }

        private float ParrierStagger()
        {
            GameObject who = Parrier();
            return who != null && who.TryGetComponent(out PlayerController funky) ? funky.StaggerTimes * 1.5f : 1.5f;
        }

        /// <summary>Straight back to whoever said it.</summary>
        private void FlyBack(float dt)
        {
            Vector2 home = pool.Mouth, way = home - Position;
            float step = ReturnSpeed * dt;
            if (way.magnitude <= Mathf.Max(ReachesBoss, step)) { pool.NotifyAnswered(this); if (InUse) pool.Release(this); return; }
            Position += way.normalized * step;
            transform.position = Position;
        }

        /// <summary>A record rolls out, scratches to a stop and comes back faster.</summary>
        private void Turn()
        {
            float rolled = age - Spec.ArmDelay;
            if (rolled < Spec.TurnAfter) return;
            BossHazardSpec spec = Spec;
            if (!turned)
            {
                turned = true;
                spec.Flip = spec.Velocity.x > 0f;    // remembers the way home
                spec.Velocity = Vector2.zero;
                Spec = spec;
                GameEvents.VinylTurned?.Invoke(Position);
            }
            if (rolled < Spec.TurnAfter + Spec.TurnPause || Spec.Velocity != Vector2.zero) return;
            struck.Clear();
            spec = Spec;
            spec.Velocity = new Vector2(spec.Flip ? -spec.TurnSpeed : spec.TurnSpeed, 0f);
            Spec = spec;
            spriteRenderer.flipX = spec.Velocity.x < 0f;
        }

        internal void End() => InUse = false;
    }
}

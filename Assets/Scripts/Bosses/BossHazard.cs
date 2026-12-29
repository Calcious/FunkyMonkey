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
        Word, Vinyl, SignalLow, SignalHigh, Tag, Fist, Train }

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
        public float TurnAfter;     // seconds of rolling before it stops and comes back; zero never does
        public float TurnPause, TurnSpeed;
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
        private bool turned;

        Team IDamageable.Team => Team.Boss;
        bool IDamageable.IsAlive => CanReturn;
        HitOutcome IDamageable.ReceiveHit(in DamageInfo hit)
        {
            if (CanReturn && hit.Team == Team.Player) Return(hit.Source, hit.StaggerTimes);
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
        private bool BreaksOnHit => Spec.Kind == BossHazardKind.Skull || Spec.Kind == BossHazardKind.Meteor || Spec.Kind == BossHazardKind.Bolt || Spec.Kind == BossHazardKind.Feather || Spec.Kind == BossHazardKind.Bird || Spec.Kind == BossHazardKind.Word;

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

        /// <summary>Grows or shrinks while it is still a warning.</summary>
        public void Resize(Vector2 size, float damage)
        {
            BossHazardSpec spec = Spec;
            spec.Size = size;
            spec.Hit.Amount = damage;
            Spec = spec;
            pool.Fit(this);
        }

        internal void Begin(BossHazardPool owner, in BossHazardSpec spec)
        {
            pool = owner;
            Spec = spec;
            Position = spec.Position;
            age = 0f;
            InUse = true;
            Launched = Returned = turned = false;
            struck.Clear();
            prey = null;
            transform.position = Position;
        }

        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
            if (Returned) { FlyBack(dt); return; }
            if (Spec.Lead > 0f && age >= Spec.ArmDelay - Spec.Lead && age - dt < Spec.ArmDelay - Spec.Lead) pool.ShowStrike(this);
            if (age < Spec.ArmDelay) return;
            if (!Launched)
            {
                Launched = true;
                if (prey != null)
                {
                    BossHazardSpec aimed = Spec;
                    aimed.Velocity = ((Vector2)prey.position + preyOffset - Position).normalized * preySpeed;
                    Spec = aimed;
                    spriteRenderer.flipX = aimed.Velocity.x < 0f;
                }
                pool.NotifyLaunched(this);
            }

            if (Spec.TurnAfter > 0f) Turn();
            Position += Spec.Velocity * dt;
            transform.position = Position;
            HitOutcome outcome = Spec.Fade > 0f && age >= Spec.ArmDelay + Spec.Life ? HitOutcome.Ignored
                : BossHits.Strike(Position + Spec.HitOffset, Spec.Size, Spec.Hit, Position - Spec.Velocity, struck);
            if (outcome == HitOutcome.Parried && CanReturn) { Return(Parrier(), ParrierStagger()); return; }
            bool spent = BreaksOnHit && (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded || outcome == HitOutcome.Killed || outcome == HitOutcome.Parried);
            Rect b = Spec.Bounds;
            bool outside = Position.x < b.xMin || Position.x > b.xMax || (Spec.Velocity.y < 0f && Position.y < b.yMin);
            // A hit can end the encounter, which clears this hazard before we get here.
            if (InUse && (spent || outside || age >= Spec.ArmDelay + Spec.Life + Spec.Fade)) pool.Release(this);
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
                solid.size = new Vector2(2f, 2.2f);   // easier to hit than to be hit by
            }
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

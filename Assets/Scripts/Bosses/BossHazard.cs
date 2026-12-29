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
        BarTall, BarLow }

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
        public Rect Bounds;         // leaving this ends it
        public DamageInfo Hit;
    }

    /// <summary>One pooled boss projectile or floor danger. It has no Update of its own; the pool ticks it.</summary>
    public class BossHazard : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;

        public BossHazardSpec Spec { get; private set; }
        public bool InUse { get; private set; }
        public bool Launched { get; private set; }
        public Vector2 Position { get; private set; }
        /// <summary>Warning time left.</summary>
        public float SecondsToLaunch => Mathf.Max(0f, Spec.ArmDelay - age);

        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private BossHazardPool pool;
        private float age;
        private Transform prey;
        private Vector2 preyOffset;
        private float preySpeed;

        // These break on whoever they hit; the rest pass through.
        private bool BreaksOnHit => Spec.Kind == BossHazardKind.Skull || Spec.Kind == BossHazardKind.Meteor || Spec.Kind == BossHazardKind.Bolt || Spec.Kind == BossHazardKind.Feather || Spec.Kind == BossHazardKind.Bird;

        /// <summary>It leaves towards wherever this is once its warning ends.</summary>
        public void AimAt(Transform target, Vector2 offset, float speed)
        {
            prey = target;
            preyOffset = offset;
            preySpeed = speed;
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
            Launched = false;
            struck.Clear();
            prey = null;
            transform.position = Position;
        }

        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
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

            Position += Spec.Velocity * dt;
            transform.position = Position;
            HitOutcome outcome = Spec.Fade > 0f && age >= Spec.ArmDelay + Spec.Life ? HitOutcome.Ignored
                : BossHits.Strike(Position + Spec.HitOffset, Spec.Size, Spec.Hit, Position - Spec.Velocity, struck);
            bool spent = BreaksOnHit && (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded || outcome == HitOutcome.Killed);
            Rect b = Spec.Bounds;
            bool outside = Position.x < b.xMin || Position.x > b.xMax || (Spec.Velocity.y < 0f && Position.y < b.yMin);
            // A hit can end the encounter, which clears this hazard before we get here.
            if (InUse && (spent || outside || age >= Spec.ArmDelay + Spec.Life + Spec.Fade)) pool.Release(this);
        }

        internal void End() => InUse = false;
    }
}

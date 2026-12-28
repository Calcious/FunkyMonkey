using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum BossHazardKind { Skull, Shockwave }

    public struct BossHazardSpec
    {
        public BossHazardKind Kind;
        public Vector2 Position;    // center
        public Vector2 Velocity;
        public Vector2 Size;
        public float ArmDelay;      // harmless warning time before it moves
        public float Life;          // seconds after arming
        public Rect Bounds;         // leaving this ends it
        public DamageInfo Hit;
    }

    /// <summary>One pooled skull or shockwave. It has no Update of its own; the pool ticks it.</summary>
    public class BossHazard : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;

        public BossHazardSpec Spec { get; private set; }
        public bool InUse { get; private set; }
        public bool Launched { get; private set; }
        public Vector2 Position { get; private set; }

        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private BossHazardPool pool;
        private float age;

        internal void Begin(BossHazardPool owner, in BossHazardSpec spec)
        {
            pool = owner;
            Spec = spec;
            Position = spec.Position;
            age = 0f;
            InUse = true;
            Launched = false;
            struck.Clear();
            transform.position = Position;
        }

        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
            if (age < Spec.ArmDelay) return;
            if (!Launched)
            {
                Launched = true;
                pool.Launched?.Invoke(this);
            }

            Position += Spec.Velocity * dt;
            transform.position = Position;
            HitOutcome outcome = BossHits.Strike(Position, Spec.Size, Spec.Hit, Position - Spec.Velocity, struck);
            bool spent = Spec.Kind == BossHazardKind.Skull && (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded || outcome == HitOutcome.Killed);
            Rect b = Spec.Bounds;
            bool outside = Position.x < b.xMin || Position.x > b.xMax || (Spec.Velocity.y < 0f && Position.y < b.yMin);
            // A hit can end the encounter, which clears this hazard before we get here.
            if (InUse && (spent || outside || age >= Spec.ArmDelay + Spec.Life)) pool.Release(this);
        }

        internal void End() => InUse = false;
    }

    /// <summary>
    /// Owns a boss's skulls and shockwaves. Art hooks: assign the sprites, or listen to
    /// Spawned / Launched / Ended and decorate the hazard's GameObject.
    /// </summary>
    public class BossHazardPool : MonoBehaviour
    {
        public Sprite skullSprite;
        public Sprite shockwaveSprite;
        [Tooltip("Optional loops. Empty shows the single sprite.")] public Sprite[] skullFrames, shockwaveFrames;
        public float framesPerSecond = 13f;
        public string sortingLayerName = "Default";
        public int sortingOrder = 20;

        public Action<BossHazard> Spawned, Launched, Ended;

        public bool Paused { get; set; }
        public int ActiveCount { get; private set; }
        public IReadOnlyList<BossHazard> All => all;

        private readonly List<BossHazard> all = new List<BossHazard>();
        private Transform root;

        public BossHazard Spawn(in BossHazardSpec spec)
        {
            BossHazard hazard = null;
            for (int i = 0; i < all.Count && hazard == null; i++)
                if (!all[i].InUse) hazard = all[i];
            if (hazard == null) hazard = Create();

            Sprite art = spec.Kind == BossHazardKind.Skull ? skullSprite : shockwaveSprite;
            SpriteRenderer sr = hazard.spriteRenderer;
            sr.sprite = art != null ? art : PlaceholderSprite.Square;
            sr.color = art != null ? Color.white : Palette.Ember;
            sr.flipX = spec.Velocity.x < 0f;
            var strip = hazard.GetComponent<LoopingStrip>();
            if (strip != null)
            {
                strip.fps = framesPerSecond;
                strip.frames = spec.Kind == BossHazardKind.Skull ? skullFrames : shockwaveFrames;
            }
            hazard.transform.localScale = art != null ? Vector3.one : new Vector3(spec.Size.x, spec.Size.y, 1f);

            hazard.Begin(this, in spec);
            hazard.gameObject.SetActive(true);
            ActiveCount++;
            Spawned?.Invoke(hazard);
            return hazard;
        }

        public void Release(BossHazard hazard)
        {
            if (!hazard.InUse) return;
            hazard.End();
            ActiveCount--;
            Ended?.Invoke(hazard);
            hazard.gameObject.SetActive(false);
        }

        public void Clear()
        {
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null) Release(all[i]);
        }

        public void Tick(float dt)
        {
            if (Paused) return;
            for (int i = 0; i < all.Count; i++) all[i].Tick(dt);
        }

        private void FixedUpdate() => Tick(Time.fixedDeltaTime);

        private BossHazard Create()
        {
            if (root == null) root = new GameObject(name + " Hazards").transform;
            var go = new GameObject("Hazard " + all.Count);
            go.transform.SetParent(root, false);
            var hazard = go.AddComponent<BossHazard>();
            hazard.spriteRenderer = go.AddComponent<SpriteRenderer>();
            hazard.spriteRenderer.sortingLayerName = sortingLayerName;
            hazard.spriteRenderer.sortingOrder = sortingOrder;
            go.AddComponent<LoopingStrip>();
            all.Add(hazard);
            return hazard;
        }

        private void OnDestroy()
        {
            if (root == null) return;
            if (Application.isPlaying) Destroy(root.gameObject);
            else DestroyImmediate(root.gameObject);
        }
    }
}

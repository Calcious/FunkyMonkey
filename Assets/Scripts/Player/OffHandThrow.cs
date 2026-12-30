using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>One thing Funky has thrown, from his hand until it is gone. He owns a few and uses them again; he also drives their clock.</summary>
    public sealed class OffHandThrow : MonoBehaviour
    {
        private const float Gravity = 30f, Slant = 32f, HoverDistance = 3.4f, ReturnDistance = 8.5f, StickLimit = 5f, Lifetime = 4f;

        private readonly HashSet<IDamageable> struck = new HashSet<IDamageable>();
        private readonly RaycastHit2D[] rays = new RaycastHit2D[4];
        private PlayerController owner;
        private SpriteRenderer picture;
        private VfxClip clip;
        private OffHand hand;
        private Vector2 position, velocity, start;
        private float facing, age, timer;
        private int count;
        private bool airborne, resting, returning;
        private float reach, hang;
        private IDamageable stuckTo;
        private Vector2 stuckAt;

        public bool InUse { get; private set; }

        internal static OffHandThrow Create(PlayerController player)
        {
            var made = new GameObject("Off-hand").AddComponent<OffHandThrow>();
            made.owner = player;
            made.picture = made.gameObject.AddComponent<SpriteRenderer>();
            made.picture.enabled = false;
            return made;
        }

        /// <summary>It has already done something to somebody.</summary>
        internal bool HasHit { get; private set; }
        /// <summary>Part of a Remix Attack, not something he threw.</summary>
        internal bool IsFeather { get; private set; }
        /// <summary>Things thrown together share this number.</summary>
        internal int Throw { get; private set; }

        /// <summary>It flies out without hurting anybody, hangs for a while and then goes for the boss.</summary>
        internal void BeginFeather(OffHand feather, Vector2 from, Vector2 direction, float hangSeconds)
        {
            Begin(feather, from, from, direction.x < 0f ? -1f : 1f, 0f, false, 0);
            IsFeather = true;
            velocity = direction * hand.Speed;
            reach = RemixAttacks.FeatherReach;
            hang = hangSeconds;
        }

        internal void Begin(OffHand thrown, Vector2 chest, Vector2 from, float side, float slant, bool inAir, int number)
        {
            IsFeather = false;
            Throw = number;
            reach = OffHands.HangDistance;
            hang = OffHands.HangSeconds;
            hand = thrown;
            position = chest;
            // Never out of his hand into the other side of a wall.
            bool blocked = Ahead(new Vector2(side, 0f), Mathf.Abs(from.x - chest.x) + 0.1f, owner.tuning.wallMask, out RaycastHit2D wall);
            position = start = blocked ? new Vector2(wall.point.x - side * 0.1f, from.y) : from;
            HasHit = false;
            facing = side;
            airborne = inAir;
            age = timer = 0f;
            count = 0;
            resting = returning = false;
            stuckTo = null;
            struck.Clear();
            bool lobbed = hand.Kind == OffHandKind.Lob || hand.Kind == OffHandKind.Bomb;
            float angle = slant * Slant * Mathf.Deg2Rad;
            velocity = lobbed ? new Vector2(side * hand.Speed * (slant < 0f ? 0.6f : 1f), slant < 0f ? 2f : slant > 0f ? 15f : 10f)
                : new Vector2(side * Mathf.Cos(angle), Mathf.Sin(angle)) * hand.Speed;
            InUse = true;
            clip = VfxLibrary.Load() != null ? VfxLibrary.Load().Find("hand_" + hand.Art) : null;
            if (owner.spriteRenderer != null)
            {
                picture.sortingLayerID = owner.spriteRenderer.sortingLayerID;
                picture.sortingOrder = owner.spriteRenderer.sortingOrder + 1;
            }
            if (VfxLibrary.Load() != null && VfxLibrary.Load().effectMaterial != null) picture.sharedMaterial = VfxLibrary.Load().effectMaterial;
            Show();
        }

        internal void Clear()
        {
            InUse = false;
            stuckTo = null;
            if (picture != null) picture.enabled = false;
        }

        internal void Tick(float dt)
        {
            if (!InUse) return;
            age += dt;
            if (stuckTo != null) TickStuck(dt);
            else
                switch (hand.Kind)
                {
                    case OffHandKind.Straight:
                    case OffHandKind.Fan:
                    case OffHandKind.Sticky:
                    case OffHandKind.Bounce: TickFlight(dt); break;
                    case OffHandKind.Lob: TickLob(dt); break;
                    case OffHandKind.Bomb: TickBomb(dt); break;
                    case OffHandKind.Hover: TickHover(dt); break;
                    case OffHandKind.Return: TickReturn(dt); break;
                    case OffHandKind.Hang: TickHang(dt); break;
                    case OffHandKind.Ricochet: TickRicochet(dt); break;
                }
            if (InUse && (!IsFeather || returning) && age > Lifetime + (hand.Kind == OffHandKind.Hover ? OffHands.HoverSeconds : hand.Kind == OffHandKind.Hang ? OffHands.HangSeconds : 0f) && stuckTo == null) Clear();
            if (InUse) Show();
        }

        // ---------- Ways to fly ----------

        private void TickFlight(float dt)
        {
            if (Ahead(velocity.normalized, velocity.magnitude * dt, owner.tuning.wallMask, out RaycastHit2D wall))
            {
                position = wall.point + wall.normal * 0.1f;
                if (hand.Kind != OffHandKind.Bounce || count >= OffHands.Bounces) { End(); return; }
                count++;
                velocity = Vector2.Reflect(velocity, wall.normal);
                facing = velocity.x < 0f ? -1f : 1f;
                struck.Clear();
                GameEvents.OffHandBounced?.Invoke(hand.Id, position);
                return;
            }
            Vector2 step = velocity * dt;
            IDamageable met = Strike(hand, hand.Damage, position + step * 0.5f, new Vector2(hand.Size + Mathf.Abs(step.x), hand.Size + Mathf.Abs(step.y)), facing, airborne, struck);
            position += step;
            if (met == null || hand.Kind == OffHandKind.Bounce) return;
            if (hand.Kind == OffHandKind.Sticky && met.IsAlive)
            {
                stuckTo = met;
                stuckAt = position - (Vector2)((Component)met).transform.position;
                timer = OffHands.PickDelay;
                age = 0f;
            }
            else Clear();
        }

        private void TickStuck(float dt)
        {
            if (stuckTo as Object == null || !stuckTo.IsAlive || age > StickLimit) { Clear(); return; }
            position = (Vector2)((Component)stuckTo).transform.position + stuckAt;
            timer -= dt;
            // It waits while he is out of reach.
            if (timer > 0f || stuckTo is IFoe reader && !reader.CanBeReached) return;
            IDamageable target = stuckTo;
            Clear();
            GameEvents.OffHandBurst?.Invoke(hand.Id, position);
            owner.ThrownBlow(hand, hand.LateDamage, target, position, facing, airborne);
        }

        private void TickLob(float dt)
        {
            velocity.y -= Gravity * dt;
            if (Strike(hand, hand.Damage, position, Vector2.one * hand.Size, facing, airborne, struck) != null) { Clear(); return; }
            if (Falls(dt, out _)) End();
        }

        private void TickBomb(float dt)
        {
            if (!resting)
            {
                velocity.y -= Gravity * dt;
                if (!Falls(dt, out bool floor) || !floor) return;
                resting = true;
                timer = OffHands.BombFuse;
                GameEvents.OffHandBounced?.Invoke(hand.Id, position);
                return;
            }
            timer -= dt;
            if (timer > 0f) return;
            GameEvents.OffHandBurst?.Invoke(hand.Id, position);
            Strike(hand, hand.Damage, position + new Vector2(0f, hand.Size * 0.3f), Vector2.one * hand.Size, facing, airborne, struck);
            Clear();
        }

        /// <summary>Moves one step. True when it met something: a wall stops its way sideways, the floor stops it for good.</summary>
        private bool Falls(float dt, out bool floor)
        {
            floor = false;
            bool met = false;
            if (Ahead(new Vector2(Mathf.Sign(velocity.x), 0f), Mathf.Abs(velocity.x) * dt + 0.1f, owner.tuning.wallMask, out _)) { velocity.x = 0f; met = true; }
            if (velocity.y < 0f && Ahead(Vector2.down, -velocity.y * dt + 0.15f, owner.tuning.groundMask, out RaycastHit2D ground))
            {
                position = ground.point + new Vector2(0f, 0.15f);
                velocity = Vector2.zero;
                floor = true;
                return true;
            }
            position += velocity * dt;
            return met;
        }

        private void TickHover(float dt)
        {
            if (!resting)
            {
                Vector2 step = velocity * dt;
                bool wall = Ahead(velocity.normalized, step.magnitude + 0.3f, owner.tuning.wallMask, out _);
                if (!wall) position += step;
                if (!wall && (position - start).magnitude < HoverDistance) return;
                resting = true;
                timer = 0.3f;
                return;
            }
            timer -= dt;
            if (timer > 0f) return;
            if (count >= OffHands.Pulses) { Clear(); return; }
            count++;
            timer = OffHands.HoverSeconds / OffHands.Pulses;
            struck.Clear();
            GameEvents.OffHandBurst?.Invoke(hand.Id, position);
            Strike(hand, hand.Damage, position, Vector2.one * hand.Size, facing, airborne, struck);
        }

        private void TickReturn(float dt)
        {
            Vector2 step = velocity * dt;
            if (!returning)
            {
                bool wall = Ahead(velocity.normalized, step.magnitude + 0.2f, owner.tuning.wallMask, out _);
                if (wall || (position - start).magnitude >= ReturnDistance)
                {
                    returning = true;
                    velocity = new Vector2(-velocity.x, -velocity.y);   // back the way it came: he has to be there
                    struck.Clear();
                    return;
                }
            }
            Strike(hand, hand.Damage, position + step * 0.5f, new Vector2(hand.Size + Mathf.Abs(step.x), hand.Size), facing, airborne, struck);
            position += step;
            if (!returning) return;
            Vector2 away = (Vector2)owner.transform.position + new Vector2(0f, 0.9f) - position;
            if (Mathf.Abs(away.x) < 0.7f && Mathf.Abs(away.y) < 1.3f)
            {
                Clear();
                owner.Caught(hand);
            }
            else if (Ahead(velocity.normalized, 0.2f, owner.tuning.wallMask, out _)) End();
        }

        private const float TurnSeconds = 0.3f, CloseEnough = 0.6f;

        /// <summary>Out, a stop in the air, then at the boss wherever he is. Hanging there it hurts nobody.</summary>
        private void TickHang(float dt)
        {
            if (resting)
            {
                timer -= dt;
                if (timer > TurnSeconds) return;
                IFoe seen = owner.NearestFoe(position, out Vector2 middle);
                if (seen != null) PointAt(middle);
                if (timer > 0f || seen == null || !seen.CanBeReached) return;   // it waits while he is out of reach
                resting = false;
                returning = true;
                if (IsFeather) age = 0f;
                struck.Clear();
                GameEvents.OffHandBurst?.Invoke(hand.Id, position);
            }
            // Once it has reached him it flies straight on, or it would circle around somebody it cannot hurt.
            if (returning && count == 0 && owner.NearestFoe(position, out Vector2 aim) != null)
            {
                if ((aim - position).magnitude <= CloseEnough) count = 1;
                else PointAt(aim);
            }
            Vector2 step = velocity * dt;
            bool wall = Ahead(velocity.normalized, step.magnitude + 0.1f, owner.tuning.wallMask, out _);
            if (wall && returning) { End(); return; }
            if (!returning && (wall || (position - start).magnitude >= reach - 0.01f))
            {
                resting = true;
                timer = hang;
                return;
            }
            if (IsFeather && !returning) { position += step; return; }
            IDamageable met = Strike(hand, hand.Damage, position + step * 0.5f, new Vector2(hand.Size + Mathf.Abs(step.x), hand.Size + Mathf.Abs(step.y)), facing, airborne, struck);
            position += step;
            if (met != null) Clear();
        }

        /// <summary>Off the boss, a short way back, then around and at him again. Every meeting counts, up to the last encore.</summary>
        private void TickRicochet(float dt)
        {
            timer -= dt;
            if (count > 0 && timer <= 0f)
            {
                IFoe seen = owner.NearestFoe(position, out Vector2 aim);
                if (seen == null) { End(); return; }
                if (!seen.CanBeReached) { timer = 0f; age -= dt; return; }   // it waits, spinning, while he is out of reach
                if (!returning) { returning = true; struck.Clear(); }
                // The longer it turns the sharper, or it would circle around somebody small.
                float now = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg, way = Mathf.Atan2(aim.y - position.y, aim.x - position.x) * Mathf.Rad2Deg;
                now = Mathf.MoveTowardsAngle(now, way, OffHands.RicochetTurn * Mathf.Rad2Deg * dt * (1f - timer * 6f)) * Mathf.Deg2Rad;
                velocity = new Vector2(Mathf.Cos(now), Mathf.Sin(now)) * hand.Speed;
                facing = velocity.x < 0f ? -1f : 1f;
            }
            Vector2 step = velocity * dt;
            if (Ahead(velocity.normalized, step.magnitude + 0.1f, owner.tuning.wallMask, out RaycastHit2D wall))
            {
                if (count == 0) { End(); return; }
                position = wall.point + wall.normal * 0.15f;
                velocity = Vector2.Reflect(velocity, wall.normal);
                GameEvents.OffHandBounced?.Invoke(hand.Id, position);
                return;
            }
            IDamageable met = count > 0 && !returning ? null : Strike(hand, hand.Damage, position + step * 0.5f, new Vector2(hand.Size + Mathf.Abs(step.x), hand.Size + Mathf.Abs(step.y)), facing, airborne, struck);
            position += step;
            if (met == null) return;
            if (count >= OffHands.Encores || !met.IsAlive)
            {
                GameEvents.OffHandBurst?.Invoke(hand.Id, position);
                Clear();
                return;
            }
            count++;
            returning = false;
            timer = OffHands.RicochetSeconds;
            velocity = new Vector2(-facing * 0.8f, 0.6f) * hand.Speed;   // up and back, where the next way in is free
        }

        private void PointAt(Vector2 target)
        {
            Vector2 way = target - position;
            if (way.sqrMagnitude < 0.0001f) return;
            velocity = way.normalized * hand.Speed;
            facing = velocity.x < 0f ? -1f : 1f;
        }

        // ---------- Shared ----------

        private IDamageable Strike(OffHand what, float damage, Vector2 center, Vector2 size, float side, bool inAir, HashSet<IDamageable> already)
        {
            if (IsFeather) HasHit = true;   // if this blow ends the act, he must not get it back
            IDamageable met = owner.ThrownStrike(what, damage, center, size, side, inAir, already, IsFeather);
            HasHit = met != null || HasHit && !IsFeather;
            return met;
        }

        private void End()
        {
            GameEvents.OffHandBounced?.Invoke(hand.Id, position);
            Clear();
        }

        private bool Ahead(Vector2 direction, float distance, LayerMask mask, out RaycastHit2D first)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(mask);
            int found = Physics2D.Raycast(position, direction, filter, rays, distance);
            for (int i = 0; i < found; i++)
                if (rays[i].distance > 0f) { first = rays[i]; return true; }
            first = default;
            return false;
        }

        private void Show()
        {
            transform.position = position;
            picture.enabled = clip != null;
            if (clip == null) return;
            picture.sprite = clip.frames[Mathf.FloorToInt(age * clip.fps) % clip.frames.Length];
            bool straight = hand.Kind == OffHandKind.Straight || hand.Kind == OffHandKind.Fan || hand.Kind == OffHandKind.Hang || hand.Kind == OffHandKind.Sticky;
            picture.flipX = velocity.x < 0f || !straight && facing < 0f;
            // Pointed things point where they go; the rest turn by themselves.
            float angle = straight && stuckTo == null ? Mathf.Atan2(velocity.y, Mathf.Abs(velocity.x)) * Mathf.Rad2Deg * (velocity.x < 0f ? -1f : 1f) : 0f;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}

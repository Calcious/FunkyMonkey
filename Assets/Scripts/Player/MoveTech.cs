using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>What a Move Tech may read and change on the player using it.</summary>
    public interface IMoveTechUser
    {
        bool IsGrounded { get; }
        Vector2 Velocity { get; set; }
        /// <summary>The direction being held, up to length 1 on each axis.</summary>
        Vector2 Aim { get; }
        /// <summary>Free distance before solid ground or a wall, up to maxDistance.</summary>
        float ClearDistance(Vector2 direction, float maxDistance);
        /// <summary>The way from Funky's middle to the middle of the nearest boss. False when there is nobody he could strike.</summary>
        bool FindFoe(out Vector2 way) { way = Vector2.zero; return false; }
    }

    /// <summary>The one equipped mobility or defensive technique. The controller calls it from FixedUpdate.</summary>
    public interface IMoveTech
    {
        string Id { get; }
        string Clip { get; }
        float Duration { get; }
        bool IsActive { get; }
        /// <summary>True while hits should miss.</summary>
        bool IsEvading { get; }
        /// <summary>True when it carries Funky in a direction, so tapping that direction twice may start it.</summary>
        bool Travels { get; }
        /// <summary>Share of a hit that still hurts: 1 is all of it. Below 1 the hit counts as guarded.</summary>
        float DamageTaken { get; }
        /// <summary>True when a new attack or jump press may end the technique early.</summary>
        bool CanCancel { get; }
        /// <summary>True while the next attack carries a stagger bonus.</summary>
        bool IsCharged { get; }
        /// <summary>Called as an attack starts. Returns its stagger multiplier and uses up the bonus.</summary>
        float ClaimStagger();
        /// <summary>False to let the controller apply gravity.</summary>
        bool HoldsAltitude { get; }
        /// <summary>0 just used, 1 ready. For the HUD.</summary>
        float Ready { get; }

        bool CanUse(IMoveTechUser user);
        void Begin(IMoveTechUser user, float direction);
        void Tick(IMoveTechUser user, float dt);
        void Cancel();
        /// <summary>Runs every step, active or not, for cooldowns and uses.</summary>
        void TickCooldown(IMoveTechUser user, float dt);
    }

    /// <summary>Default Move Tech: a low sidestep with invulnerability. All values are provisional.</summary>
    [Serializable]
    public class DodgeTech : IMoveTech
    {
        public float distance = 3.2f;
        public float duration = 0.28f;
        public float evadeStart = 0f;
        public float evadeEnd = 0.22f;
        [Tooltip("Seconds after the dodge ends.")] public float cooldown = 0.25f;
        [Tooltip("Dodges allowed before landing again.")] public int airUses = 1;
        [Tooltip("Horizontal speed kept when the dodge ends.")] public float exitSpeed = 5f;

        private float time;
        private float cooldownLeft;
        private float direction;
        private int airUsed;

        public string Id => MoveTechIds.Dodge;
        public string Clip => "dodge";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time >= evadeStart && time < evadeEnd;
        public bool Travels => true;
        public float DamageTaken => 1f;
        public bool CanCancel => false;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude { get; private set; }
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f && (user.IsGrounded || airUsed < airUses);

        public void Begin(IMoveTechUser user, float dir)
        {
            IsActive = true;
            time = 0f;
            direction = dir;
            HoldsAltitude = !user.IsGrounded;
            if (HoldsAltitude) airUsed++;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= duration - 0.0001f)
            {
                user.Velocity = new Vector2(direction * exitSpeed, user.Velocity.y);
                Cancel();
                return;
            }

            // The last step is shortened so the distance does not depend on the physics rate.
            float step = distance / duration * Mathf.Min(dt, duration - time);
            step = user.ClearDistance(new Vector2(direction, 0f), step);
            user.Velocity = new Vector2(direction * step / dt, HoldsAltitude ? 0f : user.Velocity.y);
            time += dt;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = false;
            HoldsAltitude = false;
            cooldownLeft = cooldown;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (IsActive) return;
            if (cooldownLeft > 0f) cooldownLeft -= dt;
            if (user.IsGrounded) airUsed = 0;
        }
    }
}

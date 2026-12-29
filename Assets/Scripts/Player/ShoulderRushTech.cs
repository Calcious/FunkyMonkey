using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Kurt Crowbain's Move Tech. Funky lowers a shoulder and barges through: hits hurt far less and nothing stops him, but
    /// nothing misses him either. An attack may start straight out of it. All values are provisional.
    /// </summary>
    [Serializable]
    public class ShoulderRushTech : IMoveTech
    {
        public float distance = 4.2f;
        public float duration = 0.32f;
        [Range(0f, 1f), Tooltip("Share of damage that gets through.")] public float damageTaken = 0.35f;
        [Tooltip("An attack or jump may end the rush after this long.")] public float cancelAfter = 0.14f;
        [Tooltip("Seconds after it ends.")] public float cooldown = 0.55f;
        [Tooltip("Rushes allowed before landing again.")] public int airUses = 1;
        [Tooltip("Horizontal speed kept when it ends.")] public float exitSpeed = 7f;

        private float time, cooldownLeft, direction;
        private int airUsed;

        public string Id => MoveTechIds.ShoulderRush;
        public string Clip => "shoulder_rush";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => false;
        public bool Travels => true;
        public float DamageTaken => IsActive ? damageTaken : 1f;
        public bool CanCancel => IsActive && time >= cancelAfter;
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

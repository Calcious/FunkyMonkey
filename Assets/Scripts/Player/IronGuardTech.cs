using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Metal Goat's Move Tech. Funky stands still and turns to iron: hits barely hurt and cannot push him,
    /// and his next attack staggers much more. All values are provisional.
    /// </summary>
    [Serializable]
    public class IronGuardTech : IMoveTech
    {
        public float duration = 0.6f;
        [Range(0f, 1f), Tooltip("Share of damage that gets through.")] public float damageTaken = 0.2f;
        [Tooltip("An attack or jump may end the guard after this long.")] public float cancelAfter = 0.15f;
        [Tooltip("Seconds after the guard ends.")] public float cooldown = 0.8f;
        public float staggerMultiplier = 7.5f;
        [Tooltip("The bonus is meant for the very next attack: it is lost this long after the guard ends.")] public float chargeSeconds = 1.25f;
        [Tooltip("How quickly he stops, in units per second squared.")] public float braking = 160f;

        private float time, cooldownLeft, chargeLeft;

        public string Id => MoveTechIds.IronGuard;
        public string Clip => "iron_guard";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => false;
        public bool Travels => false;
        public float DamageTaken => IsActive ? damageTaken : 1f;
        public bool CanCancel => IsActive && time >= cancelAfter;
        public bool IsCharged => chargeLeft > 0f;
        public bool HoldsAltitude => false;
        /// <summary>1 just charged, 0 lost.</summary>
        public float ChargeLeft => chargeSeconds <= 0f ? 0f : Mathf.Clamp01(chargeLeft / chargeSeconds);
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f;

        public void Begin(IMoveTechUser user, float direction)
        {
            IsActive = true;
            time = 0f;
            chargeLeft = chargeSeconds;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= duration - 0.0001f) { Cancel(); return; }
            user.Velocity = new Vector2(Mathf.MoveTowards(user.Velocity.x, 0f, braking * dt), user.Velocity.y);
            time += dt;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = false;
            cooldownLeft = cooldown;
        }

        public float ClaimStagger()
        {
            if (!IsCharged) return 1f;
            chargeLeft = 0f;
            return staggerMultiplier;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (IsActive) return;
            if (cooldownLeft > 0f) cooldownLeft -= dt;
            if (chargeLeft > 0f) chargeLeft -= dt;
        }
    }
}

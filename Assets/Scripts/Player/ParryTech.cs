using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// MC Bamboo's Move Tech. A flick of the blade: a blow that lands in the first moment is stopped cold, knocks the boss off
    /// balance and strengthens Funky's next attack. Too early or too late it does nothing at all. All values are provisional.
    /// </summary>
    [Serializable]
    public class ParryTech : IMoveTech
    {
        [Tooltip("Seconds in which a blow is stopped.")] public float window = 0.2f;
        [Tooltip("Length of a parry that stopped nothing. After the window he is open.")] public float duration = 0.45f;
        [Tooltip("Length of the pose after a stopped blow. He may attack out of it at once.")] public float successSeconds = 0.35f;
        [Tooltip("Seconds after a parry that stopped nothing. A good one is ready again at once.")] public float cooldown = 0.35f;
        [Tooltip("Stagger for the boss when his own blow is stopped, and for anything he threw.")] public float bossStagger = 35f, thrownStagger = 12f;
        [Tooltip("Seconds without further damage after a stopped blow.")] public float safeSeconds = 0.5f;
        [Tooltip("Stagger of the next attack, if it comes within chargeSeconds.")] public float staggerMultiplier = 2f;
        public float chargeSeconds = 1.4f;
        [Tooltip("How quickly he stops, in units per second squared.")] public float braking = 160f;

        private float time, cooldownLeft, chargeLeft;

        public string Id => MoveTechIds.Parry;
        public string Clip => "parry";
        public const string SuccessClip = "parry_hit";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool Succeeded { get; private set; }
        /// <summary>True while a blow would be stopped.</summary>
        public bool IsReady => IsActive && (Succeeded || time < window);
        public bool IsEvading => false;
        public bool Travels => false;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && Succeeded;
        public bool IsCharged => chargeLeft > 0f;
        public float ChargeLeft => chargeLeft;
        public bool HoldsAltitude => false;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f;

        public void Begin(IMoveTechUser user, float direction)
        {
            IsActive = true;
            Succeeded = false;
            time = 0f;
        }

        /// <summary>A blow was stopped.</summary>
        public void Succeed()
        {
            if (!IsActive) return;
            Succeeded = true;
            time = 0f;
            chargeLeft = chargeSeconds;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= (Succeeded ? successSeconds : duration) - 0.0001f) { Cancel(); return; }
            user.Velocity = new Vector2(Mathf.MoveTowards(user.Velocity.x, 0f, braking * dt), user.Velocity.y);
            time += dt;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = false;
            cooldownLeft = Succeeded ? 0f : cooldown;
            Succeeded = false;
        }

        public float ClaimStagger()
        {
            if (!IsCharged) return 1f;
            chargeLeft = 0f;
            return staggerMultiplier;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (chargeLeft > 0f && !IsActive) chargeLeft -= dt;
            if (!IsActive && cooldownLeft > 0f) cooldownLeft -= dt;
        }
    }
}

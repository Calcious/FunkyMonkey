using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Bass Peacock's Move Tech, shown as "Bass Drop". Funky shoots up out of reach, hangs for a moment, can be steered, and
    /// comes down like a speaker off a roof: the landing sends a shockwave to both sides. All values are provisional.
    /// </summary>
    [Serializable]
    public class BassLeapTech : IMoveTech
    {
        public float height = 5f;
        public float riseSeconds = 0.3f, hangSeconds = 0.12f;
        public float steerSpeed = 11f, diveSpeed = 34f;
        [Tooltip("Hits miss while he shoots up.")] public float evadeSeconds = 0.3f;
        [Tooltip("The dive ends here even without ground.")] public float maxSeconds = 1.2f;
        [Tooltip("Seconds after landing.")] public float cooldown = 0.9f;
        [Tooltip("Leaps allowed before landing again.")] public int airUses = 1;
        public HitWindow shock = new HitWindow { offset = new Vector2(0f, 0.7f), size = new Vector2(5f, 1.6f), damage = 9f, stagger = 14f, knockback = 3f, hitstop = 0.07f };

        private float time, cooldownLeft;
        private int airUsed;

        public string Id => MoveTechIds.BassLeap;
        public string Clip => "bass_leap";
        public float Duration => 0f;   // the clip keeps its own pace and holds its last pose until he lands
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time < evadeSeconds;
        public bool Travels => false;   // a double tap means "go that way", and this goes up
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && time >= riseSeconds && time < riseSeconds + hangSeconds;   // attack from up there instead
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude => IsActive;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);
        /// <summary>True for the one step in which he hits the ground.</summary>
        public bool Landed { get; private set; }

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f && (user.IsGrounded || airUsed < airUses);

        public void Begin(IMoveTechUser user, float dir)
        {
            IsActive = true;
            Landed = false;
            time = 0f;
            if (!user.IsGrounded) airUsed++;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            bool diving = time >= riseSeconds + hangSeconds;
            if (diving && (user.IsGrounded || time >= maxSeconds))
            {
                Landed = user.IsGrounded;
                user.Velocity = Vector2.zero;
                Cancel();
                return;
            }
            // Fast at first, slowing towards the top, so it reads as a kick off the ground.
            float up = time < riseSeconds ? height / riseSeconds * 2f * (1f - time / riseSeconds) : diving ? -diveSpeed : 0f;
            user.Velocity = new Vector2(user.Aim.x * steerSpeed * (diving ? 0.5f : 1f), up);
            time += dt;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = false;
            cooldownLeft = cooldown;
        }

        /// <returns>True once per landing.</returns>
        public bool ClaimLanding()
        {
            bool landed = Landed;
            Landed = false;
            return landed;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (IsActive) return;
            if (cooldownLeft > 0f) cooldownLeft -= dt;
            if (user.IsGrounded) airUsed = 0;
        }
    }
}

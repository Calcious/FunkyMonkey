using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Mainstream Mantis's Move Tech. Funky freezes. A blow that lands on him in that time only cuts a leaf: he is already somewhere
    /// else, behind the boss, and strikes. Unlike a parry nothing is stopped and nothing is staggered; he changes place.
    /// Where he comes out is up to the controller, which knows the walls. All values are provisional.
    /// </summary>
    [Serializable]
    public class StandStillTech : IMoveTech
    {
        [Tooltip("Seconds in which a blow meets a leaf.")] public float window = 0.35f;
        [Tooltip("Length of a freeze that nobody struck. After the window he is open.")] public float duration = 0.55f;
        [Tooltip("Length of the strike from behind.")] public float strikeSeconds = 0.4f;
        [Tooltip("From here an attack or a jump may cut the strike short.")] public float strikeCancel = 0.18f;
        [Tooltip("Seconds after it ends.")] public float cooldown = 1.2f;
        [Tooltip("Seconds without damage from the moment he is gone.")] public float safeSeconds = 0.6f;
        [Tooltip("Freezes allowed before landing again.")] public int airUses = 1;
        [Tooltip("The strike, measured from his feet where he comes out.")] public HitWindow strike = new HitWindow
        {
            time = 0.1f, duration = 0.06f, offset = new Vector2(1.3f, 0.9f), size = new Vector2(3f, 2.2f), damage = 14f, stagger = 6f, knockback = 2f, hitstop = 0.06f
        };

        public const string StrikeClip = "stand_still_strike";

        private float time, cooldownLeft;
        private int airUsed;
        private bool slipping, blowDue, striking;

        public string Id => MoveTechIds.StandStill;
        public string Clip => "stand_still";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        /// <summary>A blow would meet a leaf.</summary>
        public bool IsReady => IsActive && !slipping && !striking && time < window;
        public bool IsStriking => IsActive && striking;
        public bool IsEvading => false;
        public bool Travels => false;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && !slipping && (striking ? time >= strikeCancel : time >= window);
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude => IsActive && (striking ? time < strikeCancel : time < window);
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f && (user.IsGrounded || airUsed < airUses);

        public void Begin(IMoveTechUser user, float direction)
        {
            IsActive = true;
            slipping = striking = blowDue = false;
            time = 0f;
            if (!user.IsGrounded) airUsed++;
        }

        /// <summary>A blow has landed where he stood. The controller brings him out in the next step.</summary>
        public void Slip() => slipping = IsReady;

        /// <summary>True once after a slip.</summary>
        public bool ClaimSlip()
        {
            if (!slipping) return false;
            slipping = false;
            return true;
        }

        /// <summary>He has come out behind somebody.</summary>
        public void Strike()
        {
            if (!IsActive) return;
            striking = blowDue = true;
            time = 0f;
        }

        /// <summary>True once, at the moment the strike lands.</summary>
        public bool ClaimBlow()
        {
            if (!striking || !blowDue || time < strike.time - 0.0001f) return false;
            blowDue = false;
            return true;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= (striking ? strikeSeconds : duration) - 0.0001f) { Cancel(); return; }
            user.Velocity = HoldsAltitude ? Vector2.zero : new Vector2(0f, user.Velocity.y);
            time += dt;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = slipping = striking = blowDue = false;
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

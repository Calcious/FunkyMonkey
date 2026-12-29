using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Punk Rat's Move Tech. Funky drops low and bolts. He has three in a row, each of which comes back on its own, but almost
    /// no safety: it is for being somewhere else, not for slipping through a blow. All values are provisional.
    /// </summary>
    [Serializable]
    public class ScurryTech : IMoveTech
    {
        public float distance = 2.8f;
        public float duration = 0.14f;
        [Tooltip("Hits miss this long. The shortest of all techniques.")] public float evadeSeconds = 0.08f;
        [Tooltip("An attack or jump may end the bolt after this long.")] public float cancelAfter = 0.06f;
        public int charges = 3;
        [Tooltip("Seconds until one charge is back. They return one after the other.")] public float recharge = 0.9f;
        [Tooltip("Horizontal speed kept when it ends.")] public float exitSpeed = 8f;

        private float time, direction, returning;
        private int used;

        public string Id => MoveTechIds.Scurry;
        public string Clip => "scurry";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time < evadeSeconds;
        public bool Travels => true;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && time >= cancelAfter;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude { get; private set; }
        public int ChargesLeft => charges - used;
        /// <summary>All three together, so the bar shows how many are left.</summary>
        public float Ready => charges <= 0 ? 1f : Mathf.Clamp01((ChargesLeft + (used > 0 ? returning / Mathf.Max(0.01f, recharge) : 0f)) / charges);

        public bool CanUse(IMoveTechUser user) => !IsActive && ChargesLeft > 0;

        public void Begin(IMoveTechUser user, float dir)
        {
            IsActive = true;
            time = 0f;
            direction = dir;
            HoldsAltitude = !user.IsGrounded;
            used++;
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
            IsActive = false;
            HoldsAltitude = false;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (used == 0 || IsActive) return;
            returning += dt;
            if (returning < recharge) return;
            returning = 0f;
            used--;
        }
    }
}

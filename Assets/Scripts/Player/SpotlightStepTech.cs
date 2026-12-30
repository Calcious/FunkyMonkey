using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Electro Pop Flamingo's Move Tech. Funky dances along a small curve and stands behind the boss, if he is close enough;
    /// otherwise a few steps further on. Safe for a long time, and the combo goes on where it was. All values are provisional.
    /// </summary>
    [Serializable]
    public class SpotlightStepTech : IMoveTech
    {
        [Tooltip("He steps behind a boss no further away than this.")] public float reach = 8f;
        [Tooltip("So far past the middle of the boss.")] public float behind = 1.8f;
        [Tooltip("How far he goes without a boss.")] public float distance = 4f;
        public float duration = 0.45f;
        [Tooltip("The step takes this long; the rest is a pose. From here on an attack or jump may end it.")] public float arriveAfter = 0.3f;
        [Tooltip("Up to here he follows a boss who moves.")] public float aimSeconds = 0.2f;
        [Tooltip("Hits miss this long.")] public float evadeSeconds = 0.4f;
        [Tooltip("Height of the curve.")] public float curve = 0.7f;
        [Tooltip("Seconds after it ends.")] public float cooldown = 1.9f;

        private const float Tiny = 0.0001f;

        private float time, cooldownLeft, left, side, height;
        private bool toFoe, arrived, stands;

        public string Id => MoveTechIds.SpotlightStep;
        public string Clip => "spotlight_step";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time < evadeSeconds - Tiny;
        public bool Travels => true;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && time >= arriveAfter - Tiny;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude => IsActive && time < arriveAfter - Tiny;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f;

        public void Begin(IMoveTechUser user, float facing)
        {
            IsActive = true;
            arrived = stands = false;
            time = height = 0f;
            toFoe = user.FindFoe(out Vector2 way) && way.magnitude <= reach;
            side = toFoe && way.x != 0f ? Mathf.Sign(way.x) : facing < 0f ? -1f : 1f;
            left = toFoe ? way.x + side * behind : side * distance;
        }

        /// <summary>True once per step, when he stands behind the boss and has to turn around to him.</summary>
        public bool ClaimArrival()
        {
            if (!arrived) return false;
            arrived = false;
            return toFoe;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= duration - Tiny) { Cancel(); return; }
            if (time >= arriveAfter - Tiny)
            {
                user.Velocity = new Vector2(0f, stands ? user.Velocity.y : 0f);   // the way down the curve does not go on into a fall
                stands = true;
                time += dt;
                return;
            }
            if (toFoe && time < aimSeconds && user.FindFoe(out Vector2 way)) left = way.x + side * behind;
            // The same way at any physics rate: the rest of it over the rest of the time.
            float step = left * Mathf.Min(1f, dt / (arriveAfter - time)), share = Mathf.Min(1f, (time + dt) / arriveAfter);
            float clear = user.ClearDistance(new Vector2(step < 0f ? -1f : 1f, 0f), Mathf.Abs(step)) * (step < 0f ? -1f : 1f);
            left -= step;
            float next = curve * Mathf.Sin(share * Mathf.PI), lift = next - height;
            height = next;
            if (lift != 0f) lift = Mathf.Sign(lift) * user.ClearDistance(new Vector2(0f, Mathf.Sign(lift)), Mathf.Abs(lift));
            user.Velocity = new Vector2(clear, lift) / dt;
            time += dt;
            if (time < arriveAfter - Tiny) return;
            arrived = true;
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = false;
            cooldownLeft = cooldown;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (!IsActive && cooldownLeft > 0f) cooldownLeft -= dt;
        }
    }
}

using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Emo Owl's Move Tech. Funky turns into a shadow of feathers and glides a long way, right through the boss, steering up or
    /// down. The longest of all techniques, and slow to come back. All values are provisional.
    /// </summary>
    [Serializable]
    public class ShadowGlideTech : IMoveTech
    {
        public float distance = 6f;
        [Tooltip("The most he can climb or sink on the way.")] public float height = 3f;
        public float duration = 0.55f;
        [Tooltip("Hits miss this long.")] public float evadeSeconds = 0.4f;
        [Tooltip("An attack or jump may end the glide after this long.")] public float cancelAfter = 0.18f;
        [Tooltip("Seconds after it ends.")] public float cooldown = 1.7f;
        [Tooltip("Horizontal speed kept when it ends.")] public float exitSpeed = 4f;
        [Range(0f, 0.9f), Tooltip("0 glides at one speed. Higher starts faster and ends softer.")] public float ease = 0.5f;

        private const float StickHeld = 0.2f, Tiny = 0.0001f;

        private float time, cooldownLeft, travelled, direction;

        public string Id => MoveTechIds.ShadowGlide;
        public string Clip => "shadow_glide";
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time < evadeSeconds;
        public bool Travels => true;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && time >= cancelAfter;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude => IsActive;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f;

        public void Begin(IMoveTechUser user, float dir)
        {
            IsActive = true;
            time = travelled = 0f;
            direction = dir < 0f ? -1f : 1f;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= duration - Tiny)
            {
                user.Velocity = new Vector2(direction * exitSpeed, 0f);
                Cancel();
                return;
            }
            // How far along he should be when this step ends; the same total at any physics rate.
            float share = Mathf.Clamp01((time + dt) / duration), goal = distance * share * (1f + ease * (1f - share));
            float forward = user.ClearDistance(new Vector2(direction, 0f), goal - travelled);
            travelled = goal;
            float lift = Mathf.Abs(user.Aim.y) > StickHeld ? Mathf.Clamp(user.Aim.y, -1f, 1f) * height / duration * Mathf.Min(dt, duration - time) : 0f;
            if (lift != 0f) lift = Mathf.Sign(lift) * user.ClearDistance(new Vector2(0f, Mathf.Sign(lift)), Mathf.Abs(lift));
            user.Velocity = new Vector2(direction * forward, lift) / dt;
            time += dt;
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

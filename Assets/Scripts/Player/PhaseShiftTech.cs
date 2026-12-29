using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Synth Hawk's Move Tech. Funky folds into a line of light and unfolds a fixed distance away, in whichever of the
    /// eight directions is held. Nothing can touch him on the way. It does not attack. All values are provisional.
    /// </summary>
    [Serializable]
    public class PhaseShiftTech : IMoveTech
    {
        public float distance = 4f;
        [Tooltip("Folding, travelling and unfolding, in seconds.")] public float foldSeconds = 0.08f, travelSeconds = 0.06f, unfoldSeconds = 0.1f;
        [Tooltip("Seconds after it ends.")] public float cooldown = 0.5f;
        [Tooltip("Uses allowed before landing again.")] public int airUses = 1;

        private float time, cooldownLeft, travelled;
        private Vector2 direction;
        private int airUsed;

        public string Id => MoveTechIds.PhaseShift;
        public string Clip => "phase_shift";
        public float Duration => foldSeconds + travelSeconds + unfoldSeconds;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive;
        public bool Travels => true;
        public float DamageTaken => 1f;
        /// <summary>True once he stands at the far end, so an attack or jump may follow at once.</summary>
        public bool Arrived => IsActive && time >= foldSeconds + travelSeconds - 0.0001f;
        public bool CanCancel => Arrived;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude => IsActive;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f && (user.IsGrounded || airUsed < airUses);

        public void Begin(IMoveTechUser user, float facing)
        {
            IsActive = true;
            time = travelled = 0f;
            direction = Direction(user.Aim, facing, user.IsGrounded);
            if (!user.IsGrounded || direction.y > 0f) airUsed++;
        }

        /// <summary>The held direction snapped to eight ways; forward when nothing useful is held.</summary>
        public static Vector2 Direction(Vector2 aim, float facing, bool grounded)
        {
            float x = Mathf.Abs(aim.x) > 0.4f ? Mathf.Sign(aim.x) : 0f, y = Mathf.Abs(aim.y) > 0.4f ? Mathf.Sign(aim.y) : 0f;
            if (grounded && y < 0f) y = 0f;
            return x == 0f && y == 0f ? new Vector2(facing < 0f ? -1f : 1f, 0f) : new Vector2(x, y).normalized;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= Duration - 0.0001f) { Cancel(); user.Velocity = Vector2.zero; return; }

            // How far along he should be when this step ends; the same total at any physics rate.
            float goal = distance * Mathf.Clamp01((time + dt - foldSeconds) / Mathf.Max(0.001f, travelSeconds));
            float step = user.ClearDistance(direction, goal - travelled);
            travelled = goal;
            user.Velocity = direction * (step / dt);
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
            if (IsActive) return;
            if (cooldownLeft > 0f) cooldownLeft -= dt;
            if (user.IsGrounded) airUsed = 0;
        }
    }
}

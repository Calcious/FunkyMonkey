using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Punk Rat's Move Tech. One press and Funky drops low and bolts three times in a row. Before each bolt he looks where the
    /// stick points. Almost no safety: it is for being somewhere else, not for slipping through a blow. All values are provisional.
    /// </summary>
    [Serializable]
    public class ScurryTech : IMoveTech
    {
        [Tooltip("Of each bolt.")] public float distance = 2.8f;
        [Tooltip("Seconds of each bolt, and of the breath between two.")] public float duration = 0.14f, pause = 0.05f;
        public int bolts = 3;
        [Tooltip("Hits miss this long at the start of every bolt. The shortest of all techniques.")] public float evadeSeconds = 0.08f;
        [Tooltip("An attack or jump may end the run this long after a bolt began.")] public float cancelAfter = 0.06f;
        [Tooltip("Seconds after the run ends.")] public float cooldown = 2.2f;
        [Tooltip("Horizontal speed kept when it ends.")] public float exitSpeed = 8f;

        private const float StickHeld = 0.1f, Tiny = 0.0001f;

        private float time, cooldownLeft;   // time counts from the start of the present bolt
        private int bolt;
        private bool fresh;

        public string Id => MoveTechIds.Scurry;
        public string Clip => "scurry";
        /// <summary>Of one bolt, like the clip.</summary>
        public float Duration => duration;
        public bool IsActive { get; private set; }
        public bool IsEvading => IsActive && time < evadeSeconds;
        public bool Travels => true;
        public float DamageTaken => 1f;
        public bool CanCancel => IsActive && time >= cancelAfter;
        public bool IsCharged => false;
        public float ClaimStagger() => 1f;
        public bool HoldsAltitude { get; private set; }
        /// <summary>Where the present bolt goes: -1 or 1.</summary>
        public float Direction { get; private set; } = 1f;
        /// <summary>All bolts while a run is ready, none before. Effects watch it to see it come back.</summary>
        public int ChargesLeft => IsActive || cooldownLeft > 0f ? 0 : bolts;
        public float Ready => IsActive ? 0f : cooldown <= 0f ? 1f : 1f - Mathf.Clamp01(cooldownLeft / cooldown);

        public bool CanUse(IMoveTechUser user) => !IsActive && cooldownLeft <= 0f;

        public void Begin(IMoveTechUser user, float dir)
        {
            IsActive = true;
            HoldsAltitude = false;
            bolt = 0;
            Bolt(user, dir);
            fresh = false;   // the press itself announces the first one
        }

        private void Bolt(IMoveTechUser user, float dir)
        {
            bolt++;
            time = 0f;
            Direction = dir < 0f ? -1f : 1f;
            HoldsAltitude |= !user.IsGrounded;   // also when he has run off an edge
            fresh = true;
        }

        /// <returns>True once for every bolt after the first.</returns>
        public bool ClaimBolt()
        {
            bool claimed = fresh;
            fresh = false;
            return claimed;
        }

        public void Tick(IMoveTechUser user, float dt)
        {
            if (!IsActive) return;
            if (time >= duration - Tiny)
            {
                if (bolt >= bolts) { Finish(user, exitSpeed); return; }
                if (time < duration + pause - Tiny)
                {
                    Move(user, 0f);
                    time += dt;
                    return;
                }
                Bolt(user, Mathf.Abs(user.Aim.x) > StickHeld ? user.Aim.x : Direction);
            }
            // The last step is shortened so the distance does not depend on the physics rate.
            float wanted = distance / duration * Mathf.Min(dt, duration - time);
            float step = user.ClearDistance(new Vector2(Direction, 0f), wanted);
            // A wall ends the run, but not before the short moment of safety he paid for.
            if (step < 0.01f && time >= evadeSeconds - Tiny) { Finish(user, 0f); return; }
            Move(user, Direction * step / dt);
            time += dt;
        }

        private void Move(IMoveTechUser user, float speed) => user.Velocity = new Vector2(speed, HoldsAltitude ? 0f : user.Velocity.y);

        private void Finish(IMoveTechUser user, float speed)
        {
            Move(user, Direction * speed);
            Cancel();
        }

        public void Cancel()
        {
            if (!IsActive) return;
            IsActive = HoldsAltitude = fresh = false;
            cooldownLeft = cooldown;
        }

        public void TickCooldown(IMoveTechUser user, float dt)
        {
            if (!IsActive && cooldownLeft > 0f) cooldownLeft -= dt;
        }
    }
}

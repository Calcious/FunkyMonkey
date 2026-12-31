using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Movement feel. All values are provisional.</summary>
    [Serializable]
    public class PlayerTuning
    {
        [Header("Run")]
        public float runSpeed = 7f;
        public float groundAcceleration = 70f;
        public float groundDeceleration = 85f;
        public float airAcceleration = 45f;
        [Tooltip("Units run between footstep events.")] public float footstepDistance = 1.3f;

        [Header("Jump")]
        public float jumpVelocity = 17.5f;
        [Tooltip("Extra jumps before touching the ground again.")] public int airJumps = 1;
        public float airJumpVelocity = 15.5f;
        public float gravity = 50f;
        public float fallGravityMultiplier = 1.5f;
        public float maxFallSpeed = 22f;
        [Tooltip("Upward speed kept when jump is released early.")] public float jumpCutMultiplier = 0.45f;
        public float coyoteTime = 0.1f;
        public float dropThroughTime = 0.25f;

        [Header("Input buffers (unscaled seconds)")]
        public float jumpBuffer = 0.12f;
        public float attackBuffer = 0.2f;
        public float moveTechBuffer = 0.15f;
        public float healBuffer = 0.1f;
        public float remixBuffer = 0.2f;
        public float offHandBuffer = 0.15f;
        public float swordBuffer = 0.1f;

        [Header("Walls")]
        public float wallHangSeconds = 0.7f;
        public float wallSlideSpeed = 3.2f;
        [Tooltip("He does not grab while rising faster than this.")] public float wallGrabRise = 3f;
        [Tooltip("Nor with the floor closer than this.")] public float wallFloorGap = 0.8f;
        [Tooltip("Holding away from the wall this long lets go.")] public float wallAwaySeconds = 0.12f;
        public Vector2 wallJumpSpeed = new Vector2(9f, 16f);
        [Tooltip("Each further jump off the same wall is this much weaker.")] public float wallJumpFade = 0.25f;
        [Tooltip("Steering back does nothing for so long.")] public float wallPushSeconds = 0.18f;

        [Header("Attack and hurt")]
        [Tooltip("Forward attack motion stops this far from a boss.")] public float attackStopDistance = 0.15f;
        public float hurtDuration = 0.28f;
        public float hurtLift = 4f;
        [Tooltip("Horizontal speed when hit, per point of knockback.")] public float knockbackSpeed = 1f;
        public float landPoseTime = 0.1f;
        [Tooltip("Seconds of standing still before the restless idle.")] public float fidgetAfter = 4f;

        [Header("Layers")]
        public LayerMask groundMask = (1 << 8) | (1 << 11);
        public LayerMask oneWayMask = 1 << 11;
        public LayerMask wallMask = 1 << 8;
        public LayerMask hitMask = 1 << 10;
    }
}

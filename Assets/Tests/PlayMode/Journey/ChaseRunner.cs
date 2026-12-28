using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays the Stampede the way a player would: run, jump what is in the way, dash through fire. Call once per frame.</summary>
    public static class ChaseRunner
    {
        public static void Step(PlayerController player, MetalGoatBoss goat, ScriptedPlayerInput input)
        {
            ChaseCourse course = goat.chase;
            input.Move = new Vector2(course.direction, 0f);
            input.JumpHeld = true;
            Vector2 at = player.transform.position;
            float me = course.Along(at.x);
            foreach (ChaseObstacle o in course.obstacles)
            {
                if (o.Broken) continue;
                float near = o.distance - o.halfWidth - me;
                if (near < -0.5f || near > 2.4f) continue;
                switch (o.kind)
                {
                    case ChaseObstacleKind.Barrier:
                        if (player.IsGrounded && near < 1.9f) input.PressJump();
                        else if (!player.IsGrounded && near < 0.9f && player.GetComponent<Rigidbody2D>().linearVelocity.y < 0f && at.y < 2.4f) input.PressJump();
                        break;
                    case ChaseObstacleKind.Spikes:
                        if (player.IsGrounded && at.y < 1f && near < 0.9f) input.PressJump();
                        break;
                    case ChaseObstacleKind.FireGate:
                        if (near < 1.2f && near > -0.2f && o.fire != null && o.fire.activeSelf) input.PressMoveTech();
                        break;
                }
            }
            foreach (BossHazard h in goat.hazards.All)
            {
                if (h == null || !h.InUse || Mathf.Abs(h.Spec.Velocity.x) < 0.1f) continue;
                float near = course.Along(h.Position.x) - me;
                if (near > 0f && near < 2.6f && player.IsGrounded) input.PressJump();
            }
        }
    }
}

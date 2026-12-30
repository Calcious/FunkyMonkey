using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Runs over the owl's bridge the way a player would: jump at the edge, over walls and dives, wait for the censer. Call once per frame.</summary>
    public static class OwlBridgePilot
    {
        private const float Speed = 7f, HalfBody = 0.35f, BodyHeight = 1.5f;

        private const float Finger = 0.16f;
        private static float pressed = -1f;

        /// <summary>One press at a time. Pressing in every frame would spend the second jump together with the first.</summary>
        private static void Jump(ScriptedPlayerInput input)
        {
            if (Time.time >= pressed && Time.time < pressed + Finger) return;
            pressed = Time.time;
            input.PressJump();
        }

        public static BridgeCourse On(BossController boss) => boss.stages != null && boss.stages.Under != null ? boss.stages.Under.course : null;

        public static void Step(PlayerController player, BridgeCourse course, ScriptedPlayerInput input)
        {
            input.Move = new Vector2(course.direction, 0f);
            input.JumpHeld = true;
            if (course.Carrying) return;
            float me = course.Along(player.transform.position.x), height = player.transform.position.y - course.transform.position.y;
            float up = player.GetComponent<Rigidbody2D>().linearVelocity.y;
            if (me < -1f) return;
            if (player.IsGrounded)
            {
                if (course.Diving) { Jump(input); return; }
                foreach (BridgePiece p in course.pieces)
                {
                    if (p.Gone) continue;
                    float near = p.distance - p.halfWidth - HalfBody - me;
                    if (p.kind == BridgePieceKind.Wall && height < p.top - 0.2f && near > -0.1f && near < 1.8f) { Jump(input); return; }
                    if (p.kind != BridgePieceKind.Censer || p.distance - me > 8f || me > p.distance + 5f) continue;
                    if (!Hits(course, p, me, height, Speed, false)) continue;
                    if (!Hits(course, p, me, height, Speed, true)) { Jump(input); return; }
                    if (!Hits(course, p, me, height, 0f, false)) { input.Move = Vector2.zero; return; }
                }
                if (!IsGround(course, me + 0.3f, height)) Jump(input);
                return;
            }
            // Falling short? The second jump is for that.
            if (up < 0f && height > -2f && !IsGround(course, me + Speed * FallTime(height + 0.1f, -up), height)) Jump(input);
            foreach (BridgePiece p in course.pieces)
                if (p.kind == BridgePieceKind.Wall && !p.Gone && up < 0f && height < p.top && p.distance - p.halfWidth - me is > -0.1f and < 0.8f) Jump(input);
        }

        private static float FallTime(float height, float down) => (-down + Mathf.Sqrt(down * down + 2f * 75f * Mathf.Max(0f, height))) / 75f;

        /// <summary>Something to stand on there, not higher than he is now.</summary>
        private static bool IsGround(BridgeCourse course, float at, float height)
        {
            if (at >= course.length || at < 0f) return true;
            foreach (BridgeSpan s in course.spans) if (at > s.start - 0.2f && at < s.to + 0.2f) return true;
            foreach (BridgePiece p in course.pieces)
                if (p.kind == BridgePieceKind.Crumble && !p.Gone && p.top < height + 0.15f && Mathf.Abs(at - p.distance) < p.halfWidth + 0.2f) return true;
            return false;
        }

        private static bool Hits(BridgeCourse course, BridgePiece censer, float me, float height, float speed, bool jump)
        {
            for (float t = 0f; t < (jump ? 0.64f : 1.2f); t += 0.04f)
            {
                Vector2 at = course.CenserIn(censer, t);
                float feet = height + (!jump ? 0f : t < 0.35f ? 17.5f * t - 25f * t * t : 3.06f - 37.5f * (t - 0.35f) * (t - 0.35f));
                if (Mathf.Abs(at.x - me - speed * t) < course.censerSize.x * 0.5f + HalfBody + 0.15f && at.y - course.censerSize.y * 0.5f < feet + BodyHeight + 0.1f && at.y + course.censerSize.y * 0.5f > feet - 0.1f) return true;
            }
            return false;
        }
    }
}

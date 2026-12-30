using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Runs along the flamingo's parade the way a player would. Cannons, drums and lifts do their part by themselves. Call once per frame.</summary>
    public static class ParadePilot
    {
        private const float Speed = 7f, Finger = 0.16f;
        private static float pressed = -1f;

        private static void Jump(ScriptedPlayerInput input)
        {
            if (Time.time >= pressed && Time.time < pressed + Finger) return;
            pressed = Time.time;
            input.PressJump();
        }

        public static ParadeCourse On(BossController boss) => boss.stages != null && boss.stages.Under != null ? boss.stages.Under.course as ParadeCourse : null;

        public static void Step(PlayerController player, ParadeCourse course, ScriptedPlayerInput input)
        {
            input.Move = new Vector2(course.direction, 0f);
            input.JumpHeld = true;
            if (course.Carrying) return;
            float me = course.Along(player.transform.position.x), height = player.transform.position.y - course.transform.position.y;
            float up = player.GetComponent<Rigidbody2D>().linearVelocity.y;
            if (me < -1f) return;
            if (player.IsGrounded)
            {
                if (course.Spinning && !course.SpinsHigh && course.SpinAt - me is > 0f and < 4f) { Jump(input); return; }
                foreach (BridgePiece p in course.pieces)
                {
                    if (p.Gone) continue;
                    // The cannon does it.
                    if (p.kind == BridgePieceKind.Cannon && me > p.distance - 2.5f && me < p.distance + 1.5f) return;
                    if (p.kind == BridgePieceKind.Wall && height < p.top - 0.2f && p.distance - p.halfWidth - 0.35f - me is > -0.1f and < 1.2f) { Jump(input); return; }
                }
                if (!IsGround(course, me + 0.3f, height)) Jump(input);
                return;
            }
            // Falling short? The second jump is for that.
            if (up < 0f && height > -2f && !IsGround(course, me + Speed * player.Rush * FallTime(height, -up), height)) Jump(input);
            foreach (BridgePiece p in course.pieces)
                if (p.kind == BridgePieceKind.Wall && !p.Gone && up < 0f && height < p.top && p.distance - p.halfWidth - me is > -0.1f and < 0.8f) Jump(input);
        }

        private static float FallTime(float height, float down) => (-down + Mathf.Sqrt(down * down + 2f * 75f * Mathf.Max(0f, height + 0.1f))) / 75f;

        /// <summary>Something to stand on there, not higher than he is now.</summary>
        private static bool IsGround(ParadeCourse course, float at, float height)
        {
            if (at >= course.length || at < 0f) return true;
            foreach (BridgeSpan s in course.spans) if (at > s.start - 0.2f && at < s.to + 0.2f && s.top < height + 0.15f) return true;
            foreach (BridgePiece p in course.pieces)
                if (p.kind == BridgePieceKind.Lift && !p.Gone && p.top + Mathf.Max(0f, p.cracking) < height + 0.15f && Mathf.Abs(at - p.distance) < p.halfWidth + 0.2f) return true;
            return false;
        }
    }
}

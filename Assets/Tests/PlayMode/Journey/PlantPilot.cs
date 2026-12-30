using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Runs through the pressing plant the way a player would: waits for the presses, hops from tray to tray, falls in behind the beat. Call once per frame.</summary>
    public static class PlantPilot
    {
        private const float Speed = 7f, Finger = 0.16f, Body = 0.4f;
        private static float pressed = -1f;

        private static void Jump(ScriptedPlayerInput input)
        {
            if (Time.time >= pressed && Time.time < pressed + Finger) return;
            pressed = Time.time;
            input.PressJump();
        }

        public static PlantCourse On(BossController boss) => boss.stages != null && boss.stages.Under != null ? boss.stages.Under.course as PlantCourse : null;

        public static void Step(PlayerController player, PlantCourse course, ScriptedPlayerInput input)
        {
            input.Move = new Vector2(course.direction, 0f);
            input.JumpHeld = true;
            if (course.Carrying) return;
            float me = course.Along(player.transform.position.x), height = player.transform.position.y - course.transform.position.y;
            float up = player.GetComponent<Rigidbody2D>().linearVelocity.y;
            if (me < -1f) return;
            bool belt = course.spans.Exists(s => s.push > 0f && me >= s.from && me <= s.to);
            float pace = Speed - (belt ? course.push : 0f);
            if (!player.IsGrounded)
            {
                // Falling short? The second jump is for that.
                float fall = FallTime(height, -up);
                if (up < 0f && height > -2f && !IsGround(course, me + Speed * fall, height, fall))
                {
                    Jump(input);
                    // It may be spent already. Then a tray that is nearer has to do.
                    foreach (float share in new[] { 0.75f, 0.5f, 0.25f })
                        if (IsGround(course, me + Speed * share * fall, height, fall)) { input.Move *= share; break; }
                }
                foreach (BridgePiece p in course.pieces)
                    if (p.kind == BridgePieceKind.Wall && !p.Gone && up < 0f && height < p.top && p.distance - p.halfWidth - me is > -0.1f and < 0.8f) Jump(input);
                // Over the ground before a press he already holds back, as one does with the stick.
                if (height > 0.1f && IsGround(course, me - 0.3f, height, 0f)) MindPresses(course, me, pace, belt, input);
                return;
            }
            if (course.ClawIn is > 0f and < 0.24f) { Jump(input); return; }
            foreach (var r in course.Records())
            {
                float away = r.at - me;
                if (r.lands < 0f)
                {
                    if (away > 0f && away < (pace + course.rollSpeed) * 0.26f && height < 1f) { Jump(input); return; }
                }
                else if (away > -0.9f && Mathf.Abs(away / pace - r.lands) < 0.22f) input.Move *= 0.4f;
            }
            MindPresses(course, me, pace, belt, input);
            foreach (BridgePiece p in course.pieces)
                if (p.kind == BridgePieceKind.Wall && !p.Gone && height < p.top - 0.2f && p.distance - p.halfWidth - Body - me is > -0.1f and < 1.2f) { Jump(input); return; }
            if (!IsGround(course, me + 0.3f, height, 0f)) Jump(input);
        }

        private static void MindPresses(PlantCourse course, float me, float pace, bool belt, ScriptedPlayerInput input)
        {
            foreach (PlantPress p in course.presses)
            {
                float near = p.distance - PlantLayout.PressHalf - Body, far = p.distance + PlantLayout.PressHalf + Body;
                if (p.gone || me > far || me < near - 1.2f) continue;
                bool shut = false;
                for (float t = Mathf.Max(0f, (near - me) / pace); t <= (far - me) / pace + 0.03f; t += 0.03f) shut |= course.IsShut(course.BeatOf(p, t));
                // Once under it there is only forward. On a belt, waiting means walking on the spot.
                if (shut && me < near + 0.1f) input.Move = new Vector2(course.direction * Mathf.Clamp((near - 0.25f - me) * 0.8f + (belt ? course.push / Speed : 0f), -1f, 1f), 0f);
            }
        }

        private static float FallTime(float height, float down) => (-down + Mathf.Sqrt(down * down + 2f * 75f * Mathf.Max(0f, height + 0.1f))) / 75f;

        /// <summary>Something to stand on there after so many seconds, not higher than he is now.</summary>
        private static bool IsGround(PlantCourse course, float at, float height, float seconds)
        {
            if (at >= course.length || at < 0f) return true;
            foreach (BridgeSpan s in course.spans) if (at > s.start + 0.1f && at < s.to + 0.2f && s.top < height + 0.15f) return true;
            foreach (PlantLine l in course.lines)
                for (int i = 0; i < l.trays.Length; i++)
                {
                    Vector2 tray = course.TrayIn(l, i, seconds);
                    if (tray.y < height + 0.15f && Mathf.Abs(at - tray.x) < course.trayHalf + 0.15f) return true;
                }
            foreach (BridgePiece p in course.pieces) if (!p.Gone && p.top > 0f && p.top < height + 0.15f && Mathf.Abs(at - p.distance) < p.halfWidth) return true;
            return false;
        }
    }
}

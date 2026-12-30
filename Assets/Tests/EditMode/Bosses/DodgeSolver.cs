using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests.BossEdit
{
    /// <summary>
    /// Is there any way through? It writes down every danger of an attack and then searches all paths of somebody who can only run and
    /// make one single jump: no Move Tech, no air jump, no platforms. What this one survives, Funky survives.
    /// </summary>
    public sealed class DodgeSolver
    {
        private struct Box { public Vector2 middle, half; public float angle; }
        private const float Step = BossTestRig.Step, Run = 7f, Jump = 17.5f, Gravity = 50f, HalfWidth = 0.35f, Height = 1.5f;
        private readonly List<List<Box>> film = new List<List<Box>>();
        public int Dangers { get; private set; }

        /// <summary>Call once after every step of the fight.</summary>
        public void Watch(BossController boss, float reach = 1f)
        {
            var now = new List<Box>();
            foreach (BossHazard h in boss.hazards.All)
                if (h != null && h.InUse && h.Launched && !h.Spec.Harmless && h.SecondsToLaunch <= 0f && !Fading(h))
                    now.Add(new Box { middle = h.Position + h.Spec.HitOffset, half = h.Spec.Size * 0.5f, angle = h.Spec.Angle });
            if (boss.State == BossState.Attacking)
            {
                BossAttackDefinition attack = boss.definition.FindAttack(boss.CurrentAttackId);
                if (attack != null) foreach (BossHitWindow w in attack.windows)
                    if (boss.StateTime >= w.start && boss.StateTime <= w.end + Step) now.Add(new Box { middle = boss.Position + new Vector2(w.offset.x * boss.Facing, w.offset.y), half = w.size * 0.5f });
            }
            Dangers += now.Count;
            film.Add(now);
        }

        private readonly Dictionary<BossHazard, float> since = new Dictionary<BossHazard, float>();
        private bool Fading(BossHazard h)
        {
            if (h.Spec.Fade <= 0f) return false;
            if (!since.TryGetValue(h, out float steps) || steps < 0f) steps = 0f;
            since[h] = steps + Step;
            return steps > h.Spec.Life;
        }

        /// <returns>Seconds until the last path ends, or -1 when somebody gets through.</returns>
        public float LongestLife(float x, float left, float right)
        {
            const float cell = Run * Step;
            int cells = Mathf.CeilToInt((right - left) / cell), air = Mathf.CeilToInt(2f * Jump / Gravity / Step);
            var here = new bool[cells + 1, air + 1];
            here[Mathf.Clamp(Mathf.RoundToInt((x - left) / cell), 0, cells), 0] = true;
            for (int f = 0; f < film.Count; f++)
            {
                var next = new bool[cells + 1, air + 1];
                bool any = false;
                for (int c = 0; c <= cells; c++)
                    for (int a = 0; a <= air; a++)
                    {
                        if (!here[c, a]) continue;
                        for (int side = -1; side <= 1; side++)
                        {
                            int to = Mathf.Clamp(c + side, 0, cells);
                            if (a == 0) { any |= Try(next, to, 0, left + to * cell, film[f], air); any |= Try(next, to, 1, left + to * cell, film[f], air); }
                            else any |= Try(next, to, a == air ? 0 : a + 1, left + to * cell, film[f], air);
                        }
                    }
                if (!any) return f * Step;
                here = next;
            }
            return -1f;
        }

        private static bool Try(bool[,] next, int c, int a, float x, List<Box> boxes, int air)
        {
            if (next[c, a]) return true;
            float t = a * Step, y = Mathf.Max(0f, Jump * t - 0.5f * Gravity * t * t);
            foreach (Box b in boxes) if (Touches(b, new Vector2(x, y + Height * 0.5f))) return false;
            return next[c, a] = true;
        }

        private static bool Touches(in Box b, Vector2 body)
        {
            var half = new Vector2(HalfWidth, Height * 0.5f);
            Vector2 d = body - b.middle;
            float r = b.angle * Mathf.Deg2Rad;
            Vector2 u = new Vector2(Mathf.Cos(r), Mathf.Sin(r)), v = new Vector2(-u.y, u.x);
            return Mathf.Abs(Vector2.Dot(d, u)) < b.half.x + half.x * Mathf.Abs(u.x) + half.y * Mathf.Abs(u.y)
                && Mathf.Abs(Vector2.Dot(d, v)) < b.half.y + half.x * Mathf.Abs(v.x) + half.y * Mathf.Abs(v.y)
                && Mathf.Abs(d.x) < half.x + b.half.x * Mathf.Abs(u.x) + b.half.y * Mathf.Abs(v.x)
                && Mathf.Abs(d.y) < half.y + b.half.x * Mathf.Abs(u.y) + b.half.y * Mathf.Abs(v.y);
        }
    }
}

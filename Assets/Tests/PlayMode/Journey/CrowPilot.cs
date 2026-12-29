using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against Kurt Crowbain's echoes, waves and water. "skill" is the share of dangers noticed in time.</summary>
    public sealed class CrowPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;

        public CrowPilot(float skill) => this.skill = skill;

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive.</returns>
        public bool Step(PlayerController player, BossController kurt, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            var marked = new List<BossHazard>();
            foreach (BossHazard h in kurt.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (!Notices(h)) continue;
                float dx = h.Position.x - me.x, wait = h.SecondsToLaunch;
                switch (h.Spec.Kind)
                {
                    case BossHazardKind.EchoCut: case BossHazardKind.EchoSlam: case BossHazardKind.Girder: case BossHazardKind.Ring:
                        if (wait < 0.8f) marked.Add(h);
                        break;
                    case BossHazardKind.Surge:
                        // Onto a beam, or straight up when it is close.
                        if (Climb(player, kurt, input)) return true;
                        if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 4f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.WaveLow:
                        if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 2.6f && wait <= 0.1f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.Bird:
                        if (h.Launched && ((Vector2)h.Position - me - new Vector2(0f, 0.8f)).magnitude < 1.8f) input.PressMoveTech();
                        break;
                }
            }
            float best = me.x, bestCost = float.MaxValue;
            for (float x = kurt.MinX; x <= kurt.MaxX; x += 0.3f)
            {
                float cost = Mathf.Abs(x - me.x);
                foreach (BossHazard h in marked)
                    if (Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.55f) cost += h.SecondsToLaunch < 0.5f ? 100f : 30f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            if (marked.Count == 0 || Mathf.Abs(best - me.x) < 0.2f) return false;
            input.Move = new Vector2(Mathf.Sign(best - me.x), 0f);
            return true;
        }

        private static bool Climb(PlayerController player, BossController kurt, ScriptedPlayerInput input)
        {
            Vector2 me = player.transform.position;
            if (me.y > kurt.FloorY + 2f && player.IsGrounded) { input.Move = Vector2.zero; return true; }
            Collider2D nearest = null;
            foreach (Collider2D c in Physics2D.OverlapBoxAll(new Vector2(me.x, kurt.FloorY + 2.6f), new Vector2(60f, 1.6f), 0f, 1 << 11))
                if (nearest == null || Mathf.Abs(c.bounds.center.x - me.x) < Mathf.Abs(nearest.bounds.center.x - me.x)) nearest = c;
            if (nearest == null) return false;
            float dx = nearest.bounds.center.x - me.x;
            input.Move = Mathf.Abs(dx) > 0.5f ? new Vector2(Mathf.Sign(dx), 0f) : Vector2.zero;
            if (Mathf.Abs(dx) < nearest.bounds.extents.x && me.y < kurt.FloorY + 1f && player.IsGrounded) input.PressJump();
            return true;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Reads Synth Hawk's marked light the way a player would. "skill" is the share of dangers noticed in time.</summary>
    public sealed class HawkPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;

        public HawkPilot(float skill) => this.skill = skill;

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive.</returns>
        public bool Step(PlayerController player, BossController hawk, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            bool busy = false;
            var falling = new List<BossHazard>();
            foreach (BossHazard h in hawk.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (!Notices(h)) continue;
                float dx = h.Position.x - me.x, wait = h.SecondsToLaunch;
                switch (h.Spec.Kind)
                {
                    case BossHazardKind.Column: case BossHazardKind.Thunder:
                        if (wait < 0.8f) falling.Add(h);
                        break;
                    case BossHazardKind.Bolt:
                        if (wait + (h.Position.y - me.y) / 11f < 0.9f) falling.Add(h);
                        break;
                    case BossHazardKind.Lane:
                        if (h.Position.y < hawk.FloorY + 2f && wait < 0.18f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.Beam: busy |= Climb(player, hawk, input); break;
                    default:
                        if (dx * h.Spec.Velocity.x >= 0f || Mathf.Abs(dx) > 2.6f) break;
                        if (h.Position.y < hawk.FloorY + 1.6f) { if (player.IsGrounded && wait <= 0.1f) input.PressJump(); }
                        else if (Mathf.Abs(dx) < 1.4f && Mathf.Abs(h.Position.y - me.y - 0.8f) < 1.4f) input.PressMoveTech();
                        break;
                }
            }
            if (busy) return true;
            float best = me.x, bestCost = float.MaxValue;
            for (float x = hawk.MinX; x <= hawk.MaxX; x += 0.3f)
            {
                float cost = Mathf.Abs(x - me.x);
                foreach (BossHazard h in falling) if (Mathf.Abs(h.Position.x - x) < h.Spec.Size.x * 0.5f + (hawk.Act != SynthHawkBoss.GridAct && h.Spec.Kind == BossHazardKind.Column ? 2f : 0.55f)) cost += h.SecondsToLaunch < 0.5f ? 100f : 30f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            if (falling.Count == 0 || Mathf.Abs(best - me.x) < 0.2f) return false;
            input.Move = new Vector2(Mathf.Sign(best - me.x), 0f);
            return true;
        }

        private static bool Climb(PlayerController player, BossController hawk, ScriptedPlayerInput input)
        {
            Vector2 me = player.transform.position;
            Collider2D nearest = null;
            foreach (Collider2D c in Physics2D.OverlapBoxAll(new Vector2(me.x, hawk.FloorY + 2.6f), new Vector2(60f, 1.4f), 0f, 1 << 11))
                if (nearest == null || Mathf.Abs(c.bounds.center.x - me.x) < Mathf.Abs(nearest.bounds.center.x - me.x)) nearest = c;
            if (nearest == null) return false;
            float dx = nearest.bounds.center.x - me.x;
            input.Move = Mathf.Abs(dx) > 0.5f ? new Vector2(Mathf.Sign(dx), 0f) : Vector2.zero;
            if (Mathf.Abs(dx) < nearest.bounds.extents.x && me.y < hawk.FloorY + 1f && player.IsGrounded) input.PressJump();
            return true;
        }
    }
}

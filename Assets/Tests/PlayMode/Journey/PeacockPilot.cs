using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against Bass Peacock's equalizer, glass and rings. "skill" is the share of dangers noticed in time.</summary>
    public sealed class PeacockPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;

        public PeacockPilot(float skill) => this.skill = skill;

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive.</returns>
        public bool Step(PlayerController player, BossController bird, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            var marked = new List<BossHazard>();
            foreach (BossHazard h in bird.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (!Notices(h)) continue;
                float dx = h.Position.x - me.x, wait = h.SecondsToLaunch;
                switch (h.Spec.Kind)
                {
                    case BossHazardKind.BarLow:
                        if (Mathf.Abs(dx) < h.Spec.Size.x * 0.5f + 0.5f && wait < 0.12f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.BarTall: case BossHazardKind.EchoCut: case BossHazardKind.Girder: case BossHazardKind.Ring:
                        if (wait < 0.8f) marked.Add(h);
                        break;
                    case BossHazardKind.WaveLow:
                        if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 2.6f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.Feather:
                        if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 2.2f && h.Position.y < me.y + 1.7f) input.PressMoveTech();
                        break;
                }
            }
            float best = me.x, bestCost = float.MaxValue;
            for (float x = bird.MinX; x <= bird.MaxX; x += 0.25f)
            {
                float cost = Mathf.Abs(x - me.x);
                foreach (BossHazard h in marked)
                    if (Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f) cost += h.SecondsToLaunch < 0.45f ? 100f : 20f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            if (marked.Count == 0 || Mathf.Abs(best - me.x) < 0.15f) { if (marked.Count > 0) input.Move = Vector2.zero; return marked.Count > 0; }
            input.Move = new Vector2(Mathf.Sign(best - me.x), 0f);
            return true;
        }
    }
}

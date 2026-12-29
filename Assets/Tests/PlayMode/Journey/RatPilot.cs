using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against Punk Rat: leaves marked ground, jumps the lid and low pipes, catches him in the bins. "skill" is the share of dangers noticed in time.</summary>
    public sealed class RatPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;
        private float nextSwing, jumpAt = -1f, dodgeAt = -1f;

        public RatPilot(float skill)
        {
            this.skill = skill;
            GameEvents.PipeWarned += OnPipe;
            GameEvents.BossDashMarked += OnDash;
        }

        public void Dispose()
        {
            GameEvents.PipeWarned -= OnPipe;
            GameEvents.BossDashMarked -= OnDash;
        }

        private void OnPipe(GameObject boss, bool high, float seconds) { if (!high && Random.value < skill) jumpAt = Time.time + seconds + 0.05f; }
        private void OnDash(GameObject boss, Vector2 from, Vector2 to, float seconds) { if (Random.value < skill) dodgeAt = Time.time + seconds; }

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive.</returns>
        public bool Step(PlayerController player, PunkRatBoss rat, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            var marked = new List<BossHazard>();
            foreach (BossHazard h in rat.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (h.Spec.Harmless || !Notices(h)) continue;
                float dx = h.Position.x - me.x;
                if (h.Spec.Kind == BossHazardKind.Lid) { if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 2.6f && player.IsGrounded) input.PressJump(); }
                else if (h.Spec.Kind != BossHazardKind.Scrap && (h.SecondsToLaunch < 1.4f || h.Spec.Size.x > 6f)) marked.Add(h);
            }
            if (jumpAt > 0f && Time.time >= jumpAt) { jumpAt = -1f; if (player.IsGrounded) input.PressJump(); }
            if (dodgeAt > 0f && Time.time >= dodgeAt) { dodgeAt = -1f; input.PressMoveTech(); }
            if (rat.Act == PunkRatBoss.BinsAct && !rat.IsHidden)
            {
                float gap = rat.Position.x - me.x;
                input.Move = Mathf.Abs(gap) > 1.6f ? new Vector2(Mathf.Sign(gap), 0f) : Vector2.zero;
                if (Mathf.Abs(gap) < 2.4f && Time.time >= nextSwing) { player.Face(gap); input.PressAttack(); nextSwing = Time.time + 0.2f; }
                if (marked.Count == 0) return true;
            }
            if (marked.Count == 0) return false;
            float best = me.x, bestCost = float.MaxValue, home = rat.Act == PunkRatBoss.BinsAct ? rat.Position.x : me.x;
            for (float x = rat.MinX; x <= rat.MaxX; x += 0.25f)
            {
                float cost = Mathf.Abs(x - me.x) + Mathf.Abs(x - home) * 0.5f;
                foreach (BossHazard h in marked)
                    if (Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f) cost += 60f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            input.Move = Mathf.Abs(best - me.x) < 0.15f ? Vector2.zero : new Vector2(Mathf.Sign(best - me.x), 0f);
            return true;
        }
    }
}

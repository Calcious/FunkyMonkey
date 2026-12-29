using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against MC Bamboo: hits words back, jumps what rolls, leaves marked ground. "skill" is the share of dangers noticed in time.</summary>
    public sealed class BambooPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;
        private float nextSwing;

        public BambooPilot(float skill) => this.skill = skill;

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive.</returns>
        public bool Step(PlayerController player, McBambooBoss panda, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            var marked = new List<BossHazard>();
            bool busy = false;
            if (panda.Act == McBambooBoss.CypherAct)
            {
                // Nobody stands right under him: from a few steps away there is time to see what comes.
                float away = me.x - panda.Position.x, side = away >= 0f ? 1f : -1f;
                if (panda.Position.x + side * 5f > panda.MaxX || panda.Position.x + side * 5f < panda.MinX) side = -side;
                float walk = panda.Position.x + side * 5f - me.x;
                input.Move = Mathf.Abs(walk) > 0.4f ? new Vector2(Mathf.Sign(walk), 0f) : Vector2.zero;
            }
            foreach (BossHazard h in panda.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (h.Returned || !Notices(h)) continue;
                float dx = h.Position.x - me.x, wait = h.SecondsToLaunch;
                bool coming = dx * h.Spec.Velocity.x < 0f;
                switch (h.Spec.Kind)
                {
                    case BossHazardKind.Word:
                        if (!coming || Mathf.Abs(dx) > 3.4f) break;
                        busy = true;
                        input.Move = Vector2.zero;
                        if (((Vector2)h.Position - me - new Vector2(0f, 1f)).magnitude < 2.6f && Time.time >= nextSwing) { player.Face(dx); input.PressAttack(); nextSwing = Time.time + 0.3f; }
                        break;
                    case BossHazardKind.WaveLow: case BossHazardKind.Vinyl:
                        if (coming && Mathf.Abs(dx) < 2.4f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.SignalLow:
                        if (coming && Mathf.Abs(dx) < 3.6f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.Train:
                        if (wait < 0.16f && player.IsGrounded) input.PressJump();
                        break;
                    case BossHazardKind.Tag: case BossHazardKind.Fist:
                        if (wait < 0.8f) marked.Add(h);
                        break;
                }
            }
            // The headspin is jumped like a rolling record.
            if (panda.State == BossState.Attacking && panda.CurrentAttackId == McBambooBoss.Headspin && Mathf.Abs(panda.Position.x - me.x) < 3f && player.IsGrounded && Random.value < skill) input.PressJump();
            float best = me.x, bestCost = float.MaxValue;
            if (marked.Count > 0)
            {
                for (float x = panda.MinX; x <= panda.MaxX; x += 0.25f)
                {
                    float cost = Mathf.Abs(x - me.x);
                    foreach (BossHazard h in marked)
                        if (Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f) cost += h.SecondsToLaunch < 0.45f ? 100f : 20f;
                    if (cost < bestCost) { bestCost = cost; best = x; }
                }
                input.Move = Mathf.Abs(best - me.x) < 0.15f ? Vector2.zero : new Vector2(Mathf.Sign(best - me.x), 0f);
                return true;
            }
            return busy;
        }
    }
}

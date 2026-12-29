using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against Emo Owl: dodges on the glint, runs to the light, rings the bells. "skill" is the share of dangers noticed in time.</summary>
    public sealed class OwlPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly float skill;
        private float dodgeAt = -1f, jumpAt = -1f, flightAt = -1f, nextSwing;
        private bool ringsThisOne;

        public OwlPilot(float skill)
        {
            this.skill = skill;
            GameEvents.BossGlint += OnGlint;
            GameEvents.EyesOpened += OnEyes;
        }

        public void Dispose()
        {
            GameEvents.BossGlint -= OnGlint;
            GameEvents.EyesOpened -= OnEyes;
        }

        private void OnGlint(GameObject boss, Vector2 at, float seconds)
        {
            if (Random.value > skill) return;
            if (boss.GetComponent<EmoOwlBoss>().CurrentAttackId == EmoOwlBoss.MoonlitLament) jumpAt = Time.time + seconds - 0.12f;
            else dodgeAt = Time.time + seconds - 0.04f;
        }

        private void OnEyes(GameObject boss, Vector2 at, float seconds)
        {
            ringsThisOne = Random.value < skill;
            flightAt = Time.time + seconds;
            if (Random.value < skill) dodgeAt = Time.time + seconds + 0.45f;
        }

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <returns>True while he is busy staying alive or ringing.</returns>
        public bool Step(PlayerController player, EmoOwlBoss owl, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            if (dodgeAt > 0f && Time.time >= dodgeAt) { dodgeAt = -1f; if (!(owl.IsHunting && owl.CanBeRungDown && ringsThisOne)) input.PressMoveTech(); }
            if (jumpAt > 0f && Time.time >= jumpAt) { jumpAt = -1f; if (player.IsGrounded) input.PressJump(); }

            var marked = new List<BossHazard>();
            bool arc = false;
            foreach (BossHazard h in owl.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (h.Spec.Harmless || !Notices(h)) continue;
                Vector2 way = h.Position - me;
                if (h.Spec.Kind == BossHazardKind.Moth) { if (way.magnitude < 2.2f && Time.time >= nextSwing) { player.Face(way.x); input.PressAttack(); nextSwing = Time.time + 0.25f; } }
                else if (h.Spec.Kind == BossHazardKind.Quill) { if (h.Launched && way.magnitude < 2.4f && player.IsGrounded) input.PressMoveTech(); }
                else if (h.Spec.Kind == BossHazardKind.ArcH) arc |= h.SecondsToLaunch < 0.2f && h.SecondsToLaunch > 0f;
                else marked.Add(h);
            }
            if (arc && player.IsGrounded) input.PressJump();

            if (owl.IsHunting && owl.IsHidden | owl.CanBeRungDown)
            {
                BelfryBell bell = owl.bells.Where(b => !b.Cracked).OrderBy(b => Vector2.Distance(b.Middle, me)).FirstOrDefault();
                if (bell == null) return true;
                Vector2 to = bell.Middle - me;
                input.Move = Mathf.Abs(to.x) > 0.8f ? new Vector2(Mathf.Sign(to.x), 0f) : Vector2.zero;
                // Up to the beam below it first.
                if (to.y > 4f && player.IsGrounded && Mathf.Abs(to.x) < 3f) input.PressJump();
                else if (to.y > 2.9f && me.y > owl.FloorY + 1.2f && !player.IsGrounded && player.GetComponent<Rigidbody2D>().linearVelocity.y < 1f && Mathf.Abs(to.x) < 3f) input.PressJump();
                if (owl.CanBeRungDown && ringsThisOne && Mathf.Abs(to.x) < 2.2f)
                {
                    if (player.IsGrounded) input.PressJump();
                    else if (to.y < 3f && Time.time >= nextSwing) { player.Face(to.x == 0f ? 1f : to.x); input.PressAttack(); nextSwing = Time.time + 0.2f; }
                }
                return true;
            }
            if (marked.Count == 0) return false;
            float best = me.x, bestCost = float.MaxValue;
            for (float x = owl.MinX; x <= owl.MaxX; x += 0.25f)
            {
                float cost = Mathf.Abs(x - me.x);
                foreach (BossHazard h in marked)
                    if (Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f) cost += 60f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            input.Move = Mathf.Abs(best - me.x) < 0.15f ? Vector2.zero : new Vector2(Mathf.Sign(best - me.x), 0f);
            return Mathf.Abs(best - me.x) >= 0.15f;
        }
    }
}

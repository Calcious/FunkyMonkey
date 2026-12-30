using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Plays against Electro Pop Flamingo: runs to the light, stays between the beams, dodges the steps, holds still for the cameras. "skill" is the share of dangers noticed in time.</summary>
    public sealed class PopPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly List<float> dodges = new List<float>();
        private readonly float skill;
        private float novaUntil = -1f, novaX, spinY, nextSwing;
        private bool dances, poses, jumpsSpin;

        public PopPilot(float skill)
        {
            this.skill = skill;
            GameEvents.StepMarked += OnStep;
            GameEvents.BossTelegraph += OnTelegraph;
            GameEvents.BossDashMarked += OnSpin;
            GameEvents.SpotMoved += OnSpot;
            GameEvents.PoseCalled += OnPose;
        }

        public void Dispose()
        {
            GameEvents.StepMarked -= OnStep;
            GameEvents.BossTelegraph -= OnTelegraph;
            GameEvents.BossDashMarked -= OnSpin;
            GameEvents.SpotMoved -= OnSpot;
            GameEvents.PoseCalled -= OnPose;
        }

        private void OnStep(GameObject who, Vector2 at, float seconds) { if (Random.value < skill) dodges.Add(Time.time + seconds - 0.04f); }
        private void OnSpin(GameObject who, Vector2 from, Vector2 to, float seconds) { spinY = from.y; jumpsSpin = Random.value < skill; }
        private void OnSpot(Vector2 at, float seconds) => dances = Random.value < skill;
        private void OnPose(float seconds) => poses = seconds > 0f && Random.value < skill;

        private void OnTelegraph(GameObject who, string id, float seconds)
        {
            if (id == ElectroPopFlamingoBoss.FlashDance || id == ElectroPopFlamingoBoss.SupernovaFinale)
            {
                bool nova = id == ElectroPopFlamingoBoss.SupernovaFinale;
                if (Random.value < skill) dodges.Add(Time.time + seconds + (nova ? 0.2f : 0.05f));
                if (Random.value < skill) dodges.Add(Time.time + seconds + (nova ? 1.05f : 1.05f));
            }
            else if (id == ElectroPopFlamingoBoss.GlitterBurst && Random.value < skill) dodges.Add(Time.time + seconds + 0.12f);
            else if (id == ElectroPopFlamingoBoss.NovaLanding && Random.value < skill)
            {
                novaX = who.GetComponent<ElectroPopFlamingoBoss>().LandingX;
                novaUntil = Time.time + seconds + 0.15f;
            }
        }

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <summary>Would somebody who stands here be in the way of it?</summary>
        private static bool Reaches(BossHazard h, float x, float floor)
        {
            if (h.Spec.Kind != BossHazardKind.Ray) return Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f;
            Vector2 way = h.Spec.HitOffset.normalized;
            for (float d = 0f; d < h.Spec.Size.x; d += 0.2f)
            {
                Vector2 at = h.Position + way * d;
                if (Mathf.Abs(at.x - x) < 0.5f && at.y > floor - 0.2f && at.y < floor + 1.7f) return true;
            }
            return false;
        }

        /// <returns>True while he is busy staying alive or dancing.</returns>
        public bool Step(PlayerController player, ElectroPopFlamingoBoss diva, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            if (diva.IsPosing && poses) { input.Move = Vector2.zero; dodges.Clear(); return true; }
            for (int i = dodges.Count - 1; i >= 0; i--)
                if (Time.time >= dodges[i]) { dodges.RemoveAt(i); input.PressMoveTech(); }

            var marked = new List<BossHazard>();
            foreach (BossHazard h in diva.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (h.Spec.Harmless || !Notices(h)) continue;
                float dx = h.Position.x - me.x;
                if (h.Spec.Kind == BossHazardKind.Petals || h.Spec.Kind == BossHazardKind.FloorStar) { if (dx * h.Spec.Velocity.x < 0f && Mathf.Abs(dx) < 2.6f && player.IsGrounded) input.PressJump(); }
                else if (h.SecondsToLaunch < 0.9f) marked.Add(h);
            }
            if (jumpsSpin && diva.State == BossState.Attacking && diva.CurrentAttackId == ElectroPopFlamingoBoss.StarSpin && spinY < diva.FloorY + 1.4f
                && Mathf.Abs(diva.Position.x - me.x) < 4.5f && (me.x - diva.Position.x) * diva.Facing > 0f && player.IsGrounded) input.PressJump();

            if (diva.IsConducting)
            {
                // Hurt and not on the way to a light: a drink, if no star is about to run into him.
                bool clear = true;
                foreach (BossHazard h in diva.hazards.All) if (h != null && h.InUse && Mathf.Abs(h.Position.x - me.x) < 6f) clear = false;
                if (clear && player.Vitals.Health < 50f && player.Vitals.Flasks > 0 && !(dances && diva.HasSpot)) { input.Move = Vector2.zero; input.PressHeal(); return true; }
                float to = dances && diva.HasSpot ? diva.SpotX - me.x : 0f;
                input.Move = Mathf.Abs(to) > 0.6f ? new Vector2(Mathf.Sign(to), 0f) : Vector2.zero;
                return dances && diva.HasSpot;
            }

            // A copy close by is worth a cut.
            foreach (PopHologram copy in diva.Copies)
            {
                if (!copy.CanBeCut || Mathf.Abs(copy.Middle.x - me.x) > 2f || Time.time < nextSwing) continue;
                player.Face(copy.Middle.x - me.x);
                input.PressAttack();
                nextSwing = Time.time + 0.2f;
                break;
            }

            bool nova = Time.time < novaUntil;
            if (marked.Count == 0 && !nova) return false;
            float best = me.x, bestCost = float.MaxValue;
            for (float x = diva.MinX; x <= diva.MaxX; x += 0.25f)
            {
                float cost = Mathf.Abs(x - me.x);
                if (nova && Mathf.Abs(x - novaX) < 4f) cost += 90f;
                foreach (BossHazard h in marked) if (!(nova && h.SecondsToLaunch > novaUntil - Time.time) && Reaches(h, x, diva.FloorY)) cost += 60f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            input.Move = Mathf.Abs(best - me.x) < 0.15f ? Vector2.zero : new Vector2(Mathf.Sign(best - me.x), 0f);
            return Mathf.Abs(best - me.x) >= 0.15f;
        }
    }
}

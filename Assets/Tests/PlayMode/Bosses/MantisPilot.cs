using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>
    /// Plays against Mainstream Mantis: dodges on the glint, answers the covers like the originals, leaves the swaying leaf alone, climbs the
    /// chart. "skill" is the share of dangers noticed in time.
    /// </summary>
    public sealed class MantisPilot
    {
        private readonly Dictionary<BossHazard, bool> noticed = new Dictionary<BossHazard, bool>();
        private readonly List<float> dodges = new List<float>();
        private readonly float skill;
        private float landX, landAt, landUntil = -1f, landHalf, laneAt = -1f, printAt = -1f, laneY, nextSwing;
        private bool waits, sees;
        private MainstreamMantisBoss boss;

        public MantisPilot(float skill)
        {
            this.skill = skill;
            GameEvents.BossGlint += OnGlint;
            GameEvents.BossDashMarked += OnLane;
            GameEvents.BossTelegraph += OnTelegraph;
        }

        public void Dispose()
        {
            GameEvents.BossGlint -= OnGlint;
            GameEvents.BossDashMarked -= OnLane;
            GameEvents.BossTelegraph -= OnTelegraph;
        }

        private void OnGlint(GameObject who, Vector2 at, float seconds)
        {
            string id = who.GetComponent<MainstreamMantisBoss>().CurrentAttackId;
            if (id == MainstreamMantisBoss.FinePrint) { printAt = Random.value < skill ? Time.time + seconds - 0.05f : -1f; return; }
            if (id == MainstreamMantisBoss.Pounce || id == MainstreamMantisBoss.Swarm) return;   // these are answered by standing elsewhere or jumping
            if (Random.value < skill) dodges.Add(Time.time + seconds - 0.05f);
        }

        private void OnLane(GameObject who, Vector2 from, Vector2 to, float seconds)
        {
            laneAt = Random.value < skill ? Time.time + seconds : -1f;
            laneY = from.y - 0.9f;
        }

        private void OnTelegraph(GameObject who, string id, float seconds)
        {
            if (id == MainstreamMantisBoss.LeafSway) waits = Random.value < skill;
            bool final = id == MainstreamMantisBoss.FinalLanding;
            if (id != MainstreamMantisBoss.PounceLanding && !final && id != MainstreamMantisBoss.CoverHawk + "_land") return;
            sees = Random.value < skill;
            boss = who.GetComponent<MainstreamMantisBoss>();
            GameObject funky = GameObject.FindGameObjectWithTag("Player");
            landX = final ? (boss.MinX + boss.MaxX) * 0.5f : funky.transform.position.x;
            landHalf = final ? 5.9f : id == MainstreamMantisBoss.PounceLanding ? 3.4f : 0.9f;   // clear of the second blow, too
            landAt = Time.time + seconds;
            landUntil = landAt + (id == MainstreamMantisBoss.PounceLanding ? 0.5f : 0.12f);
            if (!sees) return;
            if (final) dodges.Add(Time.time + seconds - 0.05f);
        }

        private bool Notices(BossHazard h)
        {
            if (!noticed.TryGetValue(h, out bool seen)) noticed[h] = seen = Random.value < skill;
            return seen;
        }

        /// <summary>No blow of Funky's now: it would only help him.</summary>
        public bool HoldsBack(MainstreamMantisBoss mantis) => waits && mantis.CurrentAttackId == MainstreamMantisBoss.LeafSway && (mantis.State == BossState.Telegraph || mantis.IsSwaying);

        private static bool Reaches(BossHazard h, float x, float floor)
        {
            if (h.Spec.Kind != BossHazardKind.Print) return Mathf.Abs(h.Position.x + h.Spec.HitOffset.x - x) < h.Spec.Size.x * 0.5f + 0.5f;
            float a = h.Spec.Angle * Mathf.Deg2Rad;
            for (float d = -h.Spec.Size.x * 0.5f; d <= h.Spec.Size.x * 0.5f; d += 0.2f)
            {
                float px = h.Position.x + Mathf.Cos(a) * d, py = h.Position.y + Mathf.Sin(a) * d;
                if (Mathf.Abs(px - x) < 0.6f && py > floor - 0.2f && py < floor + 1.8f) return true;
            }
            return false;
        }

        private void Climb(PlayerController player, MantisChart chart, ScriptedPlayerInput input)
        {
            Vector2 me = player.transform.position;
            input.JumpHeld = true;
            input.Move = Vector2.zero;
            if (!chart.IsShown || chart.Seat < 0) return;
            int column = 0;
            for (int i = 1; i < MantisChartRules.Columns; i++) if (Mathf.Abs(chart.XOf(i) - me.x) < Mathf.Abs(chart.XOf(column) - me.x)) column = i;
            float dx = chart.XOf(chart.Seat) - me.x;
            int side = dx > 0f ? 1 : -1, next = Mathf.Clamp(column + side, 0, MantisChartRules.Columns - 1);
            if (Mathf.Abs(dx) < 1.3f)
            {
                if (chart.IsOpen && Time.time >= nextSwing) { player.Face(dx); input.PressAttack(); nextSwing = Time.time + 0.15f; }
                return;
            }
            input.Move = new Vector2(side, 0f);
            float wall = (chart.XOf(next) - side * 1.5f - me.x) * side;
            if (player.IsGrounded && column != chart.Seat && chart.Height(next) > me.y + 0.05f && wall < 1.3f) input.PressJump();
            else if (!player.IsGrounded && player.GetComponent<Rigidbody2D>().linearVelocity.y < 3f && Mathf.Max(chart.Height(next), chart.Height(column)) > me.y) input.PressJump();
            for (int i = 0; i < chart.RecordCount; i++)
                if (chart.RecordVelocity(i).x * (me.x - chart.RecordAt(i).x) > 0f && Vector2.Distance(chart.RecordAt(i), me) < 2f && player.IsGrounded && Random.value < skill) input.PressJump();
        }

        /// <returns>True while he is busy staying alive or climbing.</returns>
        public bool Step(PlayerController player, MainstreamMantisBoss mantis, ScriptedPlayerInput input)
        {
            input.JumpHeld = true;
            Vector2 me = player.transform.position;
            if (mantis.Act == MainstreamMantisBoss.ChartAct && mantis.State == BossState.Attacking && mantis.chart is MantisChart chart) { dodges.Clear(); Climb(player, chart, input); return true; }
            for (int i = dodges.Count - 1; i >= 0; i--)
                if (Time.time >= dodges[i])
                {
                    dodges.RemoveAt(i);
                    float gap = mantis.Position.x - me.x;
                    input.Move = new Vector2(gap == 0f ? 1f : Mathf.Sign(gap), 0f);   // through him, where the claws are not
                    input.PressMoveTech();
                    return true;
                }
            if (laneAt > 0f && Time.time >= laneAt - 0.03f)
            {
                laneAt = -1f;
                if (me.y < laneY + 1.9f && player.IsGrounded) input.PressMoveTech();
            }

            var marked = new List<BossHazard>();
            foreach (BossHazard h in mantis.hazards.All)
            {
                if (h == null) continue;
                if (!h.InUse) { noticed.Remove(h); continue; }
                if (h.Spec.Harmless || h.Returned || !Notices(h)) continue;
                float dx = h.Position.x - me.x, dy = h.Position.y - me.y;
                bool coming = dx * h.Spec.Velocity.x < 0f;
                if (h.Spec.Kind == BossHazardKind.Skull && h.Spec.Velocity.y < -6.9f) { if (h.Position.y > mantis.FloorY + 0.3f) marked.Add(h); }
                else if (h.Spec.Kind == BossHazardKind.Skull && Mathf.Abs(h.Spec.Velocity.y) > 0.1f) { if (h.Launched && new Vector2(dx, dy - 0.75f).magnitude < 1.7f) input.PressMoveTech(); }
                else if (h.Spec.Kind == BossHazardKind.Word) { if (coming && Mathf.Abs(dx) < 2.6f && Time.time >= nextSwing) { player.Face(dx); input.PressAttack(); nextSwing = Time.time + 0.2f; } }
                else if (h.Spec.Kind == BossHazardKind.WaveHigh) continue;
                else if (Mathf.Abs(h.Spec.Velocity.x) > 0.1f) { if (h.Launched && coming && Mathf.Abs(dx) < Mathf.Abs(h.Spec.Velocity.x) * 0.26f && dy < 1.4f && player.IsGrounded) input.PressJump(); }
                else if (h.Spec.Kind == BossHazardKind.ArcH) { if (h.SecondsToLaunch < 0.2f && h.SecondsToLaunch > 0f && player.IsGrounded) input.PressJump(); }
                else if (h.SecondsToLaunch < 0.95f) marked.Add(h);
            }

            bool lands = sees && Time.time < landUntil;
            if (marked.Count == 0 && !lands) return HoldsBack(mantis);
            // Whoever still stands in a line when it closes slips through it. Not earlier: a dodge is as long as the lines are apart.
            if (printAt > 0f && Time.time >= printAt)
            {
                printAt = -1f;
                foreach (BossHazard h in marked) if (h.Spec.Kind == BossHazardKind.Print && Reaches(h, me.x, mantis.FloorY)) { input.PressMoveTech(); return true; }
            }
            float soonest = lands ? landAt - Time.time : 99f;
            foreach (BossHazard h in marked) if (h.Spec.Kind != BossHazardKind.Print && Reaches(h, me.x, mantis.FloorY)) soonest = Mathf.Min(soonest, h.Spec.Kind == BossHazardKind.Skull ? (h.Position.y - mantis.FloorY - 1.5f) / 7f : h.SecondsToLaunch);
            float best = me.x, bestCost = float.MaxValue;
            for (float x = mantis.MinX; x <= mantis.MaxX; x += 0.25f)
            {
                float cost = Mathf.Abs(x - me.x);
                if (lands && Mathf.Abs(x - landX) < landHalf) cost += 80f;
                foreach (BossHazard h in marked) if (Reaches(h, x, mantis.FloorY)) cost += 60f;
                if (cost < bestCost) { bestCost = cost; best = x; }
            }
            input.Move = Mathf.Abs(best - me.x) < 0.15f ? Vector2.zero : new Vector2(Mathf.Sign(best - me.x), 0f);
            // A combo does not let go because one pulls the stick: only the Move Tech cuts it short.
            if (Mathf.Abs(best - me.x) >= 0.15f && player.State == PlayerState.Attacking && soonest < 0.45f) input.PressMoveTech();
            return true;   // and no blow until it is over: every combo steps forward, back into the danger
        }
    }
}

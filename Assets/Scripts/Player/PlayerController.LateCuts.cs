using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Cuts that open after the blade has passed, as Emo Owl taught him: their place is settled at one moment of the move and they
    /// strike there later. If a Move Tech ends the move in between, the cut still comes. A blow he takes before that stops it.
    /// </summary>
    public partial class PlayerController
    {
        private sealed class LateCut
        {
            public string MoveId;
            public HitWindow Window;
            public Vector2 Center;
            public float Facing, StaggerScale, Power, Stagger, Wait, Open, Answer;   // Answer: what the Call still owes the Closer
            public AttackEcho Echo;           // repeats this cut as well, or null
            public bool Critical, Airborne, Shown;
            public int Attack;
            public readonly HashSet<IDamageable> Struck = new HashSet<IDamageable>();
        }

        private readonly List<LateCut> lateCuts = new List<LateCut>();
        private LateCut striking;                 // the one that deals its blow right now, or null
        private int attackNumber;
        private bool settled, settledAirborne;    // the late cut of the move in progress has its place
        private Vector2 settledAt;
        private float settledFacing;

        private const int LateIndex = 99;         // for an echo: a swing of its own

        /// <summary>Cuts still to come from moves he has already left.</summary>
        public int CutsToCome => lateCuts.Count;

        private int LateHit()
        {
            for (int i = 0; i < move.hits.Count; i++) if (move.hits[i].madeAt > 0f) return i;
            return -1;
        }

        private void SettleLateCut()
        {
            if (settled) return;
            int late = LateHit();
            if (late < 0 || moveTime < move.hits[late].madeAt) return;
            settled = true;
            settledAt = body.position + new Vector2(move.hits[late].offset.x * Facing, move.hits[late].offset.y);
            settledFacing = Facing;
            settledAirborne = !IsGrounded;
        }

        /// <summary>He leaves the move. A cut that has its place but has not struck yet goes on by itself.</summary>
        private bool DetachLateCut()
        {
            if (!settled) return false;
            settled = false;
            int late = LateHit();
            if (hitIndex > late || hitIndex == late && hitOpen) return false;
            FoeNow(out bool dazed, out float foeStagger, out float foeHealth);
            lateCuts.Add(new LateCut
            {
                MoveId = move.id, Window = move.hits[late], Center = settledAt, Facing = settledFacing, Critical = critical, Airborne = settledAirborne, StaggerScale = staggerScale,
                Power = PowerNow(settledAirborne, dazed, foeHealth) * (1f + ComboBonus), Stagger = Flow.StaggerTimes(foeStagger),
                Wait = (move.hits[late].time - moveTime) / moveSpeed, Open = move.hits[late].duration / moveSpeed, Attack = attackNumber,
                Answer = Flow.ClaimAnswer(), Echo = echo
            });
            echo = null;   // it goes on recording until the cut is over
            return true;
        }

        private void DropLateCuts()
        {
            settled = false;
            ForgetLateCuts();
        }

        private void ForgetLateCuts()
        {
            foreach (LateCut cut in lateCuts) if (cut.Echo != null) cut.Echo.StopRecording();
            lateCuts.Clear();
        }

        private void TickLateCuts(float dt)
        {
            for (int i = lateCuts.Count - 1; i >= 0; i--)
            {
                if (i >= lateCuts.Count) continue;   // what a cut did to somebody dropped the rest
                LateCut cut = lateCuts[i];
                cut.Wait -= dt;
                if (cut.Wait > 0.0001f) continue;
                if (!cut.Shown)
                {
                    cut.Shown = true;
                    GameEvents.AttackActive?.Invoke(gameObject, cut.MoveId, cut.Center, cut.Facing);
                }
                if (cut.Echo != null) cut.Echo.RecordBlow(LateIndex, cut.Window, cut.Center, cut.Facing, cut.Airborne, cut.Power, cut.Stagger);
                striking = cut;
                blowPower = cut.Power;
                blowStagger = cut.Stagger;
                StrikeAt(cut.MoveId, cut.Window, cut.Center, cut.Facing, cut.Critical, cut.Airborne, cut.StaggerScale, cut.StaggerScale > 1f, cut.Struck, false);
                blowPower = blowStagger = 1f;
                striking = null;
                if (cut.Wait > -cut.Open || !lateCuts.Remove(cut)) continue;
                if (cut.Echo != null) cut.Echo.StopRecording();
            }
        }

        /// <summary>The attributes only hear of it while the combo has not gone on to another move.</summary>
        private void LandedLate(LateCut cut, float damage, bool committed)
        {
            GainMeter(damage);
            if (cut.Attack != attackNumber) return;
            Flow.Land(damage, committed);
            CountMove();
        }
    }
}

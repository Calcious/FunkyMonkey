using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The off-hand: something small he throws without stopping whatever he does. Moves that land give the charges back.
    /// What a thrown thing does on its way is up to OffHandThrow. See Docs/Production/17.
    /// </summary>
    public partial class PlayerController
    {
        private const string ThrowClip = "throw", ThrowAirClip = "throw_air", ThrowWallClip = "wall_throw";
        private const float ThrowPoseSeconds = 0.2f;

        private OffHand offHand = OffHands.Find(OffHands.Kunai);
        private readonly List<OffHandThrow> thrown = new List<OffHandThrow>();
        private PressBuffer offHandPress;
        private int offHandCharges, movesTowardsCharge;
        private float nextThrow, throwPose;
        private bool catchPays = true;           // a caught dubplate is ready again at once
        private bool moveCounted;                 // the move in progress has already paid

        public string OffHandId => offHand?.Id;
        public int OffHandCharges => offHandCharges;
        /// <summary>Things he threw that are still on their way.</summary>
        public int InTheAir { get { int n = 0; foreach (OffHandThrow t in thrown) if (t != null && t.InUse) n++; return n; } }

        /// <summary>An unknown id gives his kunai.</summary>
        public void EquipOffHand(string id)
        {
            OffHand next = OffHands.Find(id) ?? OffHands.Find(OffHands.Kunai);
            if (next != offHand) ClearThrown();
            offHand = next;
            FillOffHand();
        }

        private void FillOffHand()
        {
            offHandCharges = offHand.Charges;
            movesTowardsCharge = 0;
            ShowOffHand();
        }

        private void ShowOffHand() => GameEvents.OffHandChanged?.Invoke(offHandCharges, offHand.Charges, offHandCharges >= offHand.Charges ? 0f : (float)movesTowardsCharge / offHand.MovesPerCharge);

        /// <summary>The world moves on without them: what was still on its way comes back to him.</summary>
        private void TakeBackThrown()
        {
            int back = 0;
            foreach (OffHandThrow t in thrown) if (t != null && t.InUse && !t.HasHit) back++;
            ClearThrown();
            if (back == 0) return;
            offHandCharges = Mathf.Min(offHandCharges + back, offHand.Charges);
            ShowOffHand();
        }

        private void ClearThrown()
        {
            foreach (OffHandThrow t in thrown) if (t != null) t.Clear();
        }

        private void TickOffHand(float dt)
        {
            if (nextThrow > 0f) nextThrow -= dt;
            if (throwPose > 0f) throwPose -= dt;
            foreach (OffHandThrow t in thrown) t.Tick(dt);
            if (!offHandPress.Pending || nextThrow > 0f) return;
            if (State != PlayerState.Grounded && State != PlayerState.Airborne && State != PlayerState.Attacking && State != PlayerState.OnWall) return;
            offHandPress.Clear();
            if (offHandCharges <= 0)
            {
                GameEvents.OffHandDenied?.Invoke(gameObject);
                return;
            }
            offHandCharges--;
            nextThrow = OffHands.SecondsBetween;
            if (State != PlayerState.Attacking && State != PlayerState.OnWall && moveInput.x != 0f) Face(moveInput.x);
            Vector2 from = body.position + new Vector2(0.7f * Facing, 1.1f);
            // Up or down held throws at a slant. On the ground there is nothing below him to throw at.
            float slant = moveInput.y > 0.5f ? 1f : moveInput.y < -0.5f && !IsGrounded ? -1f : 0f;
            FreeThrow().Begin(offHand, body.position + new Vector2(0f, from.y - body.position.y), from, Facing, slant, !IsGrounded);
            if (State != PlayerState.Attacking)
            {
                string clip = State == PlayerState.OnWall ? ThrowWallClip : IsGrounded ? ThrowClip : ThrowAirClip;
                if (HasClip(clip)) { Play(clip, ThrowPoseSeconds); throwPose = ThrowPoseSeconds; }
            }
            GameEvents.OffHandThrown?.Invoke(gameObject, offHand.Id, from, Facing);
            ShowOffHand();
        }

        private OffHandThrow FreeThrow()
        {
            foreach (OffHandThrow t in thrown) if (!t.InUse) return t;
            thrown.Add(OffHandThrow.Create(this));
            return thrown[thrown.Count - 1];
        }

        /// <summary>A sword move landed. Each move counts once, however often it hits.</summary>
        private void CountMove()
        {
            if (moveCounted) return;
            moveCounted = catchPays = true;
            if (offHandCharges >= offHand.Charges) return;
            movesTowardsCharge++;
            if (movesTowardsCharge >= offHand.MovesPerCharge) AddCharge();
            else ShowOffHand();
        }

        private void AddCharge()
        {
            movesTowardsCharge = 0;
            offHandCharges = Mathf.Min(offHandCharges + 1, offHand.Charges);
            ShowOffHand();
        }

        internal void Caught(OffHand hand)
        {
            if (hand != offHand) return;
            // Straight back into his hand once; without a sword blow in between it only comes back sooner, or he would never need the sword.
            if (catchPays) AddCharge();
            else if (offHandCharges < offHand.Charges)
            {
                movesTowardsCharge = Mathf.Max(movesTowardsCharge, offHand.MovesPerCharge - 1);
                ShowOffHand();
            }
            catchPays = false;
            GameEvents.OffHandCaught?.Invoke(gameObject);
        }

        /// <summary>A thrown thing strikes everything in a box once. Returns the last thing it met, or null.</summary>
        internal IDamageable ThrownStrike(OffHand hand, float damage, Vector2 center, Vector2 size, float facing, bool airborne, HashSet<IDamageable> already)
        {
            IDamageable met = null;
            Physics2D.OverlapBox(center, size, 0f, Filter(tuning.hitMask, true), overlaps);
            foreach (Collider2D c in overlaps.ToArray())
            {
                IDamageable target = c.GetComponentInParent<IDamageable>();
                // What bosses throw is a matter for the sword, unless it is as frail as a moth.
                var hazard = c.GetComponentInParent<BossHazard>();
                if (target == null || target.Team == Team.Player || !target.IsAlive || hazard != null && !hazard.IsFrail || !already.Add(target)) continue;
                if (ThrownBlow(hand, damage, target, c.ClosestPoint(center), facing, airborne) != HitOutcome.Ignored) met = target;
            }
            return met;
        }

        /// <summary>The nearest living boss anywhere in this fight, never a moth or a bell. Null if there is none.</summary>
        internal IFoe NearestFoe(Vector2 from, out Vector2 middle)
        {
            IFoe nearest = null;
            float best = float.MaxValue;
            middle = from;
            Physics2D.OverlapBox(body.position, RemixReach, 0f, Filter(tuning.hitMask, true), overlaps);
            foreach (Collider2D c in overlaps)
            {
                IFoe found = c.GetComponentInParent<IFoe>();
                if (!(found is IDamageable alive) || !alive.IsAlive) continue;
                float away = ((Vector2)c.bounds.center - from).sqrMagnitude;
                if (away >= best) continue;
                best = away;
                nearest = found;
                middle = c.bounds.center;
            }
            return nearest;
        }

        internal HitOutcome ThrownBlow(OffHand hand, float damage, IDamageable target, Vector2 at, float facing, bool airborne)
        {
            var hit = new DamageInfo
            {
                AttackId = hand.Id, Team = Team.Player, Thrown = true, Airborne = airborne, Amount = damage * (1f + DamageBonus + (airborne ? relics.AirDamage : 0f)),
                Stagger = hand.Stagger * StaggerTimes, StaggerTimes = StaggerTimes, OnStaggered = target is IStaggerable dazed && dazed.IsStaggered,
                Point = at, Direction = new Vector2(facing, 0f), Source = gameObject
            };
            HitOutcome outcome = target.ReceiveHit(hit);
            Watch(target);
            if (outcome == HitOutcome.Hit)
            {
                vitals.EarnFlask(hit.Amount);
                GainMeter(hit.Amount * OffHands.MeterShare);
            }
            if (outcome != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, outcome, ((Component)target).gameObject);
            return outcome;
        }
    }
}

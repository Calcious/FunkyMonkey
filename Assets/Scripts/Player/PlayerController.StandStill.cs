using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Stand Still: where Funky comes out when a blow has cut the leaf he left behind.</summary>
    public partial class PlayerController
    {
        private static readonly float[] BehindDistances = { 1.8f, 1.4f, 1.1f };
        private const float SameLevel = 0.6f, DeepestDrop = 15f, FloorSkin = 0.02f;

        /// <summary>A blow arrives while he stands still: it misses him, whatever it was.</summary>
        private bool SlipAway(DamageInfo hit)
        {
            if (State != PlayerState.MoveTech || moveTech != standStill || !standStill.IsReady) return false;
            standStill.Slip();
            vitals.GrantSafety(standStill.safeSeconds);
            return true;
        }

        private void TickStandStill()
        {
            // Not at once: the blow comes in the middle of somebody else's step.
            if (standStill.ClaimSlip()) ComeOut();
            if (!standStill.ClaimBlow()) return;
            HitWindow window = standStill.strike;
            Vector2 center = body.position + new Vector2(window.offset.x * Facing, window.offset.y);
            GameEvents.StillStruck?.Invoke(gameObject, center, Facing);
            struck.Clear();
            StrikeAt(standStill.Id, window, center, Facing, false, !IsGrounded, 1f, false, struck, false);
        }

        private void ComeOut()
        {
            Vector2 from = body.position, to = from;
            float was = Facing;
            IFoe near = NearestFoe(from, out Vector2 middle);
            bool someone = near != null && near.CanBeReached;
            bool moved = someone && FindSpotBehind(near, middle, out to);
            if (moved)
            {
                body.position = to;
                transform.position = to;
                Physics2D.SyncTransforms();
            }
            PushBody(Vector2.zero);
            if (someone)
            {
                Face(middle.x - body.position.x);
                standStill.Strike();
                Play(StandStillTech.StrikeClip, standStill.strikeSeconds);
            }
            GameEvents.StoodStill?.Invoke(gameObject, from, to, was, moved);
        }

        /// <summary>
        /// Free floor on the far side of the boss, or failing that on the near one. Never inside something solid, never on the other
        /// side of a wall, never over an abyss.
        /// </summary>
        private bool FindSpotBehind(IFoe near, Vector2 middle, out Vector2 spot)
        {
            float side = Mathf.Abs(middle.x - body.position.x) > 0.05f ? Mathf.Sign(middle.x - body.position.x) : Facing;
            Bounds own = bodyCollider.bounds;
            Vector2 chest = own.center, up = chest - body.position;
            // His feet, if he stands on something; otherwise Funky comes out at his height and falls.
            Collider2D foeBody = ((Component)near).GetComponentInChildren<Collider2D>();
            float feet = foeBody != null ? foeBody.bounds.min.y : middle.y;
            bool grounded = FloorBelow(new Vector2(middle.x, feet + 0.3f), SameLevel + 0.3f, out float level);
            foreach (float way in new[] { side, -side })
                foreach (float distance in BehindDistances)
                {
                    var at = new Vector2(middle.x + way * distance, grounded ? level : feet);
                    float reach = grounded ? SameLevel : DeepestDrop;
                    if (!FloorBelow(at + new Vector2(0f, grounded ? SameLevel : 0.1f), reach + SameLevel, out float floor)) continue;
                    if (grounded || floor > at.y) at.y = floor;
                    at.y += FloorSkin;
                    Vector2 there = at + up;
                    if (Blocked(middle, there) || Blocked(chest, middle)) continue;
                    if (Physics2D.OverlapBox(there, (Vector2)own.size, 0f, Filter(tuning.wallMask, false), overlaps) > 0) continue;
                    spot = at;
                    return true;
                }
            spot = body.position;
            return false;
        }

        /// <summary>Both of his feet need something to stand on.</summary>
        private bool FloorBelow(Vector2 from, float reach, out float floor)
        {
            floor = float.MinValue;
            float half = bodyCollider.bounds.extents.x * 0.8f;
            for (int foot = -1; foot <= 1; foot += 2)
            {
                float best = float.MinValue;
                int count = Physics2D.Raycast(from + new Vector2(foot * half, 0f), Vector2.down, Filter(tuning.groundMask, false), castHits, reach);
                for (int i = 0; i < count; i++) if (castHits[i].distance > 0f && castHits[i].normal.y > 0.5f) best = Mathf.Max(best, castHits[i].point.y);
                if (best == float.MinValue) return false;
                floor = Mathf.Max(floor, best);
            }
            return true;
        }

        private bool Blocked(Vector2 a, Vector2 b) => Physics2D.Linecast(a, b, Filter(tuning.wallMask, false), castHits) > 0;
    }
}

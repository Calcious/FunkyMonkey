using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The part of a Remix Attack in the arena: how much room there is, where Funky stands afterwards, and when the meter calls.</summary>
    public partial class PlayerController
    {
        private const float WidestRoom = 14f, HighestRoom = 12f, LandingReach = 9f, LandingStep = 0.75f, AfterShowSafety = 1f;
        private const int LandingSteps = 10;
        private bool readyOwed;

        /// <summary>
        /// He calls it once per filling, as soon as he can act: not during a dialogue, and never at the practice dummy, where it is always full.
        /// </summary>
        private void AnnounceMeter()
        {
            if (!MeterFull) { readyOwed = true; return; }
            if (!readyOwed || remixAttack == null) return;
            if (Practicing) { readyOwed = false; return; }
            if (!controlEnabled || !vitals.IsAlive) return;
            readyOwed = false;
            GameEvents.RemixMeterReady?.Invoke(gameObject);
        }

        private ShowStage SetStage(IDamageable target)
        {
            var foe = (Component)target;
            Collider2D shape = foe.GetComponentInChildren<Collider2D>();
            Vector2 middle = shape != null ? (Vector2)shape.bounds.center : (Vector2)foe.transform.position + new Vector2(0f, 1.2f);
            Vector2 home = SafeLanding(middle);
            float way = Mathf.Abs(middle.x - home.x) > 0.3f ? Mathf.Sign(middle.x - home.x) : Facing;
            // The lowest floor both can agree on: what lies under the boss, or his own if the boss hangs over nothing.
            float floor = FloorBelow(middle, WidestRoom, out float under) ? under : Mathf.Min(home.y, middle.y);
            float left = middle.x - Free(middle, Vector2.left, WidestRoom), right = middle.x + Free(middle, Vector2.right, WidestRoom), top = middle.y + Free(middle, Vector2.up, HighestRoom);
            return new ShowStage(home, middle, way, Rect.MinMaxRect(left, floor, right, Mathf.Max(top, floor + ShowStage.Head)));
        }

        private float Free(Vector2 from, Vector2 way, float reach)
        {
            float best = reach;
            int count = Physics2D.Raycast(from, way, Filter(tuning.wallMask, false), castHits, reach);
            for (int i = 0; i < count; i++) if (castHits[i].distance > 0f) best = Mathf.Min(best, castHits[i].distance);
            return best;
        }

        /// <summary>
        /// Where the fight goes on for him. On the ground he keeps his place. Caught in the air, over a pit or in a fire he comes down on the
        /// nearest free floor, toward the boss first. If there is none he stays where he was, protected for a moment.
        /// </summary>
        private Vector2 SafeLanding(Vector2 bossMiddle)
        {
            Vector2 here = body.position;
            if (IsGrounded && !InDanger(here)) return here;
            float way = bossMiddle.x < here.x ? -1f : 1f;
            for (int i = 0; i <= LandingSteps * 2; i++)
            {
                float shift = (i + 1) / 2 * LandingStep * (i % 2 == 1 ? way : -way);
                if (CanLand(here, shift, out Vector2 spot) && !InDanger(spot)) return spot;
            }
            return CanLand(here, 0f, out Vector2 below) ? below : here;
        }

        private bool CanLand(Vector2 here, float shift, out Vector2 spot)
        {
            Vector2 up = (Vector2)bodyCollider.bounds.center - body.position;
            spot = here;
            Vector2 over = here + new Vector2(shift, 0f);
            if (shift != 0f && Blocked(here + up, over + up)) return false;
            if (!FloorBelow(over + new Vector2(0f, 0.3f), LandingReach, out float floor)) return false;
            spot = new Vector2(over.x, floor + FloorSkin);
            return Physics2D.OverlapBox(spot + up, (Vector2)bodyCollider.bounds.size, 0f, Filter(tuning.wallMask, false), overlaps) == 0;
        }

        /// <summary>Something that hurts reaches this spot.</summary>
        private bool InDanger(Vector2 spot)
        {
            Vector2 up = (Vector2)bodyCollider.bounds.center - body.position;
            var own = new Rect(spot + up - (Vector2)bodyCollider.bounds.extents, bodyCollider.bounds.size);
            foreach (BossHazard h in FindObjectsByType<BossHazard>(FindObjectsSortMode.None))
            {
                if (!h.InUse || h.Returned || h.Spec.Harmless) continue;
                Vector2 middle = h.Position + h.Spec.HitOffset, half = h.Spec.Size * 0.5f;
                float angle = h.Spec.Angle * Mathf.Deg2Rad, cos = Mathf.Abs(Mathf.Cos(angle)), sin = Mathf.Abs(Mathf.Sin(angle));
                half = new Vector2(half.x * cos + half.y * sin, half.x * sin + half.y * cos);
                if (own.Overlaps(new Rect(middle - half, half * 2f))) return true;
            }
            return false;
        }

        /// <summary>His body goes where the show leaves him. While it runs only his picture moves.</summary>
        private void TakePlace(Vector2 home)
        {
            velocity = Vector2.zero;
            PushBody(Vector2.zero);
            if ((home - body.position).sqrMagnitude < 0.0001f) return;
            body.position = home;
            transform.position = home;
            Physics2D.SyncTransforms();
        }
    }
}

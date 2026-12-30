using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Shared overlap query for boss swings and hazards.</summary>
    public static class BossHits
    {
        public const int GroundLayer = 8, PlayerLayer = 9, BossLayer = 10;

        private static readonly Collider2D[] Buffer = new Collider2D[16];

        /// <summary>Somebody in the box is slipping away, guarding or parrying at this very moment.</summary>
        public static bool IsAnswered(Vector2 center, Vector2 size, float angle)
        {
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(1 << PlayerLayer);
            int count = Physics2D.OverlapBox(center, size, angle, filter, Buffer);
            for (int i = 0; i < count; i++)
            {
                PlayerController player = Buffer[i] != null ? Buffer[i].GetComponentInParent<PlayerController>() : null;
                if (player != null && (player.State == PlayerState.MoveTech || player.Vitals.IsEvading)) return true;
            }
            return false;
        }

        /// <summary>
        /// Strikes every living player-team target in the box that is not in <paramref name="struck"/>,
        /// and adds it, so a dodged swing does not catch the player as the dodge ends.
        /// Returns the last outcome.
        /// </summary>
        public static HitOutcome Strike(Vector2 center, Vector2 size, DamageInfo hit, Vector2 origin, HashSet<IDamageable> struck, float angle = 0f)
        {
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(1 << PlayerLayer);
            int count = Physics2D.OverlapBox(center, size, angle, filter, Buffer);
            HitOutcome result = HitOutcome.Ignored;
            for (int i = 0; i < count; i++)
            {
                Collider2D other = Buffer[i];
                if (other == null) continue;
                var target = other.GetComponentInParent<IDamageable>();
                if (target == null || target.Team == hit.Team || !target.IsAlive || !struck.Add(target)) continue;

                hit.Point = other.ClosestPoint(center);
                float side = other.bounds.center.x - origin.x;
                hit.Direction = new Vector2(side >= 0f ? 1f : -1f, 0f);
                result = target.ReceiveHit(in hit);
                if (result != HitOutcome.Ignored) GameEvents.HitResolved?.Invoke(hit, result, ((Component)target).gameObject);
            }
            return result;
        }
    }
}

using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>What bosses share when they learn something new. See BossGrowth.</summary>
    public static class GrownAttacks
    {
        /// <summary>Adds an attack to his own copy of the definition, also as something that may follow the named ones.</summary>
        public static void Learn(BossDefinition own, BossAttackDefinition attack, params string[] after)
        {
            if (own.FindAttack(attack.id) != null) return;
            own.attacks.Add(attack);
            foreach (string id in after)
            {
                BossAttackDefinition before = own.FindAttack(id);
                if (before != null) before.followUps = new List<string>(before.followUps ?? new List<string>()) { attack.id };
            }
        }

        /// <summary>The clip to play: his own, or that of a similar attack while the new one has no pictures. He never freezes in an old pose.</summary>
        public static string Clip(SpriteAnimator animator, string clip, string attackId, string like)
        {
            string ending = "_" + attackId;
            if (animator == null || animator.set == null || !clip.EndsWith(ending, StringComparison.Ordinal) || animator.set.Find(clip) != null) return clip;
            return clip.Substring(0, clip.Length - ending.Length) + "_" + like;
        }

        /// <summary>Takes away whatever these blows left in the arena. Hazards are named "attack_kind".</summary>
        public static void Drop(BossHazardPool pool, string blowId)
        {
            if (pool == null) return;
            for (int i = 0; i < pool.All.Count; i++)
            {
                BossHazard hazard = pool.All[i];
                if (hazard != null && hazard.InUse && hazard.Spec.Hit.AttackId != null && hazard.Spec.Hit.AttackId.StartsWith(blowId, StringComparison.Ordinal)) pool.Release(hazard);
            }
        }
    }
}

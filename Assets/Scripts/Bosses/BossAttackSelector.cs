using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>Weighted choice that never repeats the last attack while the boss knows another one.</summary>
    public static class BossAttackSelector
    {
        public static BossAttackDefinition Choose(IReadOnlyList<BossAttackDefinition> attacks, int act, float distance,
            string lastId, Func<string, bool> isReady, Random random, bool ignoreRange = false)
        {
            bool hasAlternative = false;
            for (int i = 0; i < attacks.Count; i++)
                if (attacks[i].weight > 0f && attacks[i].AllowedIn(act) && attacks[i].id != lastId) hasAlternative = true;

            float total = 0f;
            for (int i = 0; i < attacks.Count; i++)
                if (Eligible(attacks[i])) total += attacks[i].weight;
            if (total <= 0f) return null;

            double roll = random.NextDouble() * total;
            BossAttackDefinition picked = null;
            for (int i = 0; i < attacks.Count; i++)
            {
                if (!Eligible(attacks[i])) continue;
                picked = attacks[i];
                roll -= picked.weight;
                if (roll < 0d) break;
            }
            return picked;

            bool Eligible(BossAttackDefinition a) =>
                a.weight > 0f && a.AllowedIn(act)
                && (a.id != lastId || !hasAlternative)
                && (ignoreRange || a.InRange(distance))
                && (isReady == null || isReady(a.id));
        }
    }
}

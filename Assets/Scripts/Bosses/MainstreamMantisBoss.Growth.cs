using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Every rival who falls signs with him (BossGrowth). Twist: an encore, one blow of his own after the hook. Ability: medleys already
    /// on side B, and a busier chart in act 6 (MantisChart). Passive: royalties, more damage. Numbers are provisional.
    /// </summary>
    public partial class MainstreamMantisBoss
    {
        [Header("Growth")]
        [Tooltip("Up to this distance the encore is the straight claw, further away the three lines.")] public float encoreReach = 6f;
        [Tooltip("He bows after the encore instead of after the hook: added to its recovery.")] public float encoreBow = 0.7f;
        [Tooltip("His blows at growth level 3. The same share as the relic Royalties.")] public float royalties = 1.15f;

        private string encoreId;

        /// <summary>He has a lot of health of his own, so eight rivals make a fifth more, not a third.</summary>
        protected override float HealthPerRival => 0.025f;
        protected override float PassiveDamage => royalties;
        protected override void OnGrown(int level) => MainstreamMantisContent.Grow(definition, level);

        private bool PlaysEncore => GrowthLevel >= BossGrowth.Twist && CanAct && StaggerShare < 1f;

        private void BeginEncore()
        {
            BossAttackDefinition encore = definition.FindAttack(DistanceToTarget <= encoreReach ? SignHere : FinePrint);
            BeginTelegraph(encore);
            encoreId = encore.id;   // every other telegraph forgets it
        }
    }
}

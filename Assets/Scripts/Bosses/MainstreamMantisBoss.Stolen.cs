using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Act 5: Funky's own combo, in order, with Funky's reach and timing. The content takes both from StartingMoves.</summary>
    public partial class MainstreamMantisBoss
    {
        public static readonly string[] StolenOrder = { "stolen_quick_draw", "stolen_rake", "stolen_banana_boogie", "stolen_cyclone", "stolen_execution" };
        /// <summary>Whose they are, in the same order.</summary>
        public static readonly string[] StolenFrom = { MoveIds.QuickDraw, MoveIds.Rake, MoveIds.BananaBoogie, MoveIds.FunkyCyclone, MoveIds.Execution };
        public static bool IsStolen(string id) => Array.IndexOf(StolenOrder, id) >= 0;

        [Header("Act 5")]
        [Tooltip("The original beats the copy.")] public float originalBonus = 1.25f;
        [Tooltip("Extra opening when all five have missed.")] public float missedRest = 1.6f;
        [Tooltip("How high he leaps in his Banana Boogie.")] public float boogieHeight = 0.64f;

        private bool stolenLanded;

        private static bool IsFunkysOwn(string id) => id != null && id.StartsWith("funky.", StringComparison.Ordinal);

        protected override void OnSwingAnswered(BossAttackDefinition attack, HitOutcome outcome)
        {
            if (IsStolen(attack.id) && (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded)) stolenLanded = true;
        }

        private void TickStolen(BossAttackDefinition attack, float time, float dt)
        {
            float moves = attack.windows[attack.windows.Count - 1].end;
            if (time > moves) { FallToFloor(dt); return; }
            Advance(attack.moveSpeed * dt);
            if (attack.id == StolenOrder[2]) Position = new Vector2(Position.x, FloorY + 4f * boogieHeight * (time / moves) * (1f - time / moves));
        }

        protected override float ExtraRecovery(BossAttackDefinition attack) => attack.id == StolenOrder[4] && !stolenLanded ? missedRest : attack.id == encoreId ? encoreBow : 0f;
    }
}

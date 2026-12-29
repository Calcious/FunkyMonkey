using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Counts time, hits and flasks from the first bell to the result, then hands the fight to the save.</summary>
    public class DuelTracker : MonoBehaviour
    {
        public DuelStats Current => stats;

        private DuelStats stats;
        private bool counting;
        private int flasks = -1;
        private bool closerPending;  // this Closer has not landed yet; its later hits do not count again
        private bool dodgeCounted;   // a long swing reports the same dodge many times

        private void OnEnable()
        {
            GameEvents.EncounterStateChanged += OnState;
            GameEvents.HitResolved += OnHit;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.BossPhaseChanged += OnAct;
            GameEvents.MoveTechUsed += OnMoveTech;
            GameEvents.PlayerAttackStarted += OnAttack;
            GameEvents.BossStaggered += OnStagger;
        }

        private void OnDisable()
        {
            GameEvents.EncounterStateChanged -= OnState;
            GameEvents.HitResolved -= OnHit;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.BossPhaseChanged -= OnAct;
            GameEvents.MoveTechUsed -= OnMoveTech;
            GameEvents.PlayerAttackStarted -= OnAttack;
            GameEvents.BossStaggered -= OnStagger;
        }

        // Scaled time: a paused game does not cost the player a grade.
        private void Update() { if (counting) stats.seconds += Time.deltaTime; }

        private void OnState(string bossId, EncounterState state)
        {
            switch (state)
            {
                case EncounterState.Intro:
                    stats = new DuelStats { act = 1 };
                    counting = false;
                    break;
                case EncounterState.Fighting:
                    counting = true;
                    break;
                case EncounterState.Victory:
                case EncounterState.Defeat:
                    if (!counting) return;
                    counting = false;
                    DuelResult result = GameProgress.RecordDuel(bossId, stats, state == EncounterState.Victory, TargetSeconds());
                    if (result == null) break;
                    GameEvents.DuelFinished?.Invoke(bossId, result);
                    foreach (string relic in result.NewRelics) GameEvents.RelicUnlocked?.Invoke(relic);
                    break;
            }
        }

        private static float TargetSeconds()
        {
            var director = FindFirstObjectByType<EncounterDirector>();
            return director != null && director.boss != null && director.boss.definition != null ? director.boss.definition.targetSeconds : 180f;
        }

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            if (!counting) return;
            if (hit.Team == Team.Player)
            {
                if (outcome != HitOutcome.Hit && outcome != HitOutcome.Killed) return;
                if (hit.Airborne) stats.airHits++;
                if (hit.OnStaggered) stats.staggeredHits++;
                if (!closerPending || hit.Echo || hit.AttackId == McBambooBoss.WordReturn) return;
                closerPending = false;
                stats.closers++;
                return;
            }
            if (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed) stats.hitsTaken++;
            if (outcome != HitOutcome.Evaded || dodgeCounted) return;
            dodgeCounted = true;
            stats.perfectDodges++;
        }

        private void OnMoveTech(GameObject player, string techId) => dodgeCounted = false;

        private void OnAttack(GameObject player, string moveId, ComboSlot slot) => closerPending = slot == ComboSlot.Closer;

        private void OnFlasks(int left, int max)
        {
            if (counting && flasks >= 0 && left < flasks) stats.flasksUsed += flasks - left;
            if (counting && flasks >= 0 && left > flasks) stats.flasksRegained += left - flasks;
            flasks = left;
        }

        private void OnStagger(GameObject boss) { if (counting) stats.staggers++; }

        private void OnAct(string bossId, int act) { if (counting) stats.act = act; }
    }
}

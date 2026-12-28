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

        private void OnEnable()
        {
            GameEvents.EncounterStateChanged += OnState;
            GameEvents.HitResolved += OnHit;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.BossPhaseChanged += OnAct;
        }

        private void OnDisable()
        {
            GameEvents.EncounterStateChanged -= OnState;
            GameEvents.HitResolved -= OnHit;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.BossPhaseChanged -= OnAct;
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
                    if (result != null) GameEvents.DuelFinished?.Invoke(bossId, result);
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
            if (counting && hit.Team == Team.Boss && (outcome == HitOutcome.Hit || outcome == HitOutcome.Killed)) stats.hitsTaken++;
        }

        private void OnFlasks(int left, int max)
        {
            if (counting && flasks >= 0 && left < flasks) stats.flasksUsed += flasks - left;
            flasks = left;
        }

        private void OnAct(string bossId, int act) { if (counting) stats.act = act; }
    }
}

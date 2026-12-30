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
        private bool gift;                        // the next change of the count is nobody's merit and nobody's use
        private bool closerPending;  // this Closer has not landed yet; its later hits do not count again
        private bool dodgeCounted;   // a long swing reports the same dodge many times

        private void OnEnable()
        {
            GameEvents.EncounterStateChanged += OnState;
            GameEvents.HitResolved += OnHit;
            GameEvents.DamageShown += OnDamage;
            GameEvents.FlasksChanged += OnFlasks;
            GameEvents.FlaskTaken += OnFlaskTaken;
            GameEvents.FlaskRefilled += OnFlaskRefilled;
            GameEvents.BossPhaseChanged += OnAct;
            GameEvents.MoveTechUsed += OnMoveTech;
            GameEvents.PlayerAttackStarted += OnAttack;
            GameEvents.BossStaggered += OnStagger;
            GameEvents.PlayerStaggered += OnLostBalance;
        }

        private void OnDisable()
        {
            GameEvents.EncounterStateChanged -= OnState;
            GameEvents.HitResolved -= OnHit;
            GameEvents.DamageShown -= OnDamage;
            GameEvents.FlasksChanged -= OnFlasks;
            GameEvents.FlaskTaken -= OnFlaskTaken;
            GameEvents.FlaskRefilled -= OnFlaskRefilled;
            GameEvents.BossPhaseChanged -= OnAct;
            GameEvents.MoveTechUsed -= OnMoveTech;
            GameEvents.PlayerAttackStarted -= OnAttack;
            GameEvents.BossStaggered -= OnStagger;
            GameEvents.PlayerStaggered -= OnLostBalance;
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
                if (hit.Remix)
                {
                    if (!hit.Echo && !hit.Thrown) stats.remixes++;   // neither its echo nor its feathers count again
                    return;
                }
                if (hit.Thrown) return;   // the challenges are about the sword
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

        /// <summary>Only what the boss himself lost: no hologram, no bell, no bin.</summary>
        private void OnDamage(GameObject who, float amount, Vector2 at, DamageKind kind)
        {
            if (!counting || amount <= 0f || kind == DamageKind.Healed || kind == DamageKind.Taken) return;
            if (who != null && who.TryGetComponent(out BossController _)) stats.damageDealt += amount;
        }

        /// <summary>One press counts once, however many bolts it has.</summary>
        private void OnMoveTech(GameObject player, string techId)
        {
            if (player != null && player.TryGetComponent(out PlayerController funky) && funky.MoveTechGoesOn) return;
            dodgeCounted = false;
        }

        private void OnAttack(GameObject player, string moveId, ComboSlot slot) => closerPending = slot == ComboSlot.Closer;

        private void OnFlasks(int left, int max)
        {
            if (gift) { gift = false; flasks = left; return; }
            if (counting && flasks >= 0 && left < flasks) stats.flasksUsed += flasks - left;
            if (counting && flasks >= 0 && left > flasks) stats.flasksRegained += left - flasks;
            flasks = left;
        }

        /// <summary>A stolen flask was not used, and getting it back earns nothing.</summary>
        private void OnFlaskTaken(Vector2 thief, bool back) => gift = true;

        /// <summary>A relic filled one: that is not earned by attacking.</summary>
        private void OnFlaskRefilled() => gift = true;

        private void OnStagger(GameObject boss) { if (counting) stats.staggers++; }

        private void OnLostBalance(GameObject player, float seconds) { if (counting) stats.timesStaggered++; }

        private void OnAct(string bossId, int act) { if (counting) stats.act = act; }
    }
}

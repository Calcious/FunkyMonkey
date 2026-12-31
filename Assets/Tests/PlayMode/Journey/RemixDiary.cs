using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.Tests
{
    /// <summary>Writes down what every Remix Attack of a duel took, what was cut off, and when and where the rest and the last beats arrived.</summary>
    public sealed class RemixDiary : IDisposable
    {
        private readonly BossController boss;
        private readonly float start = Time.time;
        private readonly List<string> lines = new List<string>();
        private float struckAt = -1f, before, total;
        public int Strikes { get; private set; }
        public int Rests { get; private set; }

        public RemixDiary(BossController boss)
        {
            this.boss = boss;
            GameEvents.RemixAttackEnded += OnEnded;
            GameEvents.HitResolved += OnHit;
            GameEvents.RemixAftershock += OnRest;
        }

        private void OnEnded(GameObject player, string id) => before = boss.Health;

        private void OnHit(DamageInfo hit, HitOutcome outcome, GameObject target)
        {
            if (!hit.Remix || hit.Echo) return;
            Strikes++;
            struckAt = Time.time;
            total += before - boss.Health;
            lines.Add($"{Time.time - start:0}s remix takes {before - boss.Health:0}, carried {boss.Carried:0}, now act {boss.Act}");
        }

        private void OnRest(GameObject who, string id, float amount, Vector2 at)
        {
            Rests++;
            total += amount;
            lines.Add($"{Time.time - start:0}s the rest takes {amount:0} in act {boss.Act}, {Time.time - struckAt:0.0}s later");
        }

        public override string ToString() => $"remixes {Strikes}, rests {Rests}, taken in all {total:0}, on average {(Strikes > 0 ? total / Strikes : 0f):0}\n    " + string.Join("\n    ", lines);

        public void Dispose()
        {
            GameEvents.RemixAttackEnded -= OnEnded;
            GameEvents.HitResolved -= OnHit;
            GameEvents.RemixAftershock -= OnRest;
        }
    }
}

using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>Things counted over every fight, won or lost, that challenges ask for.</summary>
    public enum RelicChallenge { PerfectDodges, FlasksRegained, ClosersLanded }

    /// <summary>What the equipped relics do together. All values are shares of one: 0.05 is 5%.</summary>
    public struct RelicEffects
    {
        /// <summary>This share of each hit is dealt again as poison, spread over PoisonSeconds.</summary>
        public float Poison, PoisonSeconds;
        public bool NoCriticals;
        /// <summary>Share of full health restored each second.</summary>
        public float Regeneration;
        /// <summary>Added to full health, running speed and damage taken. Negative takes away.</summary>
        public float MaxHealth, Speed, DamageTaken;

        public void Add(in RelicEffects other)
        {
            Poison += other.Poison;
            PoisonSeconds = Math.Max(PoisonSeconds, other.PoisonSeconds);
            NoCriticals |= other.NoCriticals;
            Regeneration += other.Regeneration;
            MaxHealth += other.MaxHealth;
            Speed += other.Speed;
            DamageTaken += other.DamageTaken;
        }
    }

    public sealed class RelicDefinition
    {
        public string Id, Name, Icon;
        /// <summary>What it gives and what it costs, in player words.</summary>
        public string Gain, Cost;
        /// <summary>How to unlock it, in player words.</summary>
        public string Condition;
        public RelicChallenge Challenge;
        public int Target;
        public RelicEffects Effects;
    }

    /// <summary>
    /// Global effects earned by completing challenges. Every relic gives something and takes something.
    /// Engine-free and data only: a new relic is one entry here and one icon in UiForge. Numbers are provisional.
    /// </summary>
    public static class Relics
    {
        public const int Slots = 3;

        public static readonly RelicDefinition[] All =
        {
            new RelicDefinition
            {
                Id = RelicIds.Poison, Name = "Poison", Icon = "relic_poison",
                Gain = "Every hit poisons for 5% of its damage over 10 seconds.", Cost = "You can no longer land criticals.",
                Condition = "Land 100 Closers", Challenge = RelicChallenge.ClosersLanded, Target = 100,
                Effects = new RelicEffects { Poison = 0.05f, PoisonSeconds = 10f, NoCriticals = true }
            },
            new RelicDefinition
            {
                Id = RelicIds.Regeneration, Name = "Health Regen", Icon = "relic_regen",
                Gain = "Restores 1% health every second.", Cost = "10% less maximum health.",
                Condition = "Refill 10 flasks by attacking", Challenge = RelicChallenge.FlasksRegained, Target = 10,
                Effects = new RelicEffects { Regeneration = 0.01f, MaxHealth = -0.1f }
            },
            new RelicDefinition
            {
                Id = RelicIds.Speed, Name = "Movement Speed", Icon = "relic_speed",
                Gain = "Run 10% faster.", Cost = "You take 10% more damage.",
                Condition = "Land 100 perfect dodges", Challenge = RelicChallenge.PerfectDodges, Target = 100,
                Effects = new RelicEffects { Speed = 0.1f, DamageTaken = 0.1f }
            }
        };

        public static RelicDefinition Find(string id) => Array.Find(All, r => r.Id == id);

        /// <summary>The sum of what is equipped. Unknown ids count for nothing.</summary>
        public static RelicEffects Total(IEnumerable<string> equipped)
        {
            var total = new RelicEffects();
            foreach (string id in equipped)
            {
                RelicDefinition relic = Find(id);
                if (relic != null) total.Add(relic.Effects);
            }
            return total;
        }
    }
}

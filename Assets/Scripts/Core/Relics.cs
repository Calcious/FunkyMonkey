using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>Things counted over every fight, won or lost, that challenges ask for.</summary>
    public enum RelicChallenge { PerfectDodges, FlasksRegained, ClosersLanded, FlasksDrunk, Staggers, AirHits, StaggeredHits }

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
        /// <summary>More flasks that can be won back in a fight, and what one heals instead of the usual share (0 keeps it).</summary>
        public int ExtraRefills;
        public float FlaskHeal;
        /// <summary>Added to damage taken during an attack, and at any other time.</summary>
        public float DamageTakenAttacking, DamageTakenIdle;
        /// <summary>Added to damage dealt and taken while off the ground.</summary>
        public float AirDamage, AirDamageTaken;
        /// <summary>Added to all damage dealt, and to all stagger.</summary>
        public float Damage, Stagger;

        public void Add(in RelicEffects other)
        {
            Poison += other.Poison;
            PoisonSeconds = Math.Max(PoisonSeconds, other.PoisonSeconds);
            NoCriticals |= other.NoCriticals;
            Regeneration += other.Regeneration;
            MaxHealth += other.MaxHealth;
            Speed += other.Speed;
            DamageTaken += other.DamageTaken;
            ExtraRefills += other.ExtraRefills;
            if (other.FlaskHeal > 0f) FlaskHeal = FlaskHeal > 0f ? Math.Min(FlaskHeal, other.FlaskHeal) : other.FlaskHeal;
            DamageTakenAttacking += other.DamageTakenAttacking;
            DamageTakenIdle += other.DamageTakenIdle;
            AirDamage += other.AirDamage;
            AirDamageTaken += other.AirDamageTaken;
            Damage += other.Damage;
            Stagger += other.Stagger;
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
            },
            new RelicDefinition
            {
                Id = RelicIds.ExtraRefill, Name = "Extra Refill", Icon = "relic_refill",
                Gain = "Refill up to 2 flasks per fight by attacking, not 1.", Cost = "Flasks heal 50% instead of 75%.",
                Condition = "Drink 30 flasks", Challenge = RelicChallenge.FlasksDrunk, Target = 30,
                Effects = new RelicEffects { ExtraRefills = 1, FlaskHeal = 0.5f }
            },
            new RelicDefinition
            {
                Id = RelicIds.AttackArmor, Name = "Attack Armor", Icon = "relic_armor",
                Gain = "Take 25% less damage while attacking.", Cost = "Take 15% more damage while not attacking.",
                Condition = "Stagger bosses 25 times", Challenge = RelicChallenge.Staggers, Target = 25,
                Effects = new RelicEffects { DamageTakenAttacking = -0.25f, DamageTakenIdle = 0.15f }
            },
            new RelicDefinition
            {
                Id = RelicIds.AirPower, Name = "Air Power", Icon = "relic_air",
                Gain = "Deal 25% more damage while in the air.", Cost = "Take 25% more damage while in the air.",
                Condition = "Land 150 hits in the air", Challenge = RelicChallenge.AirHits, Target = 150,
                Effects = new RelicEffects { AirDamage = 0.25f, AirDamageTaken = 0.25f }
            },
            new RelicDefinition
            {
                Id = RelicIds.StaggerPower, Name = "Stagger Power", Icon = "relic_stagger",
                Gain = "Your hits stagger bosses 20% more.", Cost = "You deal 30% less damage.",
                Condition = "Hit staggered bosses 100 times", Challenge = RelicChallenge.StaggeredHits, Target = 100,
                Effects = new RelicEffects { Stagger = 0.2f, Damage = -0.3f }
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

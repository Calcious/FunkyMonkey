using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>Things counted over every fight, won or lost, that challenges ask for.</summary>
    public enum RelicChallenge { PerfectDodges, FlasksRegained, ClosersLanded, FlasksDrunk, Staggers, AirHits, StaggeredHits, RemixAttacks, TimesStaggered, DamageDealt }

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
        /// <summary>Added to the damage of Remix Attacks, and to what fills their meter.</summary>
        public float RemixDamage, RemixGain;
        /// <summary>Flasks refilled when a boss is staggered.</summary>
        public int FlasksOnStagger;
        /// <summary>Added to the stagger Funky takes, and to how long he stays staggered.</summary>
        public float StaggerTaken, StaggeredLonger;
        /// <summary>This share of what a boss really loses comes back as health.</summary>
        public float Siphon;
        /// <summary>Added to all damage dealt while the combo has moves of TeachersNeeded different bosses or more.</summary>
        public float TeachersDamage;
        public const int TeachersNeeded = 3;
        /// <summary>No build bonus counts more moves of one owner than this. 0 is no limit.</summary>
        public int BonusCap;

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
            RemixDamage += other.RemixDamage;
            RemixGain += other.RemixGain;
            FlasksOnStagger += other.FlasksOnStagger;
            StaggerTaken += other.StaggerTaken;
            StaggeredLonger += other.StaggeredLonger;
            Siphon += other.Siphon;
            TeachersDamage += other.TeachersDamage;
            if (other.BonusCap > 0) BonusCap = BonusCap > 0 ? Math.Min(BonusCap, other.BonusCap) : other.BonusCap;
        }
    }

    public sealed class RelicDefinition
    {
        public string Id, Name, Icon;
        /// <summary>What it gives and what it costs, in player words.</summary>
        public string Gain, Cost;
        /// <summary>How to unlock it, in player words.</summary>
        public string Condition;
        /// <summary>The boss who hands it over when he is beaten, at once and without a challenge. Null for the others.</summary>
        public string Boss;
        public RelicChallenge Challenge;
        public int Target;
        public RelicEffects Effects;
    }

    /// <summary>
    /// Global effects earned by completing challenges, and one that a boss leaves behind. Every relic gives something and takes something.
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
                Gain = "Your hits poison the boss: 5% of their damage again over 10 seconds.", Cost = "You no longer deal criticals.",
                Condition = "Land 100 Closers", Challenge = RelicChallenge.ClosersLanded, Target = 100,
                Effects = new RelicEffects { Poison = 0.05f, PoisonSeconds = 10f, NoCriticals = true }
            },
            new RelicDefinition
            {
                Id = RelicIds.Regeneration, Name = "Health Regen", Icon = "relic_regen",
                Gain = "You regain 1% of your health every second.", Cost = "10% less maximum health.",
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
                Gain = "Your attacks refill up to 2 flasks, not 1.", Cost = "Flasks heal 50% instead of 75%.",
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
            },
            new RelicDefinition
            {
                Id = RelicIds.RemixPower, Name = "Remix Special", Icon = "relic_remix",
                Gain = "Remix Attacks deal 50% more damage.", Cost = "The Remix Meter fills 50% slower.",
                Condition = "Land 10 Remix Attacks", Challenge = RelicChallenge.RemixAttacks, Target = 10,
                Effects = new RelicEffects { RemixDamage = 0.5f, RemixGain = -0.5f }
            },
            new RelicDefinition
            {
                Id = RelicIds.RiskyRecovery, Name = "Risky Recovery", Icon = "relic_risk",
                Gain = "Staggering a boss refills one flask.", Cost = "You take double damage.",
                Condition = "Stagger bosses 60 times", Challenge = RelicChallenge.Staggers, Target = 60,
                Effects = new RelicEffects { FlasksOnStagger = 1, DamageTaken = 1f }
            },
            new RelicDefinition
            {
                Id = RelicIds.SteadyFeet, Name = "Steady Feet", Icon = "relic_steady",
                Gain = "Attacks stagger you 25% less.", Cost = "When staggered, you stay staggered 25% longer.",
                Condition = "Get staggered 10 times", Challenge = RelicChallenge.TimesStaggered, Target = 10,
                Effects = new RelicEffects { StaggerTaken = -0.25f, StaggeredLonger = 0.25f }
            },
            new RelicDefinition
            {
                Id = RelicIds.Siphon, Name = "Siphon", Icon = "relic_siphon",
                Gain = "Heals you for 10% of the damage you deal to a boss.", Cost = "You deal 10% less damage.",
                Condition = "Deal 15,000 damage to bosses", Challenge = RelicChallenge.DamageDealt, Target = 15000,
                Effects = new RelicEffects { Siphon = 0.1f, Damage = -0.1f }
            },
            new RelicDefinition
            {
                Id = RelicIds.Royalties, Name = "Royalties", Icon = "relic_royalties",
                Gain = "15% more damage with moves of 3 or more bosses in your combo.", Cost = "No build bonus counts more than 2 of your moves.",
                Condition = "Beat Mainstream Mantis", Boss = BossIds.MainstreamMantis, Target = 1,
                Effects = new RelicEffects { TeachersDamage = 0.15f, BonusCap = 2 }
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

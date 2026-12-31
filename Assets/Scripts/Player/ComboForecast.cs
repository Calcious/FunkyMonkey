using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>What a forecast has to know about one combo move. Read from its tuning, so a new move needs nothing extra.</summary>
    public sealed class MoveFacts
    {
        public readonly struct Blow
        {
            public readonly float Damage, Stagger;
            /// <summary>Funky is off the ground when it strikes, if he started the move on it.</summary>
            public readonly bool Air;
            public Blow(float damage, float stagger, bool air) { Damage = damage; Stagger = stagger; Air = air; }
        }

        public readonly string Id, Boss;
        /// <summary>An id with the same owner but no attribute: the move as it would be without one.</summary>
        public readonly string Plain;
        public readonly Trait Trait;
        public readonly bool[] Slots = new bool[ComboForecast.Steps];
        /// <summary>Until the next attack may follow.</summary>
        public readonly float Seconds;
        public readonly Blow[] Blows;

        public MoveFacts(string id, IEnumerable<ComboSlot> slots, float seconds, Blow[] blows)
        {
            Id = id;
            Boss = MoveIds.BossOf(id);
            Plain = id.Substring(0, id.IndexOf('.') + 1) + "plain";
            Trait = MoveTraits.KindOf(id);
            foreach (ComboSlot slot in slots) Slots[(int)slot] = true;
            Seconds = Math.Max(0.1f, seconds);
            Blows = blows;
        }

        public static MoveFacts Of(MoveDefinition move, PlayerTuning tuning)
        {
            var blows = new Blow[move.hits.Count];
            for (int i = 0; i < blows.Length; i++) blows[i] = new Blow(move.hits[i].damage, move.hits[i].stagger, Height(move, tuning, move.hits[i].time) > 0.05f);
            return new MoveFacts(move.id, move.eligibleSlots, move.CancelTime, blows);
        }

        /// <summary>How high the move has carried him by then.</summary>
        private static float Height(MoveDefinition move, PlayerTuning tuning, float at)
        {
            const float step = 0.01f;
            float height = 0f, speed = move.leapVelocity;
            if (speed <= 0f) return 0f;
            for (float t = 0f; t < at; t += step)
            {
                speed = Math.Max(speed - tuning.gravity * (speed < 0f ? tuning.fallGravityMultiplier * move.fallGravity : 1f) * step, -tuning.maxFallSpeed);
                if (move.diveTime > 0f && t >= move.diveTime) speed = -move.diveSpeed;
                height += speed * step;
                if (height <= 0f) return 0f;
            }
            return height;
        }
    }

    /// <summary>What a combo has during a step: what earlier parts have built up for it.</summary>
    public enum ComboMeter { Volume, Tempo, Speed, Critical, Discord }

    /// <summary>
    /// Plays a combo through the real ComboFlow on paper and says what it is worth, in a few typical moments of a fight.
    /// Any part of the build can be left out, so the difference shows what that part really does for the others.
    /// No synergy is written down here: they all come out of the rules, new attributes included. Engine-free.
    /// </summary>
    public sealed class ComboForecast
    {
        public const int Steps = 5;
        /// <summary>Parts of a build, as bits: the attributes of the five steps, the build bonuses, the set, then the relics.</summary>
        public const int StatPart = Steps, ConfigPart = 28, RelicPart = 29, All = ~0;
        public static int Bit(int part) => 1 << part;
        public static int StatBit(BonusStat stat) => 1 << StatPart + (int)stat;

        /// <summary>One moment of a fight.</summary>
        private sealed class Moment
        {
            public float Weight, Unhit, Health, FoeHealth, FoeStagger;
            public int Flasks;
            public bool Committed, Recharging, Evades, Staggered;
            public float[] Rolls;
        }

        private static readonly Moment[] Moments =
        {
            // In control, trading blows, in trouble, and the boss on his knees. The last one counts for more the more a combo staggers.
            new Moment { Weight = 0.35f, Unhit = 8f, Health = 0.95f, FoeHealth = 0.85f, FoeStagger = 0.3f, Rolls = new[] { 0.1f, 0.9f } },
            new Moment { Weight = 0.4f, Unhit = 2f, Health = 0.6f, FoeHealth = 0.5f, FoeStagger = 0.6f, Flasks = 1, Committed = true, Recharging = true, Evades = true, Rolls = new[] { 0.5f } },
            new Moment { Weight = 0.25f, Unhit = 3f, Health = 0.25f, FoeHealth = 0.2f, FoeStagger = 0.8f, Flasks = 2, Committed = true, Recharging = true, Rolls = new[] { 0.95f } },
            new Moment { Unhit = 7f, Health = 0.7f, FoeHealth = 0.5f, Staggered = true, Flasks = 1, Rolls = new[] { 0.5f } }
        };
        private const float StaggerWorth = 0.5f, OpenBoss = 1.25f, StaggerForOpen = 130f, MostOpen = 0.4f;

        private readonly ComboFlow flow = new ComboFlow();
        private readonly RelicEffects[] relics = new RelicEffects[8];
        private readonly int[] caps;                                    // every limit a mix of the relics puts on the bonuses
        private readonly int[] capOf = new int[8];
        private readonly int[][] stats;                                 // by limit, then by bonus
        private readonly int[] gear;                                    // katana and outfit, by bonus
        private bool teachers;
        private int[] current;
        private readonly MoveFacts[] moves = new MoveFacts[Steps];
        private readonly float[] worth = new float[Steps];
        private readonly float[,] meters = new float[Enum.GetValues(typeof(ComboMeter)).Length, Steps];
        private BuildConfig config;
        private int guest = -1;
        private int on;
        private float[] rolls;
        private int roll;

        /// <summary>What each step was worth in the last forecast, for the same time.</summary>
        public IReadOnlyList<float> StepWorth => worth;

        /// <summary>How much of something a step had in the last forecast, over all moments. Only good for comparing.</summary>
        public float Meter(ComboMeter meter, int step) => meters[(int)meter, step];

        /// <param name="worn">Relics.</param>
        /// <param name="katana">It and the outfit are always there, whatever part of the build is left out. Null counts for nothing.</param>
        public ComboForecast(IReadOnlyList<string> worn, string katana = null, string outfit = null)
        {
            gear = BuildTotals.Gear(katana, outfit);
            flow.Roll = () => rolls[Math.Min(roll++, rolls.Length - 1)];
            for (int mask = 0; mask < relics.Length; mask++)
                for (int i = 0; i < worn.Count && i < Relics.Slots; i++)
                {
                    RelicDefinition relic = (mask & 1 << i) != 0 ? Relics.Find(worn[i]) : null;
                    if (relic != null) relics[mask].Add(relic.Effects);
                }
            caps = Array.ConvertAll(relics, r => r.BonusCap);
            var limits = new List<int>();
            for (int mask = 0; mask < caps.Length; mask++)
            {
                if (!limits.Contains(caps[mask])) limits.Add(caps[mask]);
                capOf[mask] = limits.IndexOf(caps[mask]);
            }
            caps = limits.ToArray();
            stats = Array.ConvertAll(caps, _ => new int[Enum.GetValues(typeof(BonusStat)).Length]);
            current = stats[0];
        }

        /// <summary>The build the next forecasts are about.</summary>
        public void Load(IReadOnlyList<MoveFacts> build)
        {
            var ids = new string[Steps];
            var bosses = new string[Steps];
            for (int i = 0; i < Steps; i++)
            {
                moves[i] = build[i];
                ids[i] = build[i].Id;
                bosses[i] = build[i].Boss;
            }
            config = BuildConfigs.Of(ids, out string alone);
            guest = alone == null ? -1 : Array.IndexOf(ids, alone);
            Count(bosses, config == BuildConfig.SoloAct ? BuildConfigs.SoloActOwnBonus : 1f);
            teachers = BuildBonuses.Teachers(ids) >= RelicEffects.TeachersNeeded;
        }

        /// <summary>Two moves among three that do nothing special: for a first look at who gets along with whom. B may be null.</summary>
        public void LoadPair(MoveFacts filler, MoveFacts a, int slotA, MoveFacts b, int slotB)
        {
            for (int i = 0; i < Steps; i++) moves[i] = filler;
            moves[slotA] = a;
            if (b != null) moves[slotB] = b;
            Count(b == null ? new[] { a.Boss } : new[] { a.Boss, b.Boss }, 1f);
            teachers = false;
            config = BuildConfig.None;
            guest = -1;
        }

        /// <summary>The same sums as BuildBonuses.Total, for every limit at once.</summary>
        private void Count(string[] owners, float times)
        {
            for (int c = 0; c < caps.Length; c++)
            {
                int[] sums = stats[c];
                Array.Clear(sums, 0, sums.Length);
                foreach (BuildBonusRule rule in BuildBonuses.Rules)
                {
                    int moves = 0;
                    foreach (string owner in owners) if (owner == rule.Boss) moves++;
                    if (moves > 0) foreach (var (stat, percent) in rule.PerMove) sums[(int)stat] += percent * BuildBonuses.Counted(moves, caps[c]);
                }
                for (int i = 0; i < sums.Length; i++) sums[i] = Math.Min(100, (int)Math.Round(sums[i] * times));
            }
        }

        /// <summary>What the fight would get out of BuildTotals.</summary>
        public int Stat(BonusStat stat) => BuildTotals.Sum(stat, (on & StatBit(stat)) != 0 ? current[(int)stat] : 0, gear[(int)stat]);

        /// <summary>Worth per second, in points of damage.</summary>
        /// <param name="parts">Bits of the parts that count; All for the build as it is.</param>
        public float Rate(int parts)
        {
            on = parts;
            Array.Clear(worth, 0, Steps);
            Array.Clear(meters, 0, meters.Length);
            RelicEffects relic = relics[parts >> RelicPart & 7];
            current = stats[capOf[parts >> RelicPart & 7]];
            float total = 0f, weights = 0f, staggers = 0f;
            foreach (Moment m in Moments)
            {
                float weight = m.Staggered ? Math.Min(MostOpen, staggers / StaggerForOpen) : m.Weight;
                Play(m, relic, m.Staggered ? weight * OpenBoss : weight, out float value, out float stagger);
                total += value;
                weights += weight;
                if (!m.Staggered) staggers += stagger * m.Weight;
            }
            for (int i = 0; i < Steps; i++) worth[i] /= weights;
            return total / weights;
        }

        private void Play(Moment m, in RelicEffects relic, float weight, out float value, out float staggerRate)
        {
            rolls = m.Rolls;
            roll = 0;
            flow.Clear();
            flow.TechRecharging = m.Recharging;
            bool set = (on & Bit(ConfigPart)) != 0;
            float bonus = relic.Damage + Stat(BonusStat.Damage) * 0.01f + (teachers ? relic.TeachersDamage : 0f) + 0.01f * (Stat(BonusStat.Showtime) * Math.Min(BuildBonuses.ShowtimeSteps, (int)m.Unhit) + BuildBonuses.UnderdogAt(Stat(BonusStat.Underdog), m.Health) + (m.Recharging ? Stat(BonusStat.Spotlight) : 0) + (m.Committed ? 0 : Stat(BonusStat.Stillness)))
                + (set && config == BuildConfig.SoloAct ? BuildConfigs.SoloActDamage : set && config == BuildConfig.Supergroup ? BuildConfigs.SupergroupDamage : 0f);
            float staggerTimes = (1f + Stat(BonusStat.Stagger) * 0.01f) * (1f + relic.Stagger), repeats = 1f + Stat(BonusStat.Echo) * 0.01f, chance = relic.NoCriticals ? 0f : Stat(BonusStat.CriticalChance), air = relic.AirDamage + Stat(BonusStat.AirDamage) * 0.01f;
            var now = new FunkyNow { UnhitSeconds = m.Unhit, HealthShare = m.Health, FlasksGone = m.Flasks };
            float seconds = 0f, staggered = 0f, damage = 0f;
            var each = new Tally();
            // An Encore only pays in the combo after it.
            int rounds = moves[Steps - 1].Trait == Trait.Encore ? 2 : 1;
            for (int round = 0; round < rounds; round++)
            {
                for (int step = 0; step < Steps; step++)
                {
                    MoveFacts move = moves[step];
                    if (flow.HasDiscord) meters[(int)ComboMeter.Discord, step]++;   // before a move uses it up
                    flow.Begin((on & Bit(step)) != 0 ? move.Id : move.Plain, (ComboSlot)step, now);
                    float speed = BuildBonuses.SpeedAt(Stat(BonusStat.AttackSpeed), (ComboSlot)step) + Stat(BonusStat.StepSpeed) * 0.01f + flow.TempoSpeed + (set && config == BuildConfig.PowerTrio ? BuildConfigs.TrioAttackSpeed : 0f);
                    flow.SetSpeed(speed);
                    float critical = relic.NoCriticals ? 0f : flow.SureCritical ? 1f : Math.Min(1f, (chance + flow.CriticalChance) * 0.01f);
                    meters[(int)ComboMeter.Volume, step] += flow.Volume;
                    meters[(int)ComboMeter.Tempo, step] += flow.Tempo;
                    meters[(int)ComboMeter.Speed, step] += speed;
                    meters[(int)ComboMeter.Critical, step] += critical;
                    float times = 1f + critical * (BuildBonuses.CriticalMultiplier - 1f);
                    float own = (set && step == guest ? BuildConfigs.GuestDamage : 0f) + (step == Steps - 1 ? Stat(BonusStat.LastWords) * 0.01f : 0f);
                    if (m.Evades) flow.Evade();
                    float dealt = 0f, shaken = 0f;
                    foreach (MoveFacts.Blow blow in move.Blows)
                    {
                        float amount = blow.Damage * times * Math.Max(0f, 1f + bonus + (blow.Air ? air : 0f) + own + flow.VolumeDamage) * flow.DamageTimes(blow.Air, m.Staggered, m.FoeHealth);
                        shaken += blow.Stagger * staggerTimes * flow.StaggerTimes(m.FoeStagger);
                        amount += flow.ClaimAnswer();
                        flow.Land(amount, m.Committed);
                        dealt += amount;
                    }
                    dealt *= repeats * (1f + relic.Poison);
                    shaken *= repeats;
                    each[step] += dealt + (m.Staggered ? 0f : shaken * StaggerWorth);
                    damage += dealt;
                    if (!m.Staggered) staggered += shaken;
                    seconds += move.Seconds / speed;
                    flow.Tick(move.Seconds / speed);
                    if (flow.Refraining) step = -1;   // back to the Opener, with everything the combo built
                }
                flow.End();
            }
            for (int i = 0; i < Steps; i++) worth[i] += each[i] / seconds * weight;
            staggerRate = staggered / seconds;
            value = (damage / seconds + staggerRate * StaggerWorth) * weight;
        }

        /// <summary>Five numbers without an array.</summary>
        private struct Tally
        {
            private float a, b, c, d, e;
            public float this[int i]
            {
                get => i == 0 ? a : i == 1 ? b : i == 2 ? c : i == 3 ? d : e;
                set { if (i == 0) a = value; else if (i == 1) b = value; else if (i == 2) c = value; else if (i == 3) d = value; else e = value; }
            }
        }
    }
}

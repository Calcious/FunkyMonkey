using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum BuildConfig { None, SoloAct, Featuring, Duet, PowerTrio, Supergroup }

    /// <summary>
    /// Rewards for how the five equipped moves are divided among their owners. One applies at most.
    /// Meant to be worth about the same, each in its own way. Numbers are provisional. Engine-free.
    /// </summary>
    public static class BuildConfigs
    {
        public const float SoloActOwnBonus = 1.2f, SoloActDamage = 0.05f, GuestDamage = 0.6f,
            DuetRecharge = 0.25f, DuetSpeed = 0.1f, TrioAttackSpeed = 0.06f, SupergroupDamage = 0.1f, SupergroupMeter = 0.2f;

        public static readonly BuildConfig[] All = { BuildConfig.SoloAct, BuildConfig.Featuring, BuildConfig.Duet, BuildConfig.PowerTrio, BuildConfig.Supergroup };

        /// <param name="guest">For Featuring: the move that is alone. Otherwise null.</param>
        public static BuildConfig Of(IReadOnlyList<string> moveIds, out string guest)
        {
            guest = null;
            if (moveIds == null || moveIds.Count < 5) return BuildConfig.None;
            var counts = new Dictionary<string, int>();
            foreach (string id in moveIds)
            {
                if (string.IsNullOrEmpty(id)) return BuildConfig.None;
                string owner = MoveIds.BossOf(id) ?? "";
                counts.TryGetValue(owner, out int n);
                counts[owner] = n + 1;
            }
            int most = 0;
            foreach (int n in counts.Values) if (n > most) most = n;
            if (most == 4)
                foreach (string id in moveIds) if (counts[MoveIds.BossOf(id) ?? ""] == 1) guest = id;
            switch (most)
            {
                case 5: return BuildConfig.SoloAct;
                case 4: return BuildConfig.Featuring;
                case 3: return counts.Count == 2 ? BuildConfig.Duet : BuildConfig.PowerTrio;
                case 1: return BuildConfig.Supergroup;
                default: return BuildConfig.None;
            }
        }

        public static BuildConfig Of(IReadOnlyList<string> moveIds) => Of(moveIds, out _);

        public static string Name(BuildConfig config)
        {
            switch (config)
            {
                case BuildConfig.SoloAct: return "Solo Act";
                case BuildConfig.Featuring: return "Featuring";
                case BuildConfig.Duet: return "Duet";
                case BuildConfig.PowerTrio: return "Power Trio";
                case BuildConfig.Supergroup: return "Supergroup";
                default: return "Jam Session";
            }
        }

        /// <summary>Which moves it takes.</summary>
        public static string Needs(BuildConfig config)
        {
            switch (config)
            {
                case BuildConfig.SoloAct: return "Five moves of one style";
                case BuildConfig.Featuring: return "Four of one style, one guest";
                case BuildConfig.Duet: return "Three of one style, two of another";
                case BuildConfig.PowerTrio: return "Three of one style, two different guests";
                case BuildConfig.Supergroup: return "Five different styles";
                default: return "No set yet";
            }
        }

        public static string Reward(BuildConfig config)
        {
            switch (config)
            {
                case BuildConfig.SoloAct: return "Style bonus 20% stronger, 5% more damage";
                case BuildConfig.Featuring: return "The guest move deals 60% more damage";
                case BuildConfig.Duet: return "Move Tech 25% faster, run 10% faster";
                case BuildConfig.PowerTrio: return "6% attack speed on every step";
                case BuildConfig.Supergroup: return "10% more damage, Remix Meter fills 20% faster";
                default: return "";
            }
        }
    }
}

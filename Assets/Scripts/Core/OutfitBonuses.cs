using System;

namespace FunkyMonkey
{
    public sealed class OutfitBonus
    {
        /// <summary>One of OutfitIds.</summary>
        public string Outfit;
        /// <summary>What it does, in player words. The numbers are the same as in Stats.</summary>
        public string Bonus;
        public (BonusStat stat, int percent)[] Stats;
    }

    /// <summary>What each outfit gives. Outfits help with survival and movement, katanas with the attack. See Docs/Production/26. Numbers are provisional. Engine-free.</summary>
    public static class OutfitBonuses
    {
        public static readonly OutfitBonus[] All =
        {
            Of(OutfitIds.Classic, BonusStat.FlaskHeal, 10, "Flasks heal 10% more."),
            Of(OutfitIds.SaturdayNight, BonusStat.RemixGain, 10, "The Remix Meter fills 10% faster."),
            Of(OutfitIds.TourShirt, BonusStat.BossDamage, 10, "Take 10% less damage from bosses."),
            Of(OutfitIds.NeonRider, BonusStat.MoveSpeed, 8, "+8% movement speed."),
            Of(OutfitIds.FlannelDrifter, BonusStat.Poise, 30, "You are 30% harder to stagger."),
            Of(OutfitIds.MainStage, BonusStat.AirDamage, 10, "+10% damage in the air."),
            Of(OutfitIds.GoldenEra, BonusStat.Stagger, 15, "+15% stagger."),
            Of(OutfitIds.RiotGear, BonusStat.StageDamage, 20, "Take 20% less damage from the stage."),
            Of(OutfitIds.Nocturne, BonusStat.Lifesteal, 2, "Heals you for 2% of the damage you deal."),
            Of(OutfitIds.Headliner, BonusStat.TechRecharge, 15, "Your Move Tech comes back 15% faster."),
            Of(OutfitIds.Hitmaker, BonusStat.Damage, 5, "+5% damage with everything.")
        };

        private static OutfitBonus Of(string outfit, BonusStat stat, int percent, string bonus) => new OutfitBonus { Outfit = outfit, Bonus = bonus, Stats = new[] { (stat, percent) } };

        /// <returns>Null for an unknown outfit.</returns>
        public static OutfitBonus Find(string outfitId) => Array.Find(All, b => b.Outfit == outfitId);
    }
}

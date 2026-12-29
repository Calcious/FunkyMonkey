namespace FunkyMonkey
{
    /// <summary>Stable identifiers. These are written to saves: never rename a value, only add.</summary>
    public static class BossIds
    {
        // Values equal the existing scene names so old saves keep working.
        public const string SynthHawk = "Synth", BassPeacock = "Dub", McBamboo = "Rap", KurtCrowbain = "Grunge",
            EmoOwl = "Emo", PunkRat = "Punk", MetalGoat = "Metal", ElectroPopFlamingo = "Pop";

        public static readonly string[] Standard = { MetalGoat, ElectroPopFlamingo, BassPeacock, McBamboo, KurtCrowbain, SynthHawk, EmoOwl, PunkRat };
    }

    public static class MoveIds
    {
        public const string QuickDraw = "funky.quick_draw", Rake = "funky.rake", BananaBoogie = "funky.banana_boogie",
            FunkyCyclone = "funky.cyclone", Execution = "funky.execution";

        // What Funky learned from Metal Goat. The part before the dot says which boss a move came from.
        public const string HornRushRemix = "goat_remix.horn_rush", IronCleaveRemix = "goat_remix.iron_cleave", ForgeHammerRemix = "goat_remix.forge_hammer",
            SteelTempestRemix = "goat_remix.steel_tempest", ApocalypseRemix = "goat_remix.apocalypse";

        public static readonly string[] Starting = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution };
        public static readonly string[] All = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution, HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix };
        public static readonly string[] MetalGoat = { HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix };

        /// <summary>The boss a move or Move Tech was learned from, or null for Funky's own.</summary>
        public static string BossOf(string id)
        {
            if (id == null) return null;
            return id.StartsWith("goat_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.IronGuard ? BossIds.MetalGoat : null;
        }
    }

    public static class MoveTechIds
    {
        // "tech." prefix keeps Bass Drop / Spotlight Step distinct from the attacks of the same name.
        public const string Dodge = "tech.dodge", IronGuard = "tech.iron_guard";
    }

    /// <summary>Funky's clothes. They only change how he looks.</summary>
    public static class OutfitIds
    {
        public const string Classic = "classic", SaturdayNight = "saturday_night";
        public static readonly string[] All = { Classic, SaturdayNight };
    }

    public enum ComboSlot { Opener, Groove, Chorus, Solo, Closer }
}

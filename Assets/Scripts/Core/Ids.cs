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

        // What Funky learned from Synth Hawk.
        public const string LaserDrawRemix = "hawk_remix.laser_draw", NeonCrossRemix = "hawk_remix.neon_cross", AfterimageArrayRemix = "hawk_remix.afterimage_array",
            PrismSpiralRemix = "hawk_remix.prism_spiral", FinalTransmissionRemix = "hawk_remix.final_transmission";

        // What Funky learned from Kurt Crowbain.
        public const string RustCutRemix = "crow_remix.rust_cut", FeedbackRemix = "crow_remix.feedback", BrokenChordRemix = "crow_remix.broken_chord",
            MeltdownRemix = "crow_remix.meltdown", LastEncoreRemix = "crow_remix.last_encore";

        // What Funky learned from Bass Peacock.
        public const string BassDropRemix = "dub_remix.bass_drop", SubwooferSwingRemix = "dub_remix.subwoofer_swing", WubWubWaltzRemix = "dub_remix.wub_wub_waltz",
            ResonanceSpinRemix = "dub_remix.resonance_spin", EarthshakerRemix = "dub_remix.earthshaker";

        public static readonly string[] Starting = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution };
        public static readonly string[] All = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution, HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix,
            LaserDrawRemix, NeonCrossRemix, AfterimageArrayRemix, PrismSpiralRemix, FinalTransmissionRemix,
            RustCutRemix, FeedbackRemix, BrokenChordRemix, MeltdownRemix, LastEncoreRemix,
            BassDropRemix, SubwooferSwingRemix, WubWubWaltzRemix, ResonanceSpinRemix, EarthshakerRemix };
        public static readonly string[] MetalGoat = { HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix };

        public static readonly string[] SynthHawk = { LaserDrawRemix, NeonCrossRemix, AfterimageArrayRemix, PrismSpiralRemix, FinalTransmissionRemix };

        public static readonly string[] KurtCrowbain = { RustCutRemix, FeedbackRemix, BrokenChordRemix, MeltdownRemix, LastEncoreRemix };

        public static readonly string[] BassPeacock = { BassDropRemix, SubwooferSwingRemix, WubWubWaltzRemix, ResonanceSpinRemix, EarthshakerRemix };

        /// <summary>The boss a move or Move Tech was learned from, or null for Funky's own.</summary>
        public static string BossOf(string id)
        {
            if (id == null) return null;
            if (id.StartsWith("goat_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.IronGuard) return BossIds.MetalGoat;
            if (id.StartsWith("crow_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.ShoulderRush) return BossIds.KurtCrowbain;
            if (id.StartsWith("dub_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.BassLeap) return BossIds.BassPeacock;
            return id.StartsWith("hawk_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.PhaseShift ? BossIds.SynthHawk : null;
        }
    }

    public static class MoveTechIds
    {
        // "tech." prefix keeps Bass Drop / Spotlight Step distinct from the attacks of the same name.
        public const string Dodge = "tech.dodge", IronGuard = "tech.iron_guard", PhaseShift = "tech.phase_shift", ShoulderRush = "tech.shoulder_rush",
            BassLeap = "tech.bass_leap";   // shown to players as Bass Drop, like the move
    }

    public static class RelicIds
    {
        public const string Poison = "relic.poison", Regeneration = "relic.regeneration", Speed = "relic.speed",
            ExtraRefill = "relic.extra_refill", AttackArmor = "relic.attack_armor", AirPower = "relic.air_power", StaggerPower = "relic.stagger_power";
    }

    /// <summary>Funky's clothes. They only change how he looks.</summary>
    public static class OutfitIds
    {
        public const string Classic = "classic", SaturdayNight = "saturday_night", TourShirt = "tour_shirt", NeonRider = "neon_rider", FlannelDrifter = "flannel_drifter", MainStage = "main_stage";
        public static readonly string[] All = { Classic, SaturdayNight, TourShirt, NeonRider, FlannelDrifter, MainStage };

        /// <summary>The boss who has to be beaten to earn it, or null for clothes Funky already owns.</summary>
        public static string BossOf(string id) => id == TourShirt ? BossIds.MetalGoat : id == NeonRider ? BossIds.SynthHawk : id == FlannelDrifter ? BossIds.KurtCrowbain : id == MainStage ? BossIds.BassPeacock : null;
    }

    public enum ComboSlot { Opener, Groove, Chorus, Solo, Closer }
}

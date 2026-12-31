namespace FunkyMonkey
{
    /// <summary>Stable identifiers. These are written to saves: never rename a value, only add.</summary>
    public static class BossIds
    {
        // Values equal the existing scene names so old saves keep working.
        public const string SynthHawk = "Synth", BassPeacock = "Dub", McBamboo = "Rap", KurtCrowbain = "Grunge",
            EmoOwl = "Emo", PunkRat = "Punk", MetalGoat = "Metal", ElectroPopFlamingo = "Pop";

        /// <summary>The final boss. Not in Standard: he is nobody's rival, never grows and is not on the Venture board.</summary>
        public const string MainstreamMantis = "Main";

        public static readonly string[] Standard = { MetalGoat, ElectroPopFlamingo, BassPeacock, McBamboo, KurtCrowbain, SynthHawk, EmoOwl, PunkRat };

        /// <summary>Somebody who can be beaten, remembered and rewarded for: the eight, and the last one.</summary>
        public static bool IsBoss(string id) => id == MainstreamMantis || System.Array.IndexOf(Standard, id) >= 0;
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
        // What Funky learned from MC Bamboo. Freestyle is improvised: it plays as itself or as one of the other routines.
        public const string MicCheckRemix = "rap_remix.mic_check", FlowStateRemix = "rap_remix.flow_state", BarBreakerRemix = "rap_remix.bar_breaker",
            FreestyleRemix = "rap_remix.freestyle", FinalVerseRemix = "rap_remix.final_verse", FreestyleToprock = "rap_remix.freestyle_2", FreestyleAirflare = "rap_remix.freestyle_3";
        /// <summary>Moves that only exist as a variation of another one. They cannot be equipped and menus never list them.</summary>
        public static readonly string[] Routines = { FreestyleToprock, FreestyleAirflare };
        /// <summary>The move a player knows this one as.</summary>
        public static string Shown(string id) => id == FreestyleToprock || id == FreestyleAirflare ? FreestyleRemix : id;

        // What Funky learned from Punk Rat.
        public const string CheapShotRemix = "punk_remix.cheap_shot", GnawRemix = "punk_remix.gnaw", DumpsterDiveRemix = "punk_remix.dumpster_dive",
            StreetRiotRemix = "punk_remix.street_riot", AnarchyRemix = "punk_remix.anarchy";

        // What Funky learned from Emo Owl.
        public const string SilentWingRemix = "owl_remix.silent_wing", FallingFeatherRemix = "owl_remix.falling_feather", MoonlitLamentRemix = "owl_remix.moonlit_lament",
            MidnightWaltzRemix = "owl_remix.midnight_waltz", FinalGoodbyeRemix = "owl_remix.final_goodbye";

        // What Funky learned from Electro Pop Flamingo.
        public const string SpotlightStepRemix = "pop_remix.spotlight_step", FlashDanceRemix = "pop_remix.flash_dance", GlitterBurstRemix = "pop_remix.glitter_burst",
            StarSpinRemix = "pop_remix.star_spin", SupernovaFinaleRemix = "pop_remix.supernova_finale";

        // What Funky learned from Mainstream Mantis.
        public const string SignHereRemix = "mantis_remix.sign_here", FinePrintRemix = "mantis_remix.fine_print", LeafSwayRemix = "mantis_remix.leaf_sway",
            SwarmRemix = "mantis_remix.swarm", FinalCutRemix = "mantis_remix.final_cut";

        // Funky's true style: his own five, finished. He is the owner, but only the end of Mainstream Mantis brings them out.
        public const string TruePrefix = "funky.true.", TrueQuickDraw = "funky.true.quick_draw", TrueRake = "funky.true.rake", TrueBananaBoogie = "funky.true.banana_boogie",
            TrueCyclone = "funky.true.cyclone", TrueExecution = "funky.true.execution";

        public static readonly string[] All = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution, HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix,
            LaserDrawRemix, NeonCrossRemix, AfterimageArrayRemix, PrismSpiralRemix, FinalTransmissionRemix,
            RustCutRemix, FeedbackRemix, BrokenChordRemix, MeltdownRemix, LastEncoreRemix,
            BassDropRemix, SubwooferSwingRemix, WubWubWaltzRemix, ResonanceSpinRemix, EarthshakerRemix,
            MicCheckRemix, FlowStateRemix, BarBreakerRemix, FreestyleRemix, FinalVerseRemix,
            CheapShotRemix, GnawRemix, DumpsterDiveRemix, StreetRiotRemix, AnarchyRemix,
            SilentWingRemix, FallingFeatherRemix, MoonlitLamentRemix, MidnightWaltzRemix, FinalGoodbyeRemix,
            SpotlightStepRemix, FlashDanceRemix, GlitterBurstRemix, StarSpinRemix, SupernovaFinaleRemix,
            SignHereRemix, FinePrintRemix, LeafSwayRemix, SwarmRemix, FinalCutRemix,
            TrueQuickDraw, TrueRake, TrueBananaBoogie, TrueCyclone, TrueExecution };
        public static readonly string[] MetalGoat = { HornRushRemix, IronCleaveRemix, ForgeHammerRemix, SteelTempestRemix, ApocalypseRemix };

        public static readonly string[] SynthHawk = { LaserDrawRemix, NeonCrossRemix, AfterimageArrayRemix, PrismSpiralRemix, FinalTransmissionRemix };

        public static readonly string[] KurtCrowbain = { RustCutRemix, FeedbackRemix, BrokenChordRemix, MeltdownRemix, LastEncoreRemix };

        public static readonly string[] BassPeacock = { BassDropRemix, SubwooferSwingRemix, WubWubWaltzRemix, ResonanceSpinRemix, EarthshakerRemix };

        public static readonly string[] McBamboo = { MicCheckRemix, FlowStateRemix, BarBreakerRemix, FreestyleRemix, FinalVerseRemix };

        public static readonly string[] PunkRat = { CheapShotRemix, GnawRemix, DumpsterDiveRemix, StreetRiotRemix, AnarchyRemix };

        public static readonly string[] EmoOwl = { SilentWingRemix, FallingFeatherRemix, MoonlitLamentRemix, MidnightWaltzRemix, FinalGoodbyeRemix };

        public static readonly string[] Flamingo = { SpotlightStepRemix, FlashDanceRemix, GlitterBurstRemix, StarSpinRemix, SupernovaFinaleRemix };

        public static readonly string[] Mantis = { SignHereRemix, FinePrintRemix, LeafSwayRemix, SwarmRemix, FinalCutRemix };

        public static readonly string[] True = { TrueQuickDraw, TrueRake, TrueBananaBoogie, TrueCyclone, TrueExecution };
        /// <summary>Asks SetOf for the true style, which has no boss of its own to be named after.</summary>
        public const string TrueStyle = "true";
        public static bool IsTrue(string id) => id != null && id.StartsWith(TruePrefix, System.StringComparison.Ordinal);

        /// <summary>All five moves of one set in combo order: a boss id, TrueStyle, or null for the five Funky started with.</summary>
        public static string[] SetOf(string set) => set == null ? (string[])Starting.Clone() : set == TrueStyle ? (string[])True.Clone() : System.Array.FindAll(All, id => BossOf(id) == set);

        /// <summary>The boss who has to be beaten before Funky has it, or null for what he always had. The same as BossOf except for the true style.</summary>
        public static string UnlockedBy(string id) => IsTrue(id) ? BossIds.MainstreamMantis : BossOf(id);

        /// <summary>The boss a move or Move Tech was learned from, or null for Funky's own.</summary>
        public static string BossOf(string id)
        {
            if (id == null) return null;
            if (id.StartsWith("hand.", System.StringComparison.Ordinal)) return OffHands.Find(id)?.Boss;
            if (id.StartsWith("goat_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.IronGuard) return BossIds.MetalGoat;
            if (id.StartsWith("crow_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.ShoulderRush) return BossIds.KurtCrowbain;
            if (id.StartsWith("dub_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.BassLeap) return BossIds.BassPeacock;
            if (id.StartsWith("rap_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.Parry) return BossIds.McBamboo;
            if (id.StartsWith("punk_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.Scurry) return BossIds.PunkRat;
            if (id.StartsWith("owl_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.ShadowGlide) return BossIds.EmoOwl;
            if (id.StartsWith("pop_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.SpotlightStep) return BossIds.ElectroPopFlamingo;
            if (id.StartsWith("mantis_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.StandStill) return BossIds.MainstreamMantis;
            return id.StartsWith("hawk_remix.", System.StringComparison.Ordinal) || id == MoveTechIds.PhaseShift ? BossIds.SynthHawk : null;
        }
    }

    public static class MoveTechIds
    {
        // "tech." prefix keeps Bass Drop / Spotlight Step distinct from the attacks of the same name.
        public const string Dodge = "tech.dodge", IronGuard = "tech.iron_guard", PhaseShift = "tech.phase_shift", ShoulderRush = "tech.shoulder_rush",
            Parry = "tech.parry", Scurry = "tech.scurry", ShadowGlide = "tech.shadow_glide", SpotlightStep = "tech.spotlight_step", StandStill = "tech.stand_still", BassLeap = "tech.bass_leap";   // shown to players as Bass Drop, like the move
    }

    public static class RelicIds
    {
        public const string Poison = "relic.poison", Regeneration = "relic.regeneration", Speed = "relic.speed",
            ExtraRefill = "relic.extra_refill", AttackArmor = "relic.attack_armor", AirPower = "relic.air_power", StaggerPower = "relic.stagger_power",
            RemixPower = "relic.remix_power", RiskyRecovery = "relic.risky_recovery", SteadyFeet = "relic.steady_feet", Siphon = "relic.siphon", Royalties = "relic.royalties";
    }

    /// <summary>Funky's clothes. What each one gives is in OutfitBonuses.</summary>
    public static class OutfitIds
    {
        public const string Classic = "classic", SaturdayNight = "saturday_night", TourShirt = "tour_shirt", NeonRider = "neon_rider", FlannelDrifter = "flannel_drifter", MainStage = "main_stage", GoldenEra = "golden_era", RiotGear = "riot_gear", Nocturne = "nocturne", Headliner = "headliner", Hitmaker = "hitmaker";
        public static readonly string[] All = { Classic, SaturdayNight, TourShirt, NeonRider, FlannelDrifter, MainStage, GoldenEra, RiotGear, Nocturne, Headliner, Hitmaker };

        /// <summary>The boss who has to be beaten to earn it, or null for clothes Funky already owns.</summary>
        public static string BossOf(string id) => id == TourShirt ? BossIds.MetalGoat : id == NeonRider ? BossIds.SynthHawk : id == FlannelDrifter ? BossIds.KurtCrowbain : id == MainStage ? BossIds.BassPeacock : id == GoldenEra ? BossIds.McBamboo : id == RiotGear ? BossIds.PunkRat : id == Nocturne ? BossIds.EmoOwl : id == Headliner ? BossIds.ElectroPopFlamingo : id == Hitmaker ? BossIds.MainstreamMantis : null;
    }

    public enum ComboSlot { Opener, Groove, Chorus, Solo, Closer }
}

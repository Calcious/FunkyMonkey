using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum Trait
    {
        None,
        CountIn, Downbeat, TempoUp, Distortion, Crescendo, Call, OffBeat, Hush, Cue, Advance,            // Openers
        Harmony, HeavyGroove, Sequencer, FeedbackLoop, Launch, Rest, Sixteenths, Suspension, Strobe, TheCatch, // Grooves
        Refrain, Breakdown, Arpeggio, Dissonance, Sustain, Backbeat, Sample, MinorKey, Sparkle, Medley,       // Choruses
        Showboat, WallOfSound, KeyChange, Burnout, Resonance, Improvisation, Mosh, Rubato, CenterStage, HeavyRotation,   // Solos
        Resolution, PowerChord, SignalBoost, Encore, TheDrop, FullVerse, NothingToLose, FadeOut, BigFinish, ChartTopper // Closers
    }

    public sealed class MoveTrait
    {
        public readonly string MoveId, Name, Text;
        public readonly Trait Kind;
        public MoveTrait(string moveId, Trait kind, string name, string text) { MoveId = moveId; Kind = kind; Name = name; Text = text; }
    }

    /// <summary>
    /// The one attribute every combo move has besides its damage. Each kind belongs to one move; the true style keeps those of his first five. Texts are what the player reads, so they carry the
    /// numbers in ComboRules. See Docs/Production/14-remix-systems.md. Engine-free, so the interface tools can read it.
    /// </summary>
    public static class MoveTraits
    {
        public static readonly MoveTrait[] All =
        {
            new MoveTrait(MoveIds.QuickDraw, Trait.CountIn, "Count-In", "Every hit of your next move is a critical."),
            new MoveTrait(MoveIds.HornRushRemix, Trait.Downbeat, "Downbeat", "Every move of this combo staggers 25% more."),
            new MoveTrait(MoveIds.LaserDrawRemix, Trait.TempoUp, "Tempo Up", "+2 Tempo when you start this move."),
            new MoveTrait(MoveIds.RustCutRemix, Trait.Distortion, "Distortion", "Puts Discord on the boss when this move lands."),
            new MoveTrait(MoveIds.BassDropRemix, Trait.Crescendo, "Crescendo", "+1 Volume for every hit of this move that lands."),
            new MoveTrait(MoveIds.MicCheckRemix, Trait.Call, "Call", "Your Closer deals extra damage: as much as this move dealt."),
            new MoveTrait(MoveIds.CheapShotRemix, Trait.OffBeat, "Off-Beat", "+4 Volume if this move lands while the boss winds up or attacks."),
            new MoveTrait(MoveIds.SilentWingRemix, Trait.Hush, "Hush", "+3 Volume when this move lands."),

            new MoveTrait(MoveIds.SpotlightStepRemix, Trait.Cue, "Cue", "When this move lands, your Move Tech is ready 1 second sooner."),
            new MoveTrait(MoveIds.SignHereRemix, Trait.Advance, "Advance", "+2 Volume and +1 Tempo when this move lands."),
            new MoveTrait(MoveIds.TrueQuickDraw, Trait.CountIn, "Count-In", "Every hit of your next move is a critical."),
            new MoveTrait(MoveIds.Rake, Trait.Harmony, "Harmony", "+2 Volume when you start this move, or +5 if your Opener is one of Funky's own."),
            new MoveTrait(MoveIds.IronCleaveRemix, Trait.HeavyGroove, "Heavy Groove", "This move deals 50% more damage while the boss is not staggered."),
            new MoveTrait(MoveIds.NeonCrossRemix, Trait.Sequencer, "Sequencer", "+3 Tempo once three hits of this move have landed."),
            new MoveTrait(MoveIds.FeedbackRemix, Trait.FeedbackLoop, "Feedback Loop", "If the boss has Discord: triple stagger, and Discord starts over."),
            new MoveTrait(MoveIds.SubwooferSwingRemix, Trait.Launch, "Launch", "Your next move deals 40% more damage if you are in the air."),
            new MoveTrait(MoveIds.FlowStateRemix, Trait.Rest, "Rest", "+10 Volume if an attack passes over you during this move."),
            new MoveTrait(MoveIds.GnawRemix, Trait.Sixteenths, "Sixteenths", "Every hit of this move that lands adds 5% critical chance until the combo ends."),
            new MoveTrait(MoveIds.FallingFeatherRemix, Trait.Suspension, "Suspension", "When this move lands, your next move deals 35% more damage."),

            new MoveTrait(MoveIds.FlashDanceRemix, Trait.Strobe, "Strobe", "+1 Tempo for every hit of this move that lands."),
            new MoveTrait(MoveIds.FinePrintRemix, Trait.TheCatch, "The Catch", "If all three hits of this move land, your next move is a critical."),
            new MoveTrait(MoveIds.TrueRake, Trait.Harmony, "Harmony", "+2 Volume when you start this move, or +5 if your Opener is one of Funky's own."),
            new MoveTrait(MoveIds.BananaBoogie, Trait.Refrain, "Refrain", "30% chance that the combo jumps back to the Opener and keeps everything it built up."),
            new MoveTrait(MoveIds.ForgeHammerRemix, Trait.Breakdown, "Breakdown", "This move staggers twice as much once the stagger bar is half full."),
            new MoveTrait(MoveIds.AfterimageArrayRemix, Trait.Arpeggio, "Arpeggio", "This move deals double damage if you have 10% attack speed or more."),
            new MoveTrait(MoveIds.BrokenChordRemix, Trait.Dissonance, "Dissonance", "Puts Discord on the boss. 20% more damage for each other style earlier in the combo."),
            new MoveTrait(MoveIds.WubWubWaltzRemix, Trait.Sustain, "Sustain", "Volume adds three times as much damage to this move."),
            new MoveTrait(MoveIds.BarBreakerRemix, Trait.Backbeat, "Backbeat", "The Closer of this combo staggers 60% more."),
            new MoveTrait(MoveIds.DumpsterDiveRemix, Trait.Sample, "Sample", "The attribute of your Opener works a second time."),
            new MoveTrait(MoveIds.MoonlitLamentRemix, Trait.MinorKey, "Minor Key", "When this move lands: Discord on the boss, or +4 Volume if the boss already has it."),

            new MoveTrait(MoveIds.GlitterBurstRemix, Trait.Sparkle, "Sparkle", "+10% critical chance until the combo ends."),
            new MoveTrait(MoveIds.LeafSwayRemix, Trait.Medley, "Medley", "+3 Volume for every other style earlier in the combo."),
            new MoveTrait(MoveIds.TrueBananaBoogie, Trait.Refrain, "Refrain", "30% chance that the combo jumps back to the Opener and keeps everything it built up."),
            new MoveTrait(MoveIds.FunkyCyclone, Trait.Showboat, "Showboat", "This move deals 60% more damage if nothing has hit you for 6 seconds."),
            new MoveTrait(MoveIds.SteelTempestRemix, Trait.WallOfSound, "Wall of Sound", "Nothing interrupts this move, and attacks hurt you half as much during it."),
            new MoveTrait(MoveIds.PrismSpiralRemix, Trait.KeyChange, "Key Change", "+2 Volume for every point of Tempo you have."),
            new MoveTrait(MoveIds.MeltdownRemix, Trait.Burnout, "Burnout", "This move deals 80% more damage, but it costs you 5 health."),
            new MoveTrait(MoveIds.ResonanceSpinRemix, Trait.Resonance, "Resonance", "This move deals 4% more damage for every hit landed earlier in the combo."),
            new MoveTrait(MoveIds.FreestyleRemix, Trait.Improvisation, "Improvisation", "One of three at random: +5 Volume, +3 Tempo, or a critical Closer."),
            new MoveTrait(MoveIds.StreetRiotRemix, Trait.Mosh, "Mosh", "This move deals 70% more damage while you are below half health."),
            new MoveTrait(MoveIds.MidnightWaltzRemix, Trait.Rubato, "Rubato", "+2 Volume for every hit of this move that lands."),

            new MoveTrait(MoveIds.StarSpinRemix, Trait.CenterStage, "Center Stage", "This move deals 40% more damage during your Move Tech's recharge."),
            new MoveTrait(MoveIds.SwarmRemix, Trait.HeavyRotation, "Heavy Rotation", "Every hit of this move that lands makes the next one 5% stronger."),
            new MoveTrait(MoveIds.TrueCyclone, Trait.Showboat, "Showboat", "This move deals 60% more damage if nothing has hit you for 6 seconds."),
            new MoveTrait(MoveIds.Execution, Trait.Resolution, "Resolution", "This move deals double damage to a staggered boss."),
            new MoveTrait(MoveIds.ApocalypseRemix, Trait.PowerChord, "Power Chord", "If the boss has Discord: 60% more damage and stagger, and Discord is used up."),
            new MoveTrait(MoveIds.FinalTransmissionRemix, Trait.SignalBoost, "Signal Boost", "This move deals 1.5% more damage for every 1% attack speed you have, up to 60%."),
            new MoveTrait(MoveIds.LastEncoreRemix, Trait.Encore, "Encore", "Half of your Volume and Tempo carries over into the next combo."),
            new MoveTrait(MoveIds.EarthshakerRemix, Trait.TheDrop, "The Drop", "Every point of Volume adds another 4% damage to this move."),
            new MoveTrait(MoveIds.FinalVerseRemix, Trait.FullVerse, "Full Verse", "If all four moves before this one landed: 40% more damage, double stagger."),
            new MoveTrait(MoveIds.AnarchyRemix, Trait.NothingToLose, "Nothing to Lose", "This move deals 25% more damage for every flask you have used up."),
            new MoveTrait(MoveIds.FinalGoodbyeRemix, Trait.FadeOut, "Fade Out", "This move deals more damage the lower the boss's health is, up to 60%."),
            new MoveTrait(MoveIds.SupernovaFinaleRemix, Trait.BigFinish, "Big Finish", "This move deals 12% more damage for every point of Tempo."),
            new MoveTrait(MoveIds.FinalCutRemix, Trait.ChartTopper, "Chart Topper", "This move deals 50% more damage if you have 10 Volume or more."),
            new MoveTrait(MoveIds.TrueExecution, Trait.Resolution, "Resolution", "This move deals double damage to a staggered boss.")
        };

        private static readonly Dictionary<string, MoveTrait> ById = Index();
        private static Dictionary<string, MoveTrait> Index()
        {
            var all = new Dictionary<string, MoveTrait>();
            foreach (MoveTrait t in All) all.Add(t.MoveId, t);
            return all;
        }

        /// <summary>Null for an unknown move. Routines have the attribute of the move they belong to.</summary>
        public static MoveTrait Of(string moveId) => moveId != null && ById.TryGetValue(MoveIds.Shown(moveId), out MoveTrait t) ? t : null;
        public static Trait KindOf(string moveId) => Of(moveId)?.Kind ?? Trait.None;
    }

    /// <summary>Provisional numbers behind the attributes.</summary>
    public static class ComboRules
    {
        public const int MaxVolume = 15, MaxTempo = 6, MaxRefrains = 2;
        /// <summary>Extra damage and attack speed per point.</summary>
        public const float PerVolume = 0.03f, PerTempo = 0.03f;
        public const float DiscordSeconds = 6f, RefrainChance = 0.3f, ShowboatSeconds = 6f, BurnoutCost = 5f;
        public const int HushVolume = 3;
        public const float CueSeconds = 1f, SparkleChance = 10f, FinishPerTempo = 0.12f;
        public const int AdvanceVolume = 2, AdvanceTempo = 1, CatchHits = 3, MedleyVolume = 3, TopperVolume = 10;
        public const float RotationPerHit = 0.05f, TopperDamage = 0.5f;
    }
}

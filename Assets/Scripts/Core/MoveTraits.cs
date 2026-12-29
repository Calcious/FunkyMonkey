using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    public enum Trait
    {
        None,
        CountIn, Downbeat, TempoUp, Distortion, Crescendo, Call, OffBeat, Hush,            // Openers
        Harmony, HeavyGroove, Sequencer, FeedbackLoop, Launch, Rest, Sixteenths, Suspension, // Grooves
        Refrain, Breakdown, Arpeggio, Dissonance, Sustain, Backbeat, Sample, MinorKey,       // Choruses
        Showboat, WallOfSound, KeyChange, Burnout, Resonance, Improvisation, Mosh, Rubato,   // Solos
        Resolution, PowerChord, SignalBoost, Encore, TheDrop, FullVerse, NothingToLose, FadeOut // Closers
    }

    public sealed class MoveTrait
    {
        public readonly string MoveId, Name, Text;
        public readonly Trait Kind;
        public MoveTrait(string moveId, Trait kind, string name, string text) { MoveId = moveId; Kind = kind; Name = name; Text = text; }
    }

    /// <summary>
    /// The one attribute every combo move has besides its damage. Texts are what the player reads, so they carry the
    /// numbers in ComboRules. See Docs/Production/14-remix-systems.md. Engine-free, so the interface tools can read it.
    /// </summary>
    public static class MoveTraits
    {
        public static readonly MoveTrait[] All =
        {
            new MoveTrait(MoveIds.QuickDraw, Trait.CountIn, "Count-In", "Your next move is always a critical."),
            new MoveTrait(MoveIds.HornRushRemix, Trait.Downbeat, "Downbeat", "The whole combo staggers 25% more."),
            new MoveTrait(MoveIds.LaserDrawRemix, Trait.TempoUp, "Tempo Up", "+2 Tempo."),
            new MoveTrait(MoveIds.RustCutRemix, Trait.Distortion, "Distortion", "Puts Discord on the boss."),
            new MoveTrait(MoveIds.BassDropRemix, Trait.Crescendo, "Crescendo", "+1 Volume for every hit that lands."),
            new MoveTrait(MoveIds.MicCheckRemix, Trait.Call, "Call", "The Closer answers: it adds the damage this move dealt."),
            new MoveTrait(MoveIds.CheapShotRemix, Trait.OffBeat, "Off-Beat", "+4 Volume if it lands while the boss winds up or attacks."),
            new MoveTrait(MoveIds.SilentWingRemix, Trait.Hush, "Hush", "+4 Volume if it is the first hit after a second without attacking."),

            new MoveTrait(MoveIds.Rake, Trait.Harmony, "Harmony", "+2 Volume. +5 instead after an Opener of Funky's own."),
            new MoveTrait(MoveIds.IronCleaveRemix, Trait.HeavyGroove, "Heavy Groove", "50% more damage while the boss is not staggered."),
            new MoveTrait(MoveIds.NeonCrossRemix, Trait.Sequencer, "Sequencer", "+3 Tempo if all three cuts land."),
            new MoveTrait(MoveIds.FeedbackRemix, Trait.FeedbackLoop, "Feedback Loop", "Against Discord: triple stagger, and Discord starts over."),
            new MoveTrait(MoveIds.SubwooferSwingRemix, Trait.Launch, "Launch", "The next move deals 40% more damage in the air."),
            new MoveTrait(MoveIds.FlowStateRemix, Trait.Rest, "Rest", "Leaning back under a blow gives +10 Volume."),
            new MoveTrait(MoveIds.GnawRemix, Trait.Sixteenths, "Sixteenths", "Every hit that lands adds 5% critical chance to the rest of the combo."),
            new MoveTrait(MoveIds.FallingFeatherRemix, Trait.Suspension, "Suspension", "If it hits from the air, your next move deals 35% more damage."),

            new MoveTrait(MoveIds.BananaBoogie, Trait.Refrain, "Refrain", "30% chance to go back to the Opener and keep everything the combo built."),
            new MoveTrait(MoveIds.ForgeHammerRemix, Trait.Breakdown, "Breakdown", "Double stagger once the stagger bar is half full."),
            new MoveTrait(MoveIds.AfterimageArrayRemix, Trait.Arpeggio, "Arpeggio", "Double damage at 10% attack speed or more."),
            new MoveTrait(MoveIds.BrokenChordRemix, Trait.Dissonance, "Dissonance", "Puts Discord on the boss. 20% more damage for each other style before it."),
            new MoveTrait(MoveIds.WubWubWaltzRemix, Trait.Sustain, "Sustain", "Volume counts three times for this move."),
            new MoveTrait(MoveIds.BarBreakerRemix, Trait.Backbeat, "Backbeat", "The Closer staggers 60% more."),
            new MoveTrait(MoveIds.DumpsterDiveRemix, Trait.Sample, "Sample", "Plays the Opener's attribute a second time."),
            new MoveTrait(MoveIds.MoonlitLamentRemix, Trait.MinorKey, "Minor Key", "Puts Discord on the boss. +4 Volume instead if it is already there."),

            new MoveTrait(MoveIds.FunkyCyclone, Trait.Showboat, "Showboat", "60% more damage if nothing has hit you for 6 seconds."),
            new MoveTrait(MoveIds.SteelTempestRemix, Trait.WallOfSound, "Wall of Sound", "Nothing interrupts it, and blows hurt half as much."),
            new MoveTrait(MoveIds.PrismSpiralRemix, Trait.KeyChange, "Key Change", "+2 Volume for every point of Tempo."),
            new MoveTrait(MoveIds.MeltdownRemix, Trait.Burnout, "Burnout", "80% more damage, but it costs 5 health."),
            new MoveTrait(MoveIds.ResonanceSpinRemix, Trait.Resonance, "Resonance", "4% more damage for every hit landed earlier in the combo."),
            new MoveTrait(MoveIds.FreestyleRemix, Trait.Improvisation, "Improvisation", "One at random: +5 Volume, +3 Tempo, or a sure critical Closer."),
            new MoveTrait(MoveIds.StreetRiotRemix, Trait.Mosh, "Mosh", "70% more damage below half health."),
            new MoveTrait(MoveIds.MidnightWaltzRemix, Trait.Rubato, "Rubato", "+2 Volume for every hit that lands."),

            new MoveTrait(MoveIds.Execution, Trait.Resolution, "Resolution", "Double damage against a staggered boss."),
            new MoveTrait(MoveIds.ApocalypseRemix, Trait.PowerChord, "Power Chord", "Uses up Discord for 60% more damage and stagger."),
            new MoveTrait(MoveIds.FinalTransmissionRemix, Trait.SignalBoost, "Signal Boost", "1.5% more damage for every 1% of attack speed, up to 60%."),
            new MoveTrait(MoveIds.LastEncoreRemix, Trait.Encore, "Encore", "Half of your Volume and Tempo carries over into the next combo."),
            new MoveTrait(MoveIds.EarthshakerRemix, Trait.TheDrop, "The Drop", "Every point of Volume adds another 4% damage."),
            new MoveTrait(MoveIds.FinalVerseRemix, Trait.FullVerse, "Full Verse", "If every step before it landed: 40% more damage, double stagger."),
            new MoveTrait(MoveIds.AnarchyRemix, Trait.NothingToLose, "Nothing to Lose", "25% more damage for every flask that is gone."),
            new MoveTrait(MoveIds.FinalGoodbyeRemix, Trait.FadeOut, "Fade Out", "Up to 60% more damage the lower the boss's health is.")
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
        public const float DiscordSeconds = 6f, RefrainChance = 0.3f, ShowboatSeconds = 6f, BurnoutCost = 5f, PauseSeconds = 1f;

        public const string VolumeText = "Volume: each point adds 3% damage until the combo ends.";
        public const string TempoText = "Tempo: each point adds 3% attack speed until the combo ends.";
        public const string DiscordText = "Discord: marks the boss for 6 seconds. Some moves feed on it.";
    }
}

namespace FunkyMonkey
{
    /// <summary>
    /// What each boss teaches Funky, one move per combo slot plus a Move Tech, named after the design document.
    /// </summary>
    public static class RemixNames
    {
        public const string Unknown = "Unknown remix";

        private static readonly string[] MetalGoat = { "Horn Rush Remix", "Iron Cleave Remix", "Forge Hammer Remix", "Steel Tempest Remix", "Apocalypse Remix" };

        private static readonly string[] SynthHawk = { "Laser Draw Remix", "Neon Cross Remix", "Afterimage Array Remix", "Prism Spiral Remix", "Final Transmission Remix" };

        private static readonly string[] KurtCrowbain = { "Rust Cut Remix", "Feedback Remix", "Broken Chord Remix", "Meltdown Remix", "Last Encore Remix" };

        private static readonly string[] BassPeacock = { "Bass Drop Remix", "Subwoofer Swing Remix", "Wub Wub Waltz Remix", "Resonance Spin Remix", "Earthshaker Remix" };

        private static readonly string[] McBamboo = { "Mic Check Remix", "Flow State Remix", "Bar Breaker Remix", "Freestyle Remix", "Final Verse Remix" };

        private static readonly string[] PunkRat = { "Cheap Shot Remix", "Gnaw Remix", "Dumpster Dive Remix", "Street Riot Remix", "Anarchy Remix" };

        private static readonly string[] EmoOwl = { "Silent Wing Remix", "Falling Feather Remix", "Moonlit Lament Remix", "Midnight Waltz Remix", "Final Goodbye Remix" };

        private static readonly string[] Flamingo = { "Spotlight Step Remix", "Flash Dance Remix", "Glitter Burst Remix", "Star Spin Remix", "Supernova Finale Remix" };

        private static readonly string[] Mantis = { "Sign Here Remix", "Fine Print Remix", "Leaf Sway Remix", "Swarm Remix", "Final Cut Remix" };

        public static string Move(string bossId, ComboSlot slot) =>
            bossId == BossIds.MainstreamMantis ? Mantis[(int)slot] : bossId == BossIds.MetalGoat ? MetalGoat[(int)slot] : bossId == BossIds.SynthHawk ? SynthHawk[(int)slot] : bossId == BossIds.KurtCrowbain ? KurtCrowbain[(int)slot] : bossId == BossIds.BassPeacock ? BassPeacock[(int)slot] : bossId == BossIds.McBamboo ? McBamboo[(int)slot] : bossId == BossIds.PunkRat ? PunkRat[(int)slot] : bossId == BossIds.EmoOwl ? EmoOwl[(int)slot] : bossId == BossIds.ElectroPopFlamingo ? Flamingo[(int)slot] : Unknown;

        public static string Tech(string bossId)
        {
            switch (bossId)
            {
                case BossIds.SynthHawk: return "Phase Shift";
                case BossIds.BassPeacock: return "Bass Drop";
                case BossIds.McBamboo: return "Parry";
                case BossIds.KurtCrowbain: return "Shoulder Rush";
                case BossIds.EmoOwl: return "Shadow Glide";
                case BossIds.PunkRat: return "Scurry";
                case BossIds.MetalGoat: return "Iron Guard";
                case BossIds.ElectroPopFlamingo: return "Spotlight Step";
                case BossIds.MainstreamMantis: return "Stand Still";
                default: return "Unknown technique";
            }
        }
    }
}

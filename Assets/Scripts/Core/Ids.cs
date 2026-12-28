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

        public static readonly string[] Starting = { QuickDraw, Rake, BananaBoogie, FunkyCyclone, Execution };
    }

    public static class MoveTechIds
    {
        // "tech." prefix keeps Bass Drop / Spotlight Step distinct from the attacks of the same name.
        public const string Dodge = "tech.dodge", IronGuard = "tech.iron_guard";
    }

    public enum ComboSlot { Opener, Groove, Chorus, Solo, Closer }
}

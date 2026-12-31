namespace FunkyMonkey
{
    /// <summary>The rests in the music of the Remix Attacks: what still sounds dies away in so many seconds. Tools/SoundForge compiles this file too, so it mixes the shows as the game does.</summary>
    public static class ShowRests
    {
        public const float Finisher = 0.05f, AfterTheShow = 1.6f;
        /// <summary>The rest of a blow that the end of an act had cut off: the blow of the pictures, at this share of its loudness and gone after so many seconds. Together about a third of the finisher.</summary>
        public const float AftershockGain = 0.5f, AftershockSeconds = 0.9f;

        /// <summary>Negative when the moment lets everything ring on.</summary>
        public static float Before(string cue)
        {
            switch (cue)
            {
                case "hawk.sheath": return 0.12f;
                case "crow.snap": return 0.03f;
                case "dub.silence": return 0.03f;
                case "funky.hush": return 0.03f;
                case "rap.freeze": return 0.04f;
                case "punk.whistle": return 0.1f;
                case "owl.fall": return 0.3f;
                case "pop.hold": return 0.15f;
                default: return -1f;
            }
        }
    }
}

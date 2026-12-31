using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>One line of the credits. Color as 0xRRGGBB, Advance in pixels to the next line.</summary>
    public readonly struct CreditLine
    {
        public readonly string Text, Boss;
        public readonly int Color, Advance;
        public readonly bool Big;
        /// <param name="boss">Whose line it is, so that the light can find him. Null for nobody's.</param>
        public CreditLine(string text, int color, bool big, int advance, string boss = null) { Text = text; Color = color; Big = big; Advance = advance; Boss = boss; }
    }

    /// <summary>The words of the credits, for the title screen and for the concert at the end. Engine-free, so UiForge can check that they fit.</summary>
    public static class CreditsText
    {
        private const int Magenta = 0xF0227A, Gold = 0xF2B134, Cream = 0xF3E3C3, Dim = 0x8FA09A;

        public static readonly CreditLine[] Makers =
        {
            new CreditLine("Funky Monkey", Magenta, true, 28), new CreditLine("Stylish Samurai", Gold, true, 60),
            new CreditLine("Created and developed by", Dim, false, 18), new CreditLine("Ausgrave Royalty", Cream, true, 60),
            new CreditLine("Made with AI, directed by a human", Gold, false, 24),
            new CreditLine("Code and art: Claude", Cream, false, 18), new CreditLine("Music: Suno and Claude", Cream, false, 18), new CreditLine("Katana art: Retro Diffusion", Cream, false, 42),
            new CreditLine("Made with Unity", Dim, false, 60)
        };

        public static readonly CreditLine[] Thanks = { new CreditLine("Thank you for playing", Gold, true, 24), new CreditLine("Stay funky.", Cream, false, 0) };

        /// <summary>What everybody plays tonight, in the order in which they come on.</summary>
        private static readonly (string boss, string plays)[] Parts =
        {
            (BossIds.MetalGoat, "Battle axe"), (BossIds.SynthHawk, "Keytar"), (BossIds.PunkRat, "Noise"), (BossIds.McBamboo, "Microphone"),
            (BossIds.KurtCrowbain, "Guitar, slightly rusty"), (BossIds.ElectroPopFlamingo, "Choreography"), (BossIds.EmoOwl, "Dramatic pauses"), (BossIds.BassPeacock, "Fans and bass")
        };

        /// <summary>Everything that rolls over the concert: the makers, the band, and what is on their records.</summary>
        public static List<CreditLine> Concert()
        {
            var lines = new List<CreditLine>(Makers) { new CreditLine("The Band", Gold, true, 40), new CreditLine("Funky", Magenta, true, 24, BossCatalog.FunkyId), new CreditLine("Lead blade", Cream, false, 42, BossCatalog.FunkyId) };
            foreach (var (boss, plays) in Parts)
            {
                BossCard card = BossCatalog.Find(boss);
                lines.Add(new CreditLine(card.Name, card.Color, true, 24, boss));
                lines.Add(new CreditLine(plays, Cream, false, 42, boss));
            }
            lines.Add(new CreditLine("Not on the guest list", Dim, false, 18));
            lines.Add(new CreditLine(BossCatalog.Mantis.Name, BossCatalog.Mantis.Color, true, 64));
            lines.Add(new CreditLine("The Records", Gold, true, 40));
            foreach (var (boss, _) in Parts)
            {
                BossCard card = BossCatalog.Find(boss);
                lines.Add(new CreditLine(card.Name, card.Color, true, 26, boss));
                Track[] songs = TrackCatalog.Of(boss);
                for (int i = 0; i < songs.Length; i++) lines.Add(new CreditLine(songs[i].Name, Cream, false, i == songs.Length - 1 ? 34 : 15, boss));
            }
            return lines;
        }
    }
}

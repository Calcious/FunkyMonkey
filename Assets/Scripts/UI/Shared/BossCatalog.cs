using System;

namespace FunkyMonkey.UI
{
    /// <summary>Display facts for one grid cell. Text comes from the design document; it holds no gameplay data.</summary>
    public sealed class BossCard
    {
        public readonly string Id, Name, ShortName, Genre, LeisureArea, Arena, Blurb, Icon;
        public readonly int Color; // 0xRRGGBB
        /// <summary>Lamps on the boss bar.</summary>
        public readonly int Acts;

        public BossCard(string id, string name, string shortName, string genre, string leisure, string arena, string blurb, string icon, int color, int acts = 5)
        {
            Acts = acts;
            Id = id; Name = name; ShortName = shortName; Genre = genre; LeisureArea = leisure; Arena = arena; Blurb = blurb; Icon = icon; Color = color;
        }
    }

    public static class BossCatalog
    {
        public const string ShrineId = "Hub", FunkyId = "funky";

        public static readonly BossCard Shrine = new BossCard(ShrineId, "Funky Shrine", "Funky Shrine", "1970s funk", "Funky Shrine", "Funky Shrine",
            "Home. Tune your combo, check your progress and catch your breath.", "icon_shrine", 0xF0227A);

        /// <summary>The final boss. Not on the board: his door is in the Shrine.</summary>
        public static readonly BossCard Mantis = new BossCard(BossIds.MainstreamMantis, "Mainstream Mantis", "Mantis", "Everybody's, polished", "Mainstream Tower, Lobby", "The Corner Office",
            "The Hitmaker. He owns every sound, and yours is his biggest hit.", "icon_main", 0xFFC83D, 7);

        public static readonly BossCard[] Bosses =
        {
            new BossCard(BossIds.MetalGoat, "Metal Goat", "Metal Goat", "1980s-90s heavy metal", "Infernal Green Room", "Hell Stage",
                "An unstoppable titan. Heavy, deliberate, crushing.", "icon_metal", 0xFF7A1A),
            new BossCard(BossIds.ElectroPopFlamingo, "Electro Pop Flamingo", "Pop Flamingo", "2000s-10s electro pop", "Prism Lounge", "Hologlam Studio",
                "Glamorous and theatrical. Every step is choreography.", "icon_pop", 0xFF9AC8),
            new BossCard(BossIds.BassPeacock, "Bass Peacock", "Bass Peacock", "2010s EDM and dubstep", "Featherlight Festival", "Bassdrop Pavilion",
                "A vain showman. Perfect stillness, then the drop.", "icon_dub", 0x3FA9F5),
            new BossCard(BossIds.McBamboo, "MC Bamboo", "MC Bamboo", "1990s-2000s boom-bap", "Boom-Bap Back Alley", "Graffiti Dojo",
                "Calm, confident and always improvising.", "icon_rap", 0x8CCB3F),
            new BossCard(BossIds.KurtCrowbain, "Kurt Crowbain", "Kurt Crowbain", "1990s grunge", "Echo Nest", "Rust Haven",
                "Melancholy and slow, until it all comes out at once.", "icon_grunge", 0xC98A4B),
            new BossCard(BossIds.SynthHawk, "Synth Hawk", "Synth Hawk", "1980s synthwave", "Skyline Solo", "Neon Skyrise",
                "Precise and geometric. Strikes from above like a laser.", "icon_synth", 0x9B6CFF),
            new BossCard(BossIds.EmoOwl, "Emo Owl", "Emo Owl", "2000s emotional rock", "Midnight Attic", "Crimson Nocturne",
                "Graceful and haunting. Watch the blade, not the clock.", "icon_emo", 0xE8688A),
            new BossCard(BossIds.PunkRat, "Punk Rat", "Punk Rat", "1970s-80s punk", "Junkyard Sanctuary", "Riot Ruins",
                "Scrappy, frantic and not above a dirty trick.", "icon_punk", 0x2EF58A)
        };

        /// <summary>The 3x3 board in reading order with the Shrine in the centre.</summary>
        public static BossCard Cell(int index) => index == 4 ? Shrine : Bosses[index < 4 ? index : index - 1];

        public static BossCard Find(string id) => id == ShrineId ? Shrine : id == BossIds.MainstreamMantis ? Mantis : Array.Find(Bosses, b => b.Id == id);

        public static BossCard FindByName(string displayName) => string.Equals(Mantis.Name, displayName, StringComparison.OrdinalIgnoreCase) ? Mantis : Array.Find(Bosses, b => string.Equals(b.Name, displayName, StringComparison.OrdinalIgnoreCase));
    }
}

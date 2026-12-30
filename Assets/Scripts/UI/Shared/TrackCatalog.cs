using System;

namespace FunkyMonkey.UI
{
    /// <summary>One song on a boss's record.</summary>
    public readonly struct Track
    {
        public readonly string Id, Name;
        public Track(string id, string name) { Id = id; Name = name; }
    }

    /// <summary>What is on each boss's record, in the order of the fight. Named after places and moves. Engine-free, so UiForge can check that the names fit.</summary>
    public static class TrackCatalog
    {
        private static readonly Track[] None = Array.Empty<Track>();

        private static readonly Track[] MetalGoat =
        {
            new Track("music.metal.lounge", "Infernal Green Room"), new Track("music.metal.duel", "Hell Stage"), new Track("music.metal.chase", "Backstage Hallway"),
            new Track("music.metal.concert", "Hell Stage Live"), new Track("music.metal.inferno", "Arena in Flames")
        };

        private static readonly Track[] SynthHawk =
        {
            new Track("music.synth.lounge", "Skyline Solo"), new Track("music.synth.duel", "Neon Skyrise"), new Track("music.synth.grid", "Neon Grid"),
            new Track("music.synth.lift", "Express Elevator"), new Track("music.synth.spire", "The Spire Show"), new Track("music.synth.overload", "Signal Overload")
        };

        private static readonly Track[] KurtCrowbain =
        {
            new Track("music.grunge.lounge", "Echo Nest"), new Track("music.grunge.duel", "Rust Haven"), new Track("music.grunge.chorus", "Bleeding Chorus"),
            new Track("music.grunge.undertow", "The Undertow"), new Track("music.grunge.dock", "The Quiet Crowd"), new Track("music.grunge.encore", "Last Encore")
        };

        private static readonly Track[] BassPeacock =
        {
            new Track("music.dub.lounge", "Featherlight Festival"), new Track("music.dub.duel", "Bassdrop Pavilion"), new Track("music.dub.display", "Wub Display"),
            new Track("music.dub.mirrors", "Hall of Mirrors"), new Track("music.dub.festival", "The Festival"), new Track("music.dub.headline", "The Headliner")
        };

        private static readonly Track[] McBamboo =
        {
            new Track("music.rap.lounge", "Boom-Bap Back Alley"), new Track("music.rap.duel", "Graffiti Dojo"), new Track("music.rap.cypher", "The Cypher"),
            new Track("music.rap.express", "The Night Express"), new Track("music.rap.ring", "The Ring"), new Track("music.rap.verse", "Final Verse")
        };

        private static readonly Track[] PunkRat =
        {
            new Track("music.punk.lounge", "Junkyard Sanctuary"), new Track("music.punk.duel", "Riot Ruins"), new Track("music.punk.bins", "Dumpster Dive"),
            new Track("music.punk.sewer", "Underground Pits"), new Track("music.punk.pit", "The Pit"), new Track("music.punk.riot", "Riot")
        };

        private static readonly Track[] EmoOwl =
        {
            new Track("music.owl.lounge", "Midnight Attic"), new Track("music.owl.duel", "Crimson Nocturne"), new Track("music.owl.belfry", "The Belfry"), new Track("music.owl.bridge", "The Falling Bridge"),
            new Track("music.owl.nave", "The Silent Nave"), new Track("music.owl.spire", "The Moonlit Spire"), new Track("music.owl.eclipse", "Eclipse")
        };

        private static readonly Track[] Flamingo =
        {
            new Track("music.pop.lounge", "Prism Lounge"), new Track("music.pop.duel", "Hologlam Studio"), new Track("music.pop.floor", "The Dance Floor"),
            new Track("music.pop.prism", "Hall of Holograms"), new Track("music.pop.sky", "Sky Stage"), new Track("music.pop.encore", "Encore")
        };

        private static readonly Track[] Mantis =
        {
            new Track("music.main.lounge", "Mainstream Tower Lobby"), new Track("music.main.meeting", "The Meeting"), new Track("music.main.hits_a", "Greatest Hits, Side A"),
            new Track("music.main.plant", "The Pressing Plant"), new Track("music.main.hits_b", "Greatest Hits, Side B"), new Track("music.main.cover", "Cover Version"),
            new Track("music.main.chart", "Number One"), new Track("music.main.finale", "Off the Record"), new Track("music.main.credits", "Credits")
        };

        // The Shrine's own song needs no entry: it is what plays when the needle is lifted.
        private static readonly Track[] Funky = { new Track("music.title", "Stylish Samurai"), new Track("music.select", "The Venture"), new Track("music.tutorial", "Stylish for Beginners"), new Track("music.tutorial.duel", "Showtime in the Rehearsal Room") };

        /// <summary>Empty while a boss has no music yet.</summary>
        public static Track[] Of(string bossId) =>
            bossId == BossIds.MetalGoat ? MetalGoat : bossId == BossIds.SynthHawk ? SynthHawk : bossId == BossIds.KurtCrowbain ? KurtCrowbain
            : bossId == BossIds.BassPeacock ? BassPeacock : bossId == BossIds.McBamboo ? McBamboo : bossId == BossIds.PunkRat ? PunkRat : bossId == BossIds.EmoOwl ? EmoOwl : bossId == BossIds.ElectroPopFlamingo ? Flamingo : bossId == BossIds.MainstreamMantis ? Mantis : bossId == BossCatalog.ShrineId ? Funky : None;

        /// <summary>The name of a song, or null when it is on nobody's record, such as the Shrine's own.</summary>
        public static string NameOf(string trackId)
        {
            foreach (Track t in Funky) if (t.Id == trackId) return t.Name;
            foreach (Track t in Mantis) if (t.Id == trackId) return t.Name;
            foreach (string boss in BossIds.Standard) foreach (Track t in Of(boss)) if (t.Id == trackId) return t.Name;
            return null;
        }
    }
}

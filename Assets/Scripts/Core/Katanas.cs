using System;

namespace FunkyMonkey
{
    /// <summary>Stable identifiers, written to saves: never rename a value, only add.</summary>
    public static class KatanaIds
    {
        public const string Funky = "katana.funky", Goat = "katana.goat", Hawk = "katana.hawk", Crow = "katana.crow", Dub = "katana.dub",
            Rap = "katana.rap", Punk = "katana.punk", Owl = "katana.owl", Pop = "katana.pop", Mantis = "katana.mantis";
    }

    /// <summary>A sword Funky can wear. It never changes moves, reach, hitboxes or timing, except for attack speed.</summary>
    public sealed class Katana
    {
        /// <summary>Stable id, written to saves.</summary>
        public string Id;
        /// <summary>The boss it was won from, or null for Funky's own.</summary>
        public string Boss;
        public string Name;
        /// <summary>One sentence for the rack.</summary>
        public string Story;
        /// <summary>What it does, in player words. The numbers are the same as in Stats.</summary>
        public string Bonus;
        /// <summary>Names its pictures: funky, goat, hawk, crow, dub, rap, punk, owl, pop or mantis.</summary>
        public string Art;
        public (BonusStat stat, int percent)[] Stats;
    }

    /// <summary>One katana of his own and one per beaten boss. See Docs/Production/26. Numbers are provisional. Engine-free.</summary>
    public static class Katanas
    {
        /// <summary>In the order of the rack.</summary>
        public static readonly Katana[] All =
        {
            new Katana { Id = KatanaIds.Funky, Art = "funky", Name = "Soul Cutter", Stats = new[] { (BonusStat.CriticalChance, 8) },
                Bonus = "+8% critical chance.", Story = "Folded a thousand times in the light of the first machine ever switched on, and once more for the groove." },
            new Katana { Id = KatanaIds.Goat, Boss = BossIds.MetalGoat, Art = "goat", Name = "Hellforged", Stats = new[] { (BonusStat.Stagger, 30) },
                Bonus = "+30% stagger.", Story = "Forged between two encores in the oldest fire there is, and it still has not cooled down." },
            new Katana { Id = KatanaIds.Hawk, Boss = BossIds.SynthHawk, Art = "hawk", Name = "Laser Edge", Stats = new[] { (BonusStat.StepSpeed, 10) },
                Bonus = "+10% attack speed on every step.", Story = "A master of the high towers bent one sunset into an edge and has been measuring it ever since." },
            new Katana { Id = KatanaIds.Crow, Boss = BossIds.KurtCrowbain, Art = "crow", Name = "Rusted Hymn", Stats = new[] { (BonusStat.Echo, 10) },
                Bonus = "+10% chance to echo.", Story = "The master in the rain country let it rust on purpose, because the current runs best through a scar." },
            new Katana { Id = KatanaIds.Dub, Boss = BossIds.BassPeacock, Art = "dub", Name = "Thousand Eyes", Stats = new[] { (BonusStat.Showtime, 3) },
                Bonus = "Showtime: +3% damage for every second without being hit, up to 5 seconds.", Story = "Steel feathers folded around a single low note, and every eye on the blade still looks for its maker." },
            new Katana { Id = KatanaIds.Rap, Boss = BossIds.McBamboo, Art = "rap", Name = "Golden Verse", Stats = new[] { (BonusStat.RemixGain, 25) },
                Bonus = "The Remix Meter fills 25% faster.", Story = "Grown, not forged: one bamboo stalk, one thread of gold and forty winters of waiting for the right line." },
            new Katana { Id = KatanaIds.Punk, Boss = BossIds.PunkRat, Art = "punk", Name = "Safety Pin", Stats = new[] { (BonusStat.Underdog, 30) },
                Bonus = "Underdog: up to +30% damage, the lower your health is.", Story = "The master had no forge, no steel and no permission, so the junkyard became all three." },
            new Katana { Id = KatanaIds.Owl, Boss = BossIds.EmoOwl, Art = "owl", Name = "Last Quill", Stats = new[] { (BonusStat.LastWords, 40) },
                Bonus = "Your Closer deals 40% more damage.", Story = "Written by candlelight in a current older than the moon, and it only ever writes endings." },
            new Katana { Id = KatanaIds.Pop, Boss = BossIds.ElectroPopFlamingo, Art = "pop", Name = "Prism Diva", Stats = new[] { (BonusStat.Spotlight, 20) },
                Bonus = "Spotlight: +20% damage for 4 seconds after a Move Tech.", Story = "Ten thousand mirrors were melted down for it, and the brightest one became the tip." },
            new Katana { Id = KatanaIds.Mantis, Boss = BossIds.MainstreamMantis, Art = "mantis", Name = "Platinum Edition", Stats = new[] { (BonusStat.Stillness, 25) },
                Bonus = "Stillness: after 1 second without attacking, your next combo deals 25% more damage.", Story = "The finest masters of every region worked on it, and he signed it to himself." }
        };

        /// <returns>Null for an unknown id.</returns>
        public static Katana Find(string id) => Array.Find(All, k => k.Id == id);
        /// <summary>The katana won from a boss. Null for no boss: Funky's own belongs to nobody else.</summary>
        public static Katana OfBoss(string bossId) => Array.Find(All, k => k.Boss != null && k.Boss == bossId);
        /// <summary>The boss who has to be beaten for it, or null for Funky's own and for unknown ids.</summary>
        public static string BossOf(string id) => Find(id)?.Boss;
    }
}

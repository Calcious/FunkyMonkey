using System;

namespace FunkyMonkey
{
    public sealed class RemixAttack
    {
        /// <summary>Stable id, written to saves.</summary>
        public string Id;
        public string Boss, Name, Text, Extra;
        /// <summary>Folder of its pictures and part of its sound names.</summary>
        public string Art, Voice;
        public string Icon => "remix_" + Art;
    }

    /// <summary>One cinematic attack per beaten boss. See Docs/Production/14-remix-systems.md. Numbers are provisional. Engine-free.</summary>
    public static class RemixAttacks
    {
        public const float Damage = 180f, Stagger = 40f, LastWordStagger = 100f;
        public const float MeterMax = 100f, DamagePerPoint = 6f, LostPerDamage = 0.6f;
        public const float BurnDamage = 40f, BurnSeconds = 5f, ScreamShare = 0.25f, ScreamDelay = 2f, DriveSeconds = 6f, DriveSpeed = 0.15f, GarbageDay = 0.5f;
        public const int GuestListVolume = 10;
        /// <summary>Dear Diary gives back this share of the health lost in the last seconds.</summary>
        public const float DiaryShare = 0.5f, DiarySeconds = 8f;

        public const string HellOfASolo = "special.goat", MidnightConvertible = "special.hawk", Unplugged = "special.crow",
            GuestList = "special.dub", LastWord = "special.rap", GarbageDayId = "special.punk", DearDiary = "special.owl";

        public static readonly RemixAttack[] All =
        {
            new RemixAttack { Id = HellOfASolo, Boss = BossIds.MetalGoat, Art = "goat", Voice = "goat", Name = "Hell of a Solo",
                Text = "A wall of amps, one foot on the monitor, and a single note that melts the place.", Extra = "The boss keeps burning for 5 seconds." },
            new RemixAttack { Id = MidnightConvertible, Boss = BossIds.SynthHawk, Art = "hawk", Voice = "hawk", Name = "Midnight Convertible",
                Text = "He drives past, elbow out, and does not even look. The cut arrives later.", Extra = "15% attack speed for 6 seconds, and your Move Tech is ready." },
            new RemixAttack { Id = Unplugged, Boss = BossIds.KurtCrowbain, Art = "crow", Voice = "crow", Name = "Unplugged",
                Text = "One stool, one bulb, a very large cardigan. He plucks softly. Then he looks up.", Extra = "It echoes 2 seconds later and leaves Discord." },
            new RemixAttack { Id = GuestList, Boss = BossIds.BassPeacock, Art = "dub", Voice = "dub", Name = "Guest List",
                Text = "Ten thousand lights and total silence. One finger. One button.", Extra = "Your next combo starts with 10 Volume." },
            new RemixAttack { Id = LastWord, Boss = BossIds.McBamboo, Art = "rap", Voice = "rap", Name = "Last Word",
                Text = "He takes the mic, thinks it over, shakes his head and lets go of it.", Extra = "Far more stagger than any other." },
            new RemixAttack { Id = GarbageDayId, Boss = BossIds.PunkRat, Art = "punk", Voice = "punk", Name = "Garbage Day",
                Text = "A burning dumpster, a steep street, and Funky waving from the top of it.", Extra = "Up to 50% more damage the lower your health is." },
            new RemixAttack { Id = DearDiary, Boss = BossIds.EmoOwl, Art = "owl", Voice = "owl", Name = "Dear Diary",
                Text = "Rain on the window. He writes one line, closes the book, and the feathers fall.", Extra = "Heals half of the health you lost in the last 8 seconds." }
        };

        public static RemixAttack Find(string id) => Array.Find(All, a => a.Id == id);
        public static RemixAttack OfBoss(string bossId) => Array.Find(All, a => a.Boss == bossId);
    }
}

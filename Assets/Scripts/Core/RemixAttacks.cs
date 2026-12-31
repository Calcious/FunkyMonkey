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
        /// <summary>Its icon is named after whoever taught it, which is also whose voice it has.</summary>
        public string Icon => "remix_" + Voice;
        /// <summary>Known from the start; the others belong to a boss.</summary>
        public bool IsOwn => Boss == null;
    }

    /// <summary>One cinematic attack of his own and one per beaten boss. See Docs/Production/14-remix-systems.md. Numbers are provisional. Engine-free.</summary>
    public static class RemixAttacks
    {
        public const float Damage = 450f, Stagger = 40f, LastWordStagger = 100f;
        public const float MeterMax = 100f, DamagePerPoint = 6f, LostPerDamage = 0.6f;
        /// <summary>What the end of an act cuts off is taken in the next act with health: at most this share of it, so many seconds after he can be hurt.</summary>
        public const float CarryLimit = 0.5f, CarryDelay = 0.6f;
        public const float BurnDamage = 100f, BurnSeconds = 5f, ScreamShare = 0.25f, ScreamDelay = 2f, DriveSeconds = 6f, DriveSpeed = 0.15f, GarbageDay = 0.5f;
        public const int GuestListVolume = 10;
        /// <summary>Dear Diary gives back this share of the health lost in the last seconds.</summary>
        public const float DiaryShare = 0.5f, DiarySeconds = 8f;
        /// <summary>Dear Diary lets feathers loose: they fly this far, hang there and then go for the boss one after another.</summary>
        public const int Feathers = 6;
        public const float FeatherDamage = 16f, FeatherReach = 3f, FeatherHang = 0.9f, FeatherEvery = 0.18f;

        /// <summary>Funky's own. Funky Explosion: this much more critical chance in percent, for so many seconds.</summary>
        public const string FunkyExplosion = "special.funky";
        public const int ExplosionCritical = 20;
        public const float ExplosionSeconds = 6f;
        public const string HellOfASolo = "special.goat", MidnightConvertible = "special.hawk", Unplugged = "special.crow",
            GuestList = "special.dub", LastWord = "special.rap", GarbageDayId = "special.punk", DearDiary = "special.owl", CostumeChange = "special.pop", GreatestHits = "special.mantis";
        /// <summary>Costume Change: this much more damage, for so many seconds.</summary>
        public const float CostumeDamage = 0.2f, CostumeSeconds = 8f;
        /// <summary>Greatest Hits: one more beat from each of the eight, one after another.</summary>
        public const float HitDamage = 18f, HitDelay = 0.35f, HitEvery = 0.22f;

        public static readonly RemixAttack[] All =
        {
            new RemixAttack { Id = HellOfASolo, Boss = BossIds.MetalGoat, Art = "goat", Voice = "goat", Name = "Hell of a Solo",
                Text = "A wall of amps, one foot on the monitor, and a single note that melts the place.", Extra = "The boss burns for 5 seconds." },
            new RemixAttack { Id = MidnightConvertible, Boss = BossIds.SynthHawk, Art = "hawk", Voice = "hawk", Name = "Midnight Convertible",
                Text = "He drives past, elbow out, and does not even look. The cut arrives later.", Extra = "15% attack speed for 6 seconds, and your Move Tech is ready at once." },
            new RemixAttack { Id = Unplugged, Boss = BossIds.KurtCrowbain, Art = "crow", Voice = "crow", Name = "Unplugged",
                Text = "One stool, one bulb, a very large cardigan. He plucks softly. Then he looks up.", Extra = "Leaves Discord. An echo strikes 2 seconds later for a quarter of the damage." },
            new RemixAttack { Id = GuestList, Boss = BossIds.BassPeacock, Art = "dub", Voice = "dub", Name = "Guest List",
                Text = "Ten thousand lights and total silence. One finger. One button.", Extra = "Your next combo starts with 10 Volume." },
            new RemixAttack { Id = LastWord, Boss = BossIds.McBamboo, Art = "rap", Voice = "rap", Name = "Last Word",
                Text = "He takes the mic, thinks it over, shakes his head and lets go of it.", Extra = "Staggers far more than any other Remix Attack." },
            new RemixAttack { Id = GarbageDayId, Boss = BossIds.PunkRat, Art = "punk", Voice = "punk", Name = "Garbage Day",
                Text = "A burning dumpster, a steep street, and Funky waving from the top of it.", Extra = "Deals more damage the lower your health is, up to 50%." },
            new RemixAttack { Id = DearDiary, Boss = BossIds.EmoOwl, Art = "owl", Voice = "owl", Name = "Dear Diary",
                Text = "Rain on the window. He writes one line, closes the book, and the feathers fall.", Extra = "Six feathers seek the boss. You get back half of the health you lost in the last 8 seconds." },
            new RemixAttack { Id = CostumeChange, Boss = BossIds.ElectroPopFlamingo, Art = "pop", Voice = "pop", Name = "Costume Change",
                Text = "Five spotlights, five outfits in five beats, and one pose.", Extra = "Your moves and throws deal 20% more damage for 8 seconds." },
            new RemixAttack { Id = GreatestHits, Boss = BossIds.MainstreamMantis, Art = "main", Voice = "mantis", Name = "Greatest Hits",
                Text = "Eight rivals, eight beats, one encore. Nobody asked for the rights.", Extra = "Eight more beats follow, one in the style of each rival." },
            // His own comes last here, so that nothing that counts through the others moves. Menus show it first.
            new RemixAttack { Id = FunkyExplosion, Art = "funky", Voice = "funky", Name = "Funky Explosion",
                Text = "One finger up, one beat of silence. Then everything he has, all at once.", Extra = "20% more critical chance for 6 seconds." }
        };

        public static RemixAttack Find(string id) => Array.Find(All, a => a.Id == id);
        public static RemixAttack OfBoss(string bossId) => Array.Find(All, a => a.Boss != null && a.Boss == bossId);
    }
}

using System;

namespace FunkyMonkey
{
    /// <summary>How an off-hand travels.</summary>
    public enum OffHandKind { Straight, Lob, Bounce, Sticky, Hover, Return, Bomb, Hang, Fan, Ricochet }

    /// <summary>Something small Funky throws with the other hand.</summary>
    public sealed class OffHand
    {
        /// <summary>Stable id, written to saves.</summary>
        public string Id;
        /// <summary>The boss it was learned from, or null for Funky's own.</summary>
        public string Boss;
        public string Name, Text;
        /// <summary>Part of its icon, picture and sound names.</summary>
        public string Art;
        public OffHandKind Kind;
        public int Charges = 1, MovesPerCharge = 2;
        /// <summary>LateDamage is what a second effect deals: the pick when it goes off.</summary>
        public float Damage, LateDamage, Stagger, Speed = 20f, Size = 0.6f;
        public string Icon => "hand_" + Art;
    }

    /// <summary>One off-hand of his own and one per beaten boss. See Docs/Production/17. Numbers are provisional. Engine-free.</summary>
    public static class OffHands
    {
        public const string Kunai = "hand.kunai", Cowbell = "hand.cowbell", LaserDisc = "hand.laser_disc", GuitarPick = "hand.guitar_pick",
            MirrorBall = "hand.mirror_ball", Dubplate = "hand.dubplate", CherryBomb = "hand.cherry_bomb", RavenQuill = "hand.raven_quill", GlowSticks = "hand.glow_sticks", GoldRecord = "hand.gold_record";
        public const float SecondsBetween = 0.22f, MeterShare = 0.5f, PickDelay = 1.5f, HoverSeconds = 3f, BombFuse = 0.8f, HangDistance = 5f, HangSeconds = 0.9f;
        /// <summary>The Gold Record: how long and how fast it flies off after a hit before it turns back.</summary>
        public const float RicochetSeconds = 0.3f, RicochetTurn = 14f;
        public const int Pulses = 4, Bounces = 2, FanCount = 3, Encores = 2;
        /// <summary>How far apart things thrown together fly; 1 is the angle of a slanted throw.</summary>
        public const float FanSpread = 0.3f;

        public static readonly OffHand[] All =
        {
            new OffHand { Id = Kunai, Art = "kunai", Kind = OffHandKind.Straight, Name = "Kunai", Charges = 3, MovesPerCharge = 2, Damage = 7f, Stagger = 2f, Speed = 24f, Size = 0.5f,
                Text = "Straight, fast and sharp. Funky never leaves home without three." },
            new OffHand { Id = Cowbell, Boss = BossIds.MetalGoat, Art = "cowbell", Kind = OffHandKind.Lob, Name = "More Cowbell", Charges = 2, MovesPerCharge = 3, Damage = 6f, Stagger = 16f, Speed = 11f, Size = 0.8f,
                Text = "Heavy, loud and thrown in a high arc. Little damage, a lot of stagger." },
            new OffHand { Id = LaserDisc, Boss = BossIds.SynthHawk, Art = "laser_disc", Kind = OffHandKind.Bounce, Name = "Laser Disc", Charges = 2, MovesPerCharge = 3, Damage = 7f, Stagger = 2f, Speed = 19f, Size = 0.7f,
                Text = "Bounces off walls twice and can hit the boss again on every pass." },
            new OffHand { Id = GuitarPick, Boss = BossIds.KurtCrowbain, Art = "guitar_pick", Kind = OffHandKind.Sticky, Name = "Lost Pick", Charges = 3, MovesPerCharge = 3, Damage = 4f, LateDamage = 9f, Stagger = 2f, Speed = 22f, Size = 0.5f,
                Text = "Sticks to the boss and goes off a moment later for even more damage." },
            new OffHand { Id = MirrorBall, Boss = BossIds.BassPeacock, Art = "mirror_ball", Kind = OffHandKind.Hover, Name = "Mirror Ball", Charges = 1, MovesPerCharge = 5, Damage = 5f, Stagger = 3f, Speed = 14f, Size = 4.4f,
                Text = "Hangs in the air for a while and pulses on the beat. Keep the boss under it." },
            new OffHand { Id = Dubplate, Boss = BossIds.McBamboo, Art = "dubplate", Kind = OffHandKind.Return, Name = "Dubplate", Charges = 1, MovesPerCharge = 4, Damage = 5f, Stagger = 3f, Speed = 17f, Size = 0.8f,
                Text = "Flies out and comes back, cutting both ways. Catch it to throw again sooner." },
            new OffHand { Id = CherryBomb, Boss = BossIds.PunkRat, Art = "cherry_bomb", Kind = OffHandKind.Bomb, Name = "Cherry Bomb", Charges = 2, MovesPerCharge = 4, Damage = 16f, Stagger = 6f, Speed = 9f, Size = 3.4f,
                Text = "Lob it, let it fizz, and be somewhere else. The biggest bang in his sleeve." },
            new OffHand { Id = RavenQuill, Boss = BossIds.EmoOwl, Art = "raven_quill", Kind = OffHandKind.Hang, Name = "Raven Quill", Charges = 3, MovesPerCharge = 3, Damage = 9f, Stagger = 2f, Speed = 22f, Size = 0.6f,
                Text = "Stops in the air, thinks it over, then flies at the boss, wherever that is." },
            new OffHand { Id = GlowSticks, Boss = BossIds.ElectroPopFlamingo, Art = "glow_sticks", Kind = OffHandKind.Fan, Name = "Glow Sticks", Charges = 2, MovesPerCharge = 3, Damage = 4f, Stagger = 2f, Speed = 20f, Size = 0.5f,
                Text = "Three sticks in one throw, spread like a fan. Up close, all three hit." },
            new OffHand { Id = GoldRecord, Boss = BossIds.MainstreamMantis, Art = "gold_record", Kind = OffHandKind.Ricochet, Name = "Gold Record", Charges = 1, MovesPerCharge = 4, Damage = 6f, Stagger = 2f, Speed = 21f, Size = 0.8f,
                Text = "Bounces off the boss, turns around and hits again. It charts three times." }
        };

        public static OffHand Find(string id) => Array.Find(All, h => h.Id == id);
        public static OffHand OfBoss(string bossId) => Array.Find(All, h => h.Boss != null && h.Boss == bossId);
    }
}

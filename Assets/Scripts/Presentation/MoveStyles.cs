using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How moves learned from one boss look, so players can tell at a glance whose move it is.</summary>
    public sealed class MoveStyle
    {
        /// <summary>The boss emblem that flashes behind Funky, and the star on a landed hit.</summary>
        /// <summary>Quick hits closer together than this share one big burst.</summary>
        public float StarGap;
        public string Mark, HitStar;
        /// <summary>Rim around Funky, and the second colour of a struck boss's flash.</summary>
        public Color Rim, AfterFlash;
    }

    public static class MoveStyles
    {
        private static readonly MoveStyle MetalGoat = new MoveStyle
        {
            Mark = Vfx.MarkMetalGoat, HitStar = Vfx.HitMetal, Rim = Palette.Ember, AfterFlash = Palette.Lava
        };

        private static readonly MoveStyle SynthHawk = new MoveStyle
        {
            Mark = Vfx.MarkSynthHawk, HitStar = Vfx.HitNeon, Rim = Palette.NeonCyan, AfterFlash = Palette.NeonPink
        };

        private static readonly MoveStyle KurtCrowbain = new MoveStyle
        {
            Mark = Vfx.MarkKurtCrowbain, HitStar = Vfx.HitGrunge, StarGap = 0.3f, Rim = Palette.Straw, AfterFlash = Palette.Rust
        };

        private static readonly MoveStyle BassPeacock = new MoveStyle
        {
            Mark = Vfx.MarkBassPeacock, HitStar = Vfx.HitDub, StarGap = 0.3f, Rim = Palette.Aqua, AfterFlash = Palette.Ultraviolet
        };

        private static readonly MoveStyle McBamboo = new MoveStyle
        {
            Mark = Vfx.MarkMcBamboo, HitStar = Vfx.HitRap, StarGap = 0.24f, Rim = Palette.Gold, AfterFlash = Palette.Lime
        };

        private static readonly MoveStyle PunkRat = new MoveStyle
        {
            Mark = Vfx.MarkPunkRat, HitStar = Vfx.HitPunk, StarGap = 0.2f, Rim = Palette.Toxic, AfterFlash = Palette.RiotPurple
        };

        private static readonly MoveStyle EmoOwl = new MoveStyle
        {
            Mark = Vfx.MarkEmoOwl, HitStar = Vfx.HitOwl, StarGap = 0.2f, Rim = OwlColors.Violet, AfterFlash = OwlColors.Violet
        };

        private static readonly MoveStyle ElectroPopFlamingo = new MoveStyle
        {
            Mark = Vfx.MarkFlamingo, HitStar = Vfx.HitPop, StarGap = 0.2f, Rim = PopColors.Pink, AfterFlash = PopColors.Hot
        };

        private static readonly MoveStyle MainstreamMantis = new MoveStyle
        {
            Mark = Vfx.MarkMantis, HitStar = Vfx.SwarmCut, StarGap = 0.12f, Rim = Palette.Lime, AfterFlash = Palette.Gold
        };

        /// <summary>Funky's own moves at their best: his gold and his magenta.</summary>
        private static readonly MoveStyle True = new MoveStyle
        {
            Mark = Vfx.MarkFunky, HitStar = Vfx.TrueHit, StarGap = 0.1f, Rim = Palette.Gold, AfterFlash = Palette.Magenta
        };

        /// <returns>Null for Funky's own moves, which need no rim or borrowed star.</returns>
        public static MoveStyle For(string moveOrTechId)
        {
            return MoveIds.IsTrue(moveOrTechId) ? True : OfBoss(MoveIds.BossOf(moveOrTechId));
        }

        /// <summary>Null for nobody.</summary>
        public static MoveStyle OfBoss(string boss)
        {
            return boss == BossIds.MetalGoat ? MetalGoat : boss == BossIds.SynthHawk ? SynthHawk : boss == BossIds.KurtCrowbain ? KurtCrowbain : boss == BossIds.BassPeacock ? BassPeacock : boss == BossIds.McBamboo ? McBamboo : boss == BossIds.PunkRat ? PunkRat : boss == BossIds.EmoOwl ? EmoOwl : boss == BossIds.ElectroPopFlamingo ? ElectroPopFlamingo : boss == BossIds.MainstreamMantis ? MainstreamMantis : null;
        }

        /// <summary>The large emblem for any move: the boss it came from, or Funky's own.</summary>
        public static string MarkOf(string moveOrTechId) => For(moveOrTechId)?.Mark ?? Vfx.MarkFunky;
    }
}

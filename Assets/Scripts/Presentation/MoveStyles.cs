using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>How moves learned from one boss look, so players can tell at a glance whose move it is.</summary>
    public sealed class MoveStyle
    {
        /// <summary>The boss emblem that flashes behind Funky, and the star on a landed hit.</summary>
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

        /// <returns>Null for Funky's own moves, which need no rim or borrowed star.</returns>
        public static MoveStyle For(string moveOrTechId) => MoveIds.BossOf(moveOrTechId) == BossIds.MetalGoat ? MetalGoat : null;

        /// <summary>The large emblem for any move: the boss it came from, or Funky's own.</summary>
        public static string MarkOf(string moveOrTechId) => For(moveOrTechId)?.Mark ?? Vfx.MarkFunky;
    }
}

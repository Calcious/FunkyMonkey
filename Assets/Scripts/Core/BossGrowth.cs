using System;

namespace FunkyMonkey
{
    /// <summary>Bosses get better as their rivals fall. The player is told that they do, never how. Provisional. Engine-free.</summary>
    public static class BossGrowth
    {
        public const float HealthPerRival = 0.04f;
        public const int Twist = 1, Ability = 2, Passive = 3;
        private static readonly int[] Steps = { 2, 4, 6 };

        /// <param name="rivals">Other bosses already beaten.</param>
        public static int Level(int rivals)
        {
            int level = 0;
            foreach (int step in Steps) if (rivals >= step) level++;
            return level;
        }

        public static float HealthTimes(int rivals, float perRival = HealthPerRival) => 1f + perRival * Math.Max(0, rivals);
    }
}

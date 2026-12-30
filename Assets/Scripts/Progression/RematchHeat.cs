using System;

namespace FunkyMonkey
{
    /// <summary>
    /// How much a boss has practiced for a rematch, chosen at the cabinet in the Shrine. It counts for that rematch and
    /// its retries and is forgotten everywhere else. Saved progress never hears of it. Engine-free.
    /// </summary>
    public static class RematchHeat
    {
        public static readonly string[] Names = { "Unrehearsed", "Rehearsed", "On Tour", "Headlining" };
        /// <summary>The number of beaten rivals each step stands for. The steps at which a boss grows; the last is the boss somebody leaves for the very end.</summary>
        private static readonly int[] Steps = { 0, 2, 4, 7 };
        public static int Count => Steps.Length;

        private static string boss;
        private static int step;

        /// <summary>The name of a saved step, which counts from 1. Empty for fights from before it was written down.</summary>
        public static string NameOf(int savedStep) => savedStep > 0 && savedStep <= Names.Length ? Names[savedStep - 1] : "";

        public static int RivalsAt(int atStep) => Steps[Math.Max(0, Math.Min(Steps.Length - 1, atStep))];

        /// <summary>The step at or below what the boss would be now.</summary>
        public static int Nearest(int rivals) => BossGrowth.Level(rivals);

        public static void Choose(string bossId, int atStep) { boss = bossId; step = atStep; }
        public static void Forget() => boss = null;

        /// <summary>The chosen number of rivals, or the real one when nothing was chosen for this boss. Mainstream Mantis never grows, whatever was chosen.</summary>
        public static int Rivals(string bossId, int real) => bossId == BossIds.MainstreamMantis ? 0 : boss != null && boss == bossId ? RivalsAt(step) : real;

        /// <summary>A scene is about to load. Only the boss it was chosen for keeps the choice; boss scenes are named after their boss.</summary>
        public static void Entering(string sceneName) { if (sceneName != boss) Forget(); }
    }
}

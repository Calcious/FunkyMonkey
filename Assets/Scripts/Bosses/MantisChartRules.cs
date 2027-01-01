using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// The chart of act 6 without Unity state. A layout says for each of the eight columns, from left to right, which number stands
    /// there; the number alone decides the height. All numbers are provisional.
    /// </summary>
    public static class MantisChartRules
    {
        public const int Columns = 8;
        public const float First = 2.5f, Width = 3f, Top = 5.6f, StepPerRank = 0.75f;
        /// <summary>The highest step a layout may ask for. His normal jump goes a good bit higher.</summary>
        public const float SafeReach = 2.3f;
        /// <summary>The highest step after a surge. That takes the second jump, which goes a good bit higher again.</summary>
        public const float SurgeReach = 3.8f;
        private static readonly List<int[]>[] surges = new List<int[]>[Columns];

        /// <summary>One for each place number one can have. Never a plain staircase: every way up has a valley or a big step in it.</summary>
        public static readonly int[][] Layouts =
        {
            new[] { 1, 3, 2, 4, 7, 6, 8, 5 },
            new[] { 2, 1, 4, 3, 5, 7, 8, 6 },
            new[] { 2, 4, 1, 3, 6, 8, 5, 7 },
            new[] { 6, 7, 4, 1, 3, 2, 5, 8 },
            new[] { 8, 5, 2, 3, 1, 4, 7, 6 },
            new[] { 7, 5, 8, 6, 3, 1, 4, 2 },
            new[] { 6, 8, 7, 5, 3, 4, 1, 2 },
            new[] { 5, 8, 6, 7, 4, 2, 3, 1 }
        };

        public static float HeightOf(int rank) => Top - StepPerRank * (rank - 1);
        public static float CenterOf(int column) => First + Width * column;
        public static int ColumnAt(float x) => Mathf.Clamp(Mathf.FloorToInt((x - First) / Width + 0.5f), 0, Columns - 1);
        public static int Leader(int[] ranks) => Array.IndexOf(ranks, 1);

        /// <summary>From every bar, over its neighbors and towards number one, no step is higher than this.</summary>
        public static bool Climbable(int[] ranks, float reach)
        {
            int goal = Leader(ranks);
            for (int from = 0; from < Columns; from++)
                for (int at = from; at != goal; at += Math.Sign(goal - at))
                    if (HeightOf(ranks[at + Math.Sign(goal - at)]) - HeightOf(ranks[at]) > reach + 0.001f) return false;
            return true;
        }

        /// <summary>Every layout with number one on this bar that leaves a way up for two jumps.</summary>
        public static List<int[]> Surges(int leader)
        {
            if (surges[leader] != null) return surges[leader];
            var found = new List<int[]>();
            var ranks = new int[Columns];
            ranks[leader] = 1;
            void Fill(int column, int used)
            {
                if (column == Columns) { if (Climbable(ranks, SurgeReach)) found.Add((int[])ranks.Clone()); return; }
                if (column == leader) { Fill(column + 1, used); return; }
                for (int rank = 2; rank <= Columns; rank++)
                {
                    if ((used & 1 << rank) != 0) continue;
                    ranks[column] = rank;
                    Fill(column + 1, used | 1 << rank);
                }
            }
            Fill(0, 0);
            return surges[leader] = found;
        }

        /// <summary>The next layout while he stays where he is: high bars drop, low ones shoot up, the one below Funky above all.</summary>
        public static int[] Surge(System.Random rng, int[] ranks, int funky)
        {
            List<int[]> all = Surges(Leader(ranks));
            int[] best = null;
            int most = -1;
            for (int i = 0; i < 24; i++)
            {
                int[] l = all[rng.Next(all.Count)];
                int score = 3 * Math.Abs(l[funky] - ranks[funky]);
                for (int c = 0; c < Columns; c++) score += Math.Abs(l[c] - ranks[c]);
                if (score > most) { most = score; best = l; }
            }
            return (int[])best.Clone();
        }

        /// <summary>A layout with number one far from Funky, and not where it was.</summary>
        public static int[] Pick(System.Random rng, int funky, int last)
        {
            for (int far = 4; far > 0; far--)
            {
                List<int[]> fit = new List<int[]>();
                foreach (int[] l in Layouts) if (Leader(l) != last && Mathf.Abs(Leader(l) - funky) >= far) fit.Add(l);
                if (fit.Count > 0) return (int[])fit[rng.Next(fit.Count)].Clone();
            }
            return (int[])Layouts[0].Clone();
        }

        /// <summary>The numbers for these heights, highest first. The same height is settled by where the bars are going.</summary>
        public static void Rank(float[] heights, int[] goal, int[] ranks)
        {
            for (int i = 0; i < Columns; i++)
            {
                ranks[i] = 1;
                for (int k = 0; k < Columns; k++)
                    if (k != i && (heights[k] > heights[i] + 0.0001f || Mathf.Abs(heights[k] - heights[i]) <= 0.0001f && goal[k] < goal[i])) ranks[i]++;
            }
        }

        /// <summary>How high the feet get with a held jump, counted in physics steps like the player does.</summary>
        public static float JumpHeight(float velocity, float gravity, float dt)
        {
            float height = 0f;
            for (float v = velocity - gravity * dt; v > 0f; v -= gravity * dt) height += v * dt;
            return height;
        }
    }
}

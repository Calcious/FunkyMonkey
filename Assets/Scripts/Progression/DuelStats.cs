using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>Order matters: a higher value is a better grade. None is a lost fight.</summary>
    public enum DuelGrade { None, C, B, A, S }

    /// <summary>What is counted during one fight.</summary>
    [Serializable]
    public struct DuelStats
    {
        public float seconds;
        public int hitsTaken, flasksUsed, flasksRegained;
        [Tooltip("Dodges that made an attack miss.")] public int perfectDodges;
        [Tooltip("Closers that hit the boss.")] public int closers;
        [Tooltip("Times the boss was staggered.")] public int staggers;
        [Tooltip("Hits on the boss while off the ground.")] public int airHits;
        [Tooltip("Hits on the boss while he was staggered.")] public int staggeredHits;
        [Tooltip("Remix Attacks that hit the boss.")] public int remixes;
        [Tooltip("Times Funky lost his balance.")] public int timesStaggered;
        [Tooltip("The act the fight ended in.")] public int act;
    }

    /// <summary>Totals over every fight, for relic challenges. Part of the save file.</summary>
    [Serializable]
    public class ChallengeCounts
    {
        public int perfectDodges, flasksRegained, closers, flasksDrunk, staggers, airHits, staggeredHits, remixes, timesStaggered;

        public void Add(in DuelStats fight)
        {
            perfectDodges += fight.perfectDodges;
            flasksRegained += fight.flasksRegained;
            closers += fight.closers;
            flasksDrunk += fight.flasksUsed;
            staggers += fight.staggers;
            airHits += fight.airHits;
            staggeredHits += fight.staggeredHits;
            remixes += fight.remixes;
            timesStaggered += fight.timesStaggered;
        }

        public int Of(RelicChallenge challenge)
        {
            switch (challenge)
            {
                case RelicChallenge.PerfectDodges: return perfectDodges;
                case RelicChallenge.FlasksRegained: return flasksRegained;
                case RelicChallenge.FlasksDrunk: return flasksDrunk;
                case RelicChallenge.Staggers: return staggers;
                case RelicChallenge.AirHits: return airHits;
                case RelicChallenge.StaggeredHits: return staggeredHits;
                case RelicChallenge.RemixAttacks: return remixes;
                case RelicChallenge.TimesStaggered: return timesStaggered;
                default: return closers;
            }
        }

        public void Sanitize()
        {
            perfectDodges = Mathf.Max(0, perfectDodges);
            flasksRegained = Mathf.Max(0, flasksRegained);
            closers = Mathf.Max(0, closers);
            flasksDrunk = Mathf.Max(0, flasksDrunk);
            staggers = Mathf.Max(0, staggers);
            airHits = Mathf.Max(0, airHits);
            staggeredHits = Mathf.Max(0, staggeredHits);
            remixes = Mathf.Max(0, remixes);
            timesStaggered = Mathf.Max(0, timesStaggered);
        }
    }

    /// <summary>One finished fight.</summary>
    [Serializable]
    public class DuelRun
    {
        public DuelStats stats;
        public DuelGrade grade;
        public int score;
        public bool Won => grade != DuelGrade.None;
    }

    /// <summary>Everything remembered about fights with one boss. Part of the save file.</summary>
    [Serializable]
    public class DuelRecord
    {
        public const int RecentLimit = 5;

        public string bossId;
        public int wins, losses;
        public DuelRun best;                    // highest score, then fastest; grade None when never won
        public float fastestSeconds;            // 0 when never won
        public List<DuelRun> recent = new List<DuelRun>();   // newest first

        public bool HasWin => best != null && best.Won;
        public int Fights => wins + losses;

        /// <returns>True when this run is the new best.</returns>
        public bool Add(DuelRun run)
        {
            recent.Insert(0, run);
            if (recent.Count > RecentLimit) recent.RemoveRange(RecentLimit, recent.Count - RecentLimit);
            if (!run.Won) { losses++; return false; }
            wins++;
            if (fastestSeconds <= 0f || run.stats.seconds < fastestSeconds) fastestSeconds = run.stats.seconds;
            if (HasWin && (run.score < best.score || run.score == best.score && run.stats.seconds >= best.stats.seconds)) return false;
            best = run;
            return true;
        }

        public void Sanitize()
        {
            wins = Mathf.Max(0, wins);
            losses = Mathf.Max(0, losses);
            recent = recent ?? new List<DuelRun>();
            recent.RemoveAll(r => r == null);
            if (recent.Count > RecentLimit) recent.RemoveRange(RecentLimit, recent.Count - RecentLimit);
            if (float.IsNaN(fastestSeconds) || fastestSeconds < 0f) fastestSeconds = 0f;
        }
    }

    /// <summary>What the end screen shows about the fight that just ended.</summary>
    public sealed class DuelResult
    {
        public DuelRun Run;
        /// <summary>The best run before this fight. Null when there was none.</summary>
        public DuelRun PreviousBest;
        public bool NewBest, NewFastest;
        /// <summary>Relics whose challenge this fight completed.</summary>
        public List<string> NewRelics = new List<string>();
    }

    /// <summary>
    /// Turns a win into a grade. Starts at 100 points: every hit, every flask and every bit of time over the
    /// boss's target costs some. All numbers are provisional.
    /// </summary>
    public static class DuelGrading
    {
        public const int PerHit = 3, PerFlask = 6, SecondsPerPoint = 5, MaxTimePenalty = 25;
        public const int ForS = 90, ForA = 75, ForB = 55;

        public static int Score(DuelStats s, float targetSeconds)
        {
            int late = Mathf.Clamp(Mathf.CeilToInt((s.seconds - targetSeconds) / SecondsPerPoint), 0, MaxTimePenalty);
            return Mathf.Max(0, 100 - s.hitsTaken * PerHit - s.flasksUsed * PerFlask - late);
        }

        public static DuelGrade Grade(int score) => score >= ForS ? DuelGrade.S : score >= ForA ? DuelGrade.A : score >= ForB ? DuelGrade.B : DuelGrade.C;

        /// <summary>4:23</summary>
        public static string Clock(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return s / 60 + ":" + (s % 60).ToString("00");
        }
    }
}

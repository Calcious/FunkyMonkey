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
        [Tooltip("Health the boss really lost.")] public float damageDealt;
        [Tooltip("The act the fight ended in.")] public int act;
    }

    /// <summary>Totals over every fight, for relic challenges. Part of the save file.</summary>
    [Serializable]
    public class ChallengeCounts
    {
        public int perfectDodges, flasksRegained, closers, flasksDrunk, staggers, airHits, staggeredHits, remixes, timesStaggered;
        public int damageDealt;   // missing in saves from before 0.13, so it starts at zero there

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
            damageDealt = (int)Mathf.Clamp(damageDealt + Mathf.Max(0f, fight.damageDealt), 0f, MostDamage);
        }

        private const float MostDamage = 1e9f;   // far from the end of an int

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
                case RelicChallenge.DamageDealt: return damageDealt;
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
            damageDealt = Mathf.Max(0, damageDealt);
        }
    }

    /// <summary>One finished fight.</summary>
    [Serializable]
    public class DuelRun
    {
        public DuelStats stats;
        public DuelGrade grade;
        public int score;
        /// <summary>How far the boss had grown, counted from 1. 0 for fights from before it was written down.</summary>
        public int step;
        public bool Won => grade != DuelGrade.None;
    }

    /// <summary>The best of the wins against a boss at one step of his growth, so an easy rematch never replaces a hard one.</summary>
    [Serializable]
    public class StepRecord
    {
        public int step;
        public DuelRun best;
        public float fastestSeconds;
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
        public List<StepRecord> steps = new List<StepRecord>();

        public bool HasWin => best != null && best.Won;
        public int Fights => wins + losses;

        /// <returns>Null when he was never beaten at this step. Steps count from 1.</returns>
        public StepRecord At(int step) => steps.Find(s => s.step == step);

        /// <returns>True when this run is the new best of its step.</returns>
        public bool Add(DuelRun run)
        {
            recent.Insert(0, run);
            if (recent.Count > RecentLimit) recent.RemoveRange(RecentLimit, recent.Count - RecentLimit);
            if (!run.Won) { losses++; return false; }
            wins++;
            if (fastestSeconds <= 0f || run.stats.seconds < fastestSeconds) fastestSeconds = run.stats.seconds;
            if (!HasWin || Beats(run, best)) best = run;
            StepRecord at = At(run.step);
            if (at == null) steps.Add(at = new StepRecord { step = run.step, fastestSeconds = run.stats.seconds });
            else at.fastestSeconds = Mathf.Min(at.fastestSeconds, run.stats.seconds);
            if (at.best != null && at.best.Won && !Beats(run, at.best)) return false;
            at.best = run;
            return true;
        }

        private static bool Beats(DuelRun run, DuelRun old) => run.score > old.score || run.score == old.score && run.stats.seconds < old.stats.seconds;

        public void Sanitize()
        {
            wins = Mathf.Max(0, wins);
            losses = Mathf.Max(0, losses);
            recent = recent ?? new List<DuelRun>();
            recent.RemoveAll(r => r == null);
            if (recent.Count > RecentLimit) recent.RemoveRange(RecentLimit, recent.Count - RecentLimit);
            if (float.IsNaN(fastestSeconds) || fastestSeconds < 0f) fastestSeconds = 0f;
            steps = steps ?? new List<StepRecord>();
            steps.RemoveAll(s => s == null || s.best == null || !s.best.Won);
            if (HasWin && steps.Count == 0) steps.Add(new StepRecord { step = best.step, best = best, fastestSeconds = fastestSeconds });   // from before 0.13
        }
    }

    /// <summary>What the end screen shows about the fight that just ended.</summary>
    public sealed class DuelResult
    {
        public DuelRun Run;
        /// <summary>The best run at the same step before this fight. Null when there was none.</summary>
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

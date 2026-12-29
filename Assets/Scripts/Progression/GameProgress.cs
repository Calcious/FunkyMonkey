using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>The single owner of saved progress. UI and encounters ask it; nothing else writes the save.</summary>
    public static class GameProgress
    {
        private static ProgressStore store;
        private static ProgressData data;

        private static ProgressStore Store => store ??= new ProgressStore(
            Path.Combine(Application.persistentDataPath, "progress.json"),
            Path.Combine(Application.persistentDataPath, "gamesave.json"));   // prototype save, read-only
        private static ProgressData Data => data ??= Store.Load() ?? new ProgressData();

        public static bool HasSave => Store.Exists;
        public static IReadOnlyList<string> Loadout => Data.comboLoadout;
        public static string EquippedMoveTech => Data.equippedMoveTech;
        /// <summary>True for Funky's own moves and for those learned from a beaten boss.</summary>
        public static bool Knows(string moveOrTechId) => Data.Knows(moveOrTechId);
        public static string Outfit => Data.outfit;
        public static int ClearedCount => Data.completedLevels.Count;

        public static bool IsCleared(string bossId) => Data.completedLevels.Contains(bossId);

        public static void NewGame()
        {
            data = new ProgressData();
            Write();
        }

        public static void Continue() => data = Store.Load() ?? new ProgressData();

        /// <returns>True only the first time a boss is beaten, so rewards cannot be granted twice.</returns>
        public static bool RecordVictory(string bossId)
        {
            if (System.Array.IndexOf(BossIds.Standard, bossId) < 0 || IsCleared(bossId)) return false;
            Data.completedLevels.Add(bossId);
            Write();
            return true;
        }

        /// <returns>Null for a boss that was never fought.</returns>
        public static DuelRecord Record(string bossId) => Data.duels.Find(d => d.bossId == bossId);

        /// <summary>Grades a finished fight and remembers it. Null when the boss is unknown.</summary>
        public static DuelResult RecordDuel(string bossId, DuelStats stats, bool won, float targetSeconds)
        {
            if (System.Array.IndexOf(BossIds.Standard, bossId) < 0) return null;
            DuelRecord record = Record(bossId);
            if (record == null) Data.duels.Add(record = new DuelRecord { bossId = bossId });
            int score = won ? DuelGrading.Score(stats, targetSeconds) : 0;
            var run = new DuelRun { stats = stats, score = score, grade = won ? DuelGrading.Grade(score) : DuelGrade.None };
            var result = new DuelResult { Run = run, PreviousBest = record.HasWin ? record.best : null, NewFastest = won && record.HasWin && stats.seconds < record.fastestSeconds };
            result.NewBest = record.Add(run);
            Write();
            return result;
        }

        public static void SetLoadout(IReadOnlyList<string> moveIds)
        {
            var copy = new string[MoveIds.Starting.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = i < moveIds.Count ? moveIds[i] : null;
            Data.comboLoadout = copy;
            Write();
        }

        public static void SetMoveTech(string techId)
        {
            Data.equippedMoveTech = techId;
            Write();
        }

        public static void SetOutfit(string outfitId)
        {
            if (System.Array.IndexOf(OutfitIds.All, outfitId) < 0) return;
            Data.outfit = outfitId;
            Write();
        }

        public static void Save() => Write();

        /// <summary>A full disk or locked file must not stop the game; progress then lasts until quitting.</summary>
        private static void Write()
        {
            try { Store.Save(Data); }
            catch (System.Exception e) when (e is IOException || e is System.UnauthorizedAccessException) { Debug.LogWarning("Progress could not be saved: " + e.Message); }
        }

        /// <summary>Tests pass their own store so they never touch a player's real save.</summary>
        public static void UseStore(ProgressStore testStore) { store = testStore; data = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { store = null; data = null; }
    }
}

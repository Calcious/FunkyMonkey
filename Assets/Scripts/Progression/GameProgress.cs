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
            Data.challenges.Add(stats);
            result.NewRelics = Data.UnlockRelics();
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
            if (!Data.Owns(outfitId)) return;
            Data.outfit = outfitId;
            Write();
        }

        public static bool OwnsOutfit(string outfitId) => Data.Owns(outfitId);

        public static IReadOnlyList<string> EquippedRelics => Data.equippedRelics;
        public static bool HasRelic(string relicId) => Data.unlockedRelics.Contains(relicId);
        public static int ChallengeCount(RelicChallenge challenge) => Data.challenges.Of(challenge);

        /// <returns>False when it is still locked or every slot is taken.</returns>
        public static bool EquipRelic(string relicId)
        {
            if (!HasRelic(relicId) || Data.equippedRelics.Contains(relicId) || Data.equippedRelics.Count >= Relics.Slots) return false;
            Data.equippedRelics.Add(relicId);
            Write();
            return true;
        }

        public static bool RemoveRelic(string relicId)
        {
            if (!Data.equippedRelics.Remove(relicId)) return false;
            Write();
            return true;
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

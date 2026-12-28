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
        public static int ClearedCount => Data.completedLevels.Count;

        public static bool IsCleared(string bossId) => Data.completedLevels.Contains(bossId);

        public static void NewGame()
        {
            data = new ProgressData();
            Store.Save(data);
        }

        public static void Continue() => data = Store.Load() ?? new ProgressData();

        /// <returns>True only the first time a boss is beaten, so rewards cannot be granted twice.</returns>
        public static bool RecordVictory(string bossId)
        {
            if (System.Array.IndexOf(BossIds.Standard, bossId) < 0 || IsCleared(bossId)) return false;
            Data.completedLevels.Add(bossId);
            Store.Save(Data);
            return true;
        }

        public static void SetLoadout(IReadOnlyList<string> moveIds)
        {
            var copy = new string[MoveIds.Starting.Length];
            for (int i = 0; i < copy.Length; i++) copy[i] = i < moveIds.Count ? moveIds[i] : null;
            Data.comboLoadout = copy;
            Store.Save(Data);
        }

        public static void Save() => Store.Save(Data);

        /// <summary>Tests pass their own store so they never touch a player's real save.</summary>
        public static void UseStore(ProgressStore testStore) { store = testStore; data = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { store = null; data = null; }
    }
}

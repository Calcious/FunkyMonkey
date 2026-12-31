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
        private static ProgressData borrowed;
        private static ProgressData Data => borrowed ?? (data ??= Store.Load() ?? new ProgressData());

        /// <summary>Something other than the player's own progress is in place, and nothing can be saved.</summary>
        public static bool IsSandbox => borrowed != null;

        /// <summary>
        /// Puts lent progress in place of the player's, for the tutorial. The real progress is not read, changed or written until
        /// EndSandbox. A crash or a closed window in between leaves the save as it was, for nothing was ever written.
        /// </summary>
        public static void BeginSandbox(ProgressData lent) => borrowed = lent ?? new ProgressData();
        public static void EndSandbox() => borrowed = null;

        public static bool HasSave => Store.Exists;
        public static IReadOnlyList<string> Loadout => Data.comboLoadout;
        public static string EquippedMoveTech => Data.equippedMoveTech;
        /// <summary>True for Funky's own moves and for those learned from a beaten boss.</summary>
        public static bool Knows(string moveOrTechId) => Data.Knows(moveOrTechId);
        public static string Outfit => Data.outfit;
        /// <summary>How many of the eight are beaten. Mainstream Mantis does not count.</summary>
        public static int ClearedCount => Data.completedLevels.Count - (IsCleared(BossIds.MainstreamMantis) ? 1 : 0);
        /// <summary>All eight are beaten, so the last one can be challenged.</summary>
        public static bool MantisUnlocked => ClearedCount == BossIds.Standard.Length;

        /// <summary>The scene of the eight rivals has been played. They stay from then on.</summary>
        public static bool GatheringSeen => Data.gatheringSeen;
        public static void RememberGathering()
        {
            if (Data.gatheringSeen) return;
            Data.gatheringSeen = true;
            Write();
        }

        /// <summary>The last concert was heard to its end or skipped. Until then a victory over Mainstream Mantis leads to it.</summary>
        public static bool EndingSeen => Data.endingSeen;
        public static void RememberEnding()
        {
            if (Data.endingSeen) return;
            Data.endingSeen = true;
            Write();
        }

        public static bool IsCleared(string bossId) => Data.completedLevels.Contains(bossId);

        public static void NewGame()
        {
            EndSandbox();
            data = new ProgressData();
            Write();
        }

        public static void Continue()
        {
            EndSandbox();
            data = Store.Load() ?? new ProgressData();
        }

        /// <returns>True only the first time a boss is beaten, so rewards cannot be granted twice.</returns>
        public static bool RecordVictory(string bossId) => RecordVictory(bossId, out _);

        /// <param name="relics">What the boss left behind besides his lessons.</param>
        public static bool RecordVictory(string bossId, out List<string> relics)
        {
            relics = new List<string>();
            if (!BossIds.IsBoss(bossId) || IsCleared(bossId)) return false;
            Data.completedLevels.Add(bossId);
            relics = Data.UnlockRelics();
            Write();
            return true;
        }

        /// <returns>Null for a boss that was never fought.</returns>
        public static DuelRecord Record(string bossId) => Data.duels.Find(d => d.bossId == bossId);

        /// <summary>Grades a finished fight and remembers it. Null when the boss is unknown.</summary>
        public static DuelResult RecordDuel(string bossId, DuelStats stats, bool won, float targetSeconds)
        {
            if (!BossIds.IsBoss(bossId)) return null;
            DuelRecord record = Record(bossId);
            if (record == null) Data.duels.Add(record = new DuelRecord { bossId = bossId });
            int score = won ? DuelGrading.Score(stats, targetSeconds) : 0;
            int step = BossGrowth.Level(RematchHeat.Rivals(bossId, Rivals(bossId))) + 1;
            var run = new DuelRun { stats = stats, score = score, grade = won ? DuelGrading.Grade(score) : DuelGrade.None, step = step };
            StepRecord before = record.At(step);
            var result = new DuelResult { Run = run, PreviousBest = before?.best, NewFastest = won && before != null && stats.seconds < before.fastestSeconds };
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

        /// <summary>Never empty: Funky Explosion is his own.</summary>
        public static string RemixAttack => Data.remixAttack;
        public static bool OwnsRemix(string remixId) => Data.OwnsRemix(remixId);
        public static bool SetRemixAttack(string remixId)
        {
            if (!Data.OwnsRemix(remixId)) return false;
            Data.remixAttack = remixId;
            Write();
            return true;
        }

        public static string OffHand => Data.offHand;
        public static bool OwnsOffHand(string offHandId) => Data.OwnsOffHand(offHandId);
        public static bool SetOffHand(string offHandId)
        {
            if (!Data.OwnsOffHand(offHandId)) return false;
            Data.offHand = offHandId;
            Write();
            return true;
        }

        public static string Katana => Data.katana;
        public static bool OwnsKatana(string katanaId) => Data.OwnsKatana(katanaId);
        /// <summary>The rules side only. Menus use GameServices.WearKatana, which also tells everybody.</summary>
        public static bool SetKatana(string katanaId)
        {
            if (!Data.OwnsKatana(katanaId)) return false;
            Data.katana = katanaId;
            Write();
            return true;
        }

        /// <summary>He owns it, but its arrival in the Shrine's rack has not been shown yet.</summary>
        public static bool KatanaIsNew(string katanaId) => Katanas.BossOf(katanaId) != null && Data.OwnsKatana(katanaId) && !Data.seenKatanas.Contains(katanaId);
        /// <summary>The arrival has been shown. Asking again changes nothing.</summary>
        public static void RememberKatana(string katanaId)
        {
            if (!KatanaIsNew(katanaId)) return;
            Data.seenKatanas.Add(katanaId);
            Write();
        }

        /// <summary>How many of his rivals are beaten. Mainstream Mantis is nobody's rival and has none.</summary>
        public static int Rivals(string bossId)
        {
            if (bossId == BossIds.MainstreamMantis) return 0;
            int n = 0;
            foreach (string id in Data.completedLevels) if (id != bossId && id != BossIds.MainstreamMantis) n++;
            return n;
        }

        /// <returns>Null for an empty slot.</returns>
        public static SavedLoadout SavedLoadout(int slot) => Data.savedLoadouts.Find(s => s.slot == slot);

        /// <summary>Keeps the equipped combo, Move Tech, Remix Attack, off-hand and katana in a slot, replacing what was there.</summary>
        public static bool SaveLoadout(int slot)
        {
            if (slot < 0 || slot >= ProgressData.MaxSaved) return false;
            Data.savedLoadouts.RemoveAll(s => s.slot == slot);
            Data.savedLoadouts.Add(new SavedLoadout { slot = slot, moves = (string[])Data.comboLoadout.Clone(), moveTech = Data.equippedMoveTech, remixAttack = Data.remixAttack, offHand = Data.offHand, katana = Data.katana });
            Write();
            return true;
        }

        public static bool DeleteLoadout(int slot)
        {
            if (Data.savedLoadouts.RemoveAll(s => s.slot == slot) == 0) return false;
            Write();
            return true;
        }

        /// <summary>Equips what a slot holds. What Funky no longer knows is left as it is now.</summary>
        public static bool LoadLoadout(int slot)
        {
            SavedLoadout saved = SavedLoadout(slot);
            if (saved == null) return false;
            for (int i = 0; i < Data.comboLoadout.Length; i++) if (Data.Knows(saved.moves[i])) Data.comboLoadout[i] = saved.moves[i];
            if (!string.IsNullOrEmpty(saved.moveTech) && Data.Knows(saved.moveTech)) Data.equippedMoveTech = saved.moveTech;
            if (Data.OwnsRemix(saved.remixAttack)) Data.remixAttack = saved.remixAttack;
            if (Data.OwnsOffHand(saved.offHand)) Data.offHand = saved.offHand;
            if (Data.OwnsKatana(saved.katana)) Data.katana = saved.katana;
            Write();
            return true;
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
            if (IsSandbox) return;
            try { Store.Save(Data); }
            catch (System.Exception e) when (e is IOException || e is System.UnauthorizedAccessException) { Debug.LogWarning("Progress could not be saved: " + e.Message); }
        }

        /// <summary>Tests pass their own store so they never touch a player's real save.</summary>
        public static void UseStore(ProgressStore testStore) { store = testStore; data = borrowed = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { store = null; data = borrowed = null; }
    }
}

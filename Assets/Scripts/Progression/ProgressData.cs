using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>
    /// Everything that survives a restart. Encounter state is deliberately absent.
    /// "completedLevels" keeps its prototype name so older files load.
    /// </summary>
    [Serializable]
    public class ProgressData
    {
        public const int CurrentVersion = 3;

        public int version;                                   // 0 when read from a prototype save
        public List<string> completedLevels = new List<string>();
        public string[] comboLoadout = (string[])MoveIds.Starting.Clone();
        public string equippedMoveTech = MoveTechIds.Dodge;

        public string outfit = OutfitIds.Classic;
        public List<DuelRecord> duels = new List<DuelRecord>();   // since version 3; at most one per boss

        /// <summary>Funky knows his own moves, and those of every boss he has beaten.</summary>
        public bool Knows(string moveOrTechId)
        {
            string boss = MoveIds.BossOf(moveOrTechId);
            return boss == null || completedLevels.Contains(boss);
        }

        /// <summary>Repairs missing or unknown values so a damaged or old file cannot break the game.</summary>
        public void Sanitize()
        {
            var cleared = new List<string>();
            if (completedLevels != null)
                foreach (string id in BossIds.Standard)
                    if (completedLevels.Contains(id)) cleared.Add(id);
            completedLevels = cleared;

            if (comboLoadout == null || comboLoadout.Length != MoveIds.Starting.Length) comboLoadout = (string[])MoveIds.Starting.Clone();
            for (int i = 0; i < comboLoadout.Length; i++)
                if (string.IsNullOrEmpty(comboLoadout[i]) || !Knows(comboLoadout[i])) comboLoadout[i] = MoveIds.Starting[i];

            if (string.IsNullOrEmpty(equippedMoveTech) || !Knows(equippedMoveTech)) equippedMoveTech = MoveTechIds.Dodge;

            if (Array.IndexOf(OutfitIds.All, outfit) < 0) outfit = OutfitIds.Classic;

            var kept = new List<DuelRecord>();
            if (duels != null)
                foreach (DuelRecord d in duels)
                {
                    if (d == null || Array.IndexOf(BossIds.Standard, d.bossId) < 0 || kept.Exists(k => k.bossId == d.bossId)) continue;
                    d.Sanitize();
                    kept.Add(d);
                }
            duels = kept;
            version = CurrentVersion;
        }
    }
}

using System;
using System.Collections.Generic;

namespace FunkyMonkey
{
    /// <summary>A combo the player wants to come back to. Relics are not part of it.</summary>
    [Serializable]
    public class SavedLoadout
    {
        public int slot;
        public string[] moves;
        public string moveTech, remixAttack, offHand;
        public string katana;                                 // since version 7; older ones have none
    }

    /// <summary>
    /// Everything that survives a restart. Encounter state is deliberately absent.
    /// "completedLevels" keeps its prototype name so older files load.
    /// </summary>
    [Serializable]
    public class ProgressData
    {
        public const int CurrentVersion = 7;

        public int version;                                   // 0 when read from a prototype save
        public List<string> completedLevels = new List<string>();
        public string[] comboLoadout = (string[])MoveIds.Starting.Clone();
        public string equippedMoveTech = MoveTechIds.Dodge;

        public string outfit = OutfitIds.Classic;
        public List<DuelRecord> duels = new List<DuelRecord>();   // since version 3; at most one per boss

        // Since version 4. Unlocks are kept apart from the counts, so changing a target never takes a relic back.
        public ChallengeCounts challenges = new ChallengeCounts();
        public List<string> unlockedRelics = new List<string>(), equippedRelics = new List<string>();

        // Since version 5.
        public string remixAttack = RemixAttacks.FunkyExplosion;   // was empty until the first win before version 7
        public List<SavedLoadout> savedLoadouts = new List<SavedLoadout>();   // at most MaxSaved, each in a slot of its own
        public const int MaxSaved = 10;

        // Since version 6.
        public string offHand = OffHands.Kunai;
        /// <summary>The eight have come to the Shrine and the last door stands there.</summary>
        public bool gatheringSeen;
        /// <summary>The last concert was heard to its end or skipped. Older saves have not seen it.</summary>
        public bool endingSeen;

        // Since version 7.
        public string katana = KatanaIds.Funky;
        /// <summary>Katanas whose arrival in the Shrine's rack has been shown. Funky's own hung there before the story began and is never in it.</summary>
        public List<string> seenKatanas = new List<string>();

        /// <summary>His own katana is always his; the others come with the first win over their boss.</summary>
        public bool OwnsKatana(string katanaId)
        {
            Katana katana = Katanas.Find(katanaId);
            return katana != null && (katana.Boss == null || completedLevels.Contains(katana.Boss));
        }

        /// <summary>His kunai are his own; everything else belongs to a beaten boss.</summary>
        public bool OwnsOffHand(string offHandId)
        {
            OffHand hand = OffHands.Find(offHandId);
            return hand != null && (hand.Boss == null || completedLevels.Contains(hand.Boss));
        }

        /// <summary>Funky Explosion is his own; the others belong to a beaten boss.</summary>
        public bool OwnsRemix(string remixId)
        {
            RemixAttack attack = RemixAttacks.Find(remixId);
            return attack != null && (attack.IsOwn || completedLevels.Contains(attack.Boss));
        }

        /// <summary>Funky knows his own moves, and those of every boss he has beaten. Nobody knows an id that does not exist.</summary>
        public bool Knows(string moveOrTechId)
        {
            string boss = MoveIds.UnlockedBy(moveOrTechId);
            if (boss != null) return completedLevels.Contains(boss);
            return moveOrTechId == MoveTechIds.Dodge || Array.IndexOf(MoveIds.All, moveOrTechId) >= 0;
        }

        /// <summary>Clothes earned from a boss need that boss beaten.</summary>
        public bool Owns(string outfitId)
        {
            if (Array.IndexOf(OutfitIds.All, outfitId) < 0) return false;
            string boss = OutfitIds.BossOf(outfitId);
            return boss == null || completedLevels.Contains(boss);
        }

        private bool Earned(RelicDefinition relic) => relic.Boss != null ? completedLevels.Contains(relic.Boss) : challenges.Of(relic.Challenge) >= relic.Target;

        /// <returns>Relics whose challenge has just been met, or whose boss has just been beaten.</returns>
        public List<string> UnlockRelics()
        {
            var fresh = new List<string>();
            foreach (RelicDefinition relic in Relics.All)
                if (!unlockedRelics.Contains(relic.Id) && Earned(relic)) fresh.Add(relic.Id);
            unlockedRelics.AddRange(fresh);
            return fresh;
        }

        /// <summary>Repairs missing or unknown values so a damaged or old file cannot break the game.</summary>
        public void Sanitize()
        {
            var cleared = new List<string>();
            if (completedLevels != null)
                foreach (string id in BossIds.Standard)
                    if (completedLevels.Contains(id)) cleared.Add(id);
            if (completedLevels != null && completedLevels.Contains(BossIds.MainstreamMantis)) cleared.Add(BossIds.MainstreamMantis);
            completedLevels = cleared;

            if (comboLoadout == null || comboLoadout.Length != MoveIds.Starting.Length) comboLoadout = (string[])MoveIds.Starting.Clone();
            for (int i = 0; i < comboLoadout.Length; i++)
                if (string.IsNullOrEmpty(comboLoadout[i]) || !Knows(comboLoadout[i])) comboLoadout[i] = MoveIds.Starting[i];

            if (string.IsNullOrEmpty(equippedMoveTech) || !Knows(equippedMoveTech)) equippedMoveTech = MoveTechIds.Dodge;

            if (!OwnsRemix(remixAttack)) remixAttack = RemixAttacks.FunkyExplosion;

            if (!OwnsOffHand(offHand)) offHand = OffHands.Kunai;

            if (!OwnsKatana(katana)) katana = KatanaIds.Funky;
            var seen = new List<string>();
            if (seenKatanas != null)
                foreach (string id in seenKatanas)
                    if (OwnsKatana(id) && Katanas.BossOf(id) != null && !seen.Contains(id)) seen.Add(id);
            seenKatanas = seen;

            var saved = new List<SavedLoadout>();
            if (savedLoadouts != null)
                foreach (SavedLoadout s in savedLoadouts)
                    if (s != null && s.slot >= 0 && s.slot < MaxSaved && s.moves != null && s.moves.Length == MoveIds.Starting.Length && !saved.Exists(k => k.slot == s.slot)
                        && Array.TrueForAll(s.moves, m => Array.IndexOf(MoveIds.All, m) >= 0)) saved.Add(s);
            savedLoadouts = saved;

            if (!Owns(outfit)) outfit = OutfitIds.Classic;

            var kept = new List<DuelRecord>();
            if (duels != null)
                foreach (DuelRecord d in duels)
                {
                    if (d == null || !BossIds.IsBoss(d.bossId) || kept.Exists(k => k.bossId == d.bossId)) continue;
                    d.Sanitize();
                    kept.Add(d);
                }
            duels = kept;

            challenges = challenges ?? new ChallengeCounts();
            if (version < 4)
                foreach (DuelRecord d in duels)
                    foreach (DuelRun run in d.recent) challenges.Add(run.stats); // older saves start with what they still remember
            challenges.Sanitize();
            unlockedRelics = Known(unlockedRelics, r => Relics.Find(r).Boss == null || completedLevels.Contains(Relics.Find(r).Boss));
            UnlockRelics();
            equippedRelics = Known(equippedRelics, unlockedRelics.Contains);
            if (equippedRelics.Count > Relics.Slots) equippedRelics.RemoveRange(Relics.Slots, equippedRelics.Count - Relics.Slots);
            version = CurrentVersion;
        }

        private static List<string> Known(List<string> ids, Predicate<string> allowed)
        {
            var kept = new List<string>();
            if (ids != null)
                foreach (string id in ids)
                    if (Relics.Find(id) != null && allowed(id) && !kept.Contains(id)) kept.Add(id);
            return kept;
        }
    }
}

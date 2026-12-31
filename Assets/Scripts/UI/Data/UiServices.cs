using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Read-only progress for title, boss select and results.</summary>
    public interface IProgressView
    {
        bool HasSave { get; }
        bool IsCleared(string bossId);
        /// <summary>True only when the encounter is built and playable.</summary>
        bool IsAvailable(string bossId);
        /// <summary>Unscaled portrait (48 or 96 px) for a boss id or BossCatalog.FunkyId. Null uses the emblem icon.</summary>
        Sprite Portrait(string id, int size);
        /// <summary>Fights with a boss so far. Null when there were none.</summary>
        DuelRecord Record(string bossId);
        /// <summary>How far a boss has grown because rivals were beaten, 0 to 3.</summary>
        int Growth(string bossId);
        /// <summary>What a first clear granted, in player words. Empty shows nothing.</summary>
        string RewardText(string bossId);
    }

    public sealed class MoveView
    {
        public readonly string Id, Name, Description;
        public MoveView(string id, string name, string description) { Id = id; Name = name; Description = description; }
    }

    /// <summary>Something a boss will teach Funky. Shown greyed out and never selectable.</summary>
    public sealed class LockedView
    {
        public readonly string BossId, Name, Hint;
        /// <summary>What will be learned, so it can be found by its keywords. Null while nobody knows.</summary>
        public readonly MoveView Lesson;
        public LockedView(string bossId, string name, string hint, MoveView lesson = null) { BossId = bossId; Name = name; Hint = hint; Lesson = lesson; }
    }

    /// <summary>The player's combo and Move Tech. Rules and saving live behind this; the screen only asks.</summary>
    public interface ILoadoutView
    {
        IReadOnlyList<MoveView> OwnedMoves { get; }
        IReadOnlyList<MoveView> OwnedTechs { get; }
        IReadOnlyList<LockedView> LockedMoves(ComboSlot slot);
        IReadOnlyList<LockedView> LockedTechs { get; }
        string MoveIn(ComboSlot slot);
        string EquippedTech { get; }
        bool CanAssign(ComboSlot slot, string moveId);
        void Assign(ComboSlot slot, string moveId);
        /// <summary>Whether Funky knows all five moves of one owner. Null asks for his own.</summary>
        bool OwnsSet(string bossId);
        /// <summary>Puts all five moves of one owner into the combo at once and leaves everything else as it is.</summary>
        /// <returns>False when nothing changed.</returns>
        bool EquipSet(string bossId);
        void EquipTech(string techId);

        /// <summary>Funky Explosion from the start, and one more per beaten boss.</summary>
        IReadOnlyList<MoveView> OwnedRemixes { get; }
        IReadOnlyList<LockedView> LockedRemixes { get; }
        /// <summary>Null when there is none.</summary>
        string EquippedRemix { get; }
        void EquipRemix(string remixId);

        /// <summary>What Funky can throw. He always has his kunai.</summary>
        IReadOnlyList<MoveView> OwnedOffHands { get; }
        IReadOnlyList<LockedView> LockedOffHands { get; }
        string EquippedOffHand { get; }
        void EquipOffHand(string offHandId);

        /// <summary>Five random moves he knows, a random Move Tech and a random Remix Attack, never the combo he already has if there is another.</summary>
        void Randomize();
        /// <summary>Like Randomize, but the parts work together. Relics are read and never changed.</summary>
        /// <param name="keyword">What the build should be about, or null for a surprise.</param>
        /// <returns>What was equipped and why. Null when nothing could be suggested and nothing changed.</returns>
        Suggestion Suggest(Term keyword);

        int SavedSlots { get; }
        /// <summary>Null for an empty slot.</summary>
        SavedLoadout Saved(int slot);
        void SaveTo(int slot);
        /// <returns>False for an empty slot.</returns>
        bool LoadFrom(int slot);
        void Delete(int slot);
    }

    /// <summary>One relic with the player's progress towards it.</summary>
    public sealed class RelicView
    {
        public RelicDefinition Relic;
        public int Progress;
        public bool Unlocked, Equipped;
    }

    /// <summary>Relics and their challenges. Rules and saving live behind this; the screen only asks.</summary>
    public interface IRelicsView
    {
        IReadOnlyList<RelicView> Relics { get; }
        /// <summary>Ids in the order they were equipped.</summary>
        IReadOnlyList<string> Worn { get; }
        bool CriticalsOff { get; }
        /// <summary>A relic lets no build bonus count more moves than this. 0 is no limit.</summary>
        int BonusCap => 0;
        /// <returns>False when nothing changed: still locked, or every slot is taken.</returns>
        bool Toggle(string relicId);
    }

    /// <summary>One set of clothes for Funky.</summary>
    public sealed class OutfitView
    {
        public readonly string Id, Name, Description;
        /// <summary>What to do to earn it. Null once it can be worn.</summary>
        public readonly string LockedHint;
        public bool Locked => LockedHint != null;
        public OutfitView(string id, string name, string description, string lockedHint = null) { Id = id; Name = name; Description = description; LockedHint = lockedHint; }
    }

    /// <summary>What hangs in the closet, with the outfits still to be earned from bosses. An outfit changes how Funky looks and gives him one bonus, see OutfitBonuses.</summary>
    public interface IWardrobeView
    {
        IReadOnlyList<OutfitView> Outfits { get; }
        string Worn { get; }
        void Wear(string outfitId);
        /// <summary>All his animations in that outfit. Loads about 180 MB unless he wears it; the mirror asks for Mirror.</summary>
        SpriteAnimSet Animations(string outfitId);
        /// <summary>Only his idle clip in that outfit. Null shows his portrait instead.</summary>
        SpriteAnimSet Mirror(string outfitId);
    }

    /// <summary>Scene flow. Implementations should ignore calls while a transition is running.</summary>
    public interface INavigation
    {
        void NewGame();      // clears progress, then goes to the first playable place
        void Continue();
        void GoToShrine();
        void GoToTitle();
        /// <summary>The mix tape for beginners. It never touches the saved game.</summary>
        void GoToTutorial();
        void StartBoss(string bossId);
        /// <summary>Straight back into the arena: no leisure area and no opening dialogue.</summary>
        void RetryBoss(string bossId);
        /// <summary>A beaten boss again, as well practiced as the player asked for: a step of RematchHeat.</summary>
        void StartRematch(string bossId, int step);
        void Quit();
    }

    /// <summary>Player options. Setters apply at once; Save writes them.</summary>
    public interface ISettings
    {
        float MasterVolume { get; set; }
        float MusicVolume { get; set; }
        float SfxVolume { get; set; }
        float ShakeStrength { get; set; }
        bool ReducedFlashing { get; set; }
        bool Fullscreen { get; set; }
        /// <summary>Holding attack keeps the combo going.</summary>
        bool HoldToAttack { get; set; }
        /// <summary>The words that pop up over Funky for each combo step.</summary>
        bool ComboCallouts { get; set; }
        /// <summary>Remix Attacks play their scene. Without it they strike at once, just as hard.</summary>
        bool RemixCinematics { get; set; }
        /// <summary>Numbers over whoever is hurt or healed.</summary>
        bool DamageNumbers { get; set; }
        /// <summary>A boss is introduced before a rematch. Venture always does it.</summary>
        bool RematchIntros { get; set; }
        /// <summary>The dice in the loadout look for moves that work together.</summary>
        bool SuggestedShuffle { get; set; }
        void Save();
    }

    /// <summary>Optional. Without it the HUD shows the Move Tech icon but no cooldown.</summary>
    public interface IMoveTechStatus
    {
        /// <summary>0 just used, 1 ready.</summary>
        float Ready { get; }
    }

    /// <summary>Where the game plugs in. Assign before the first screen opens.</summary>
    public static class UiServices
    {
        private static IProgressView progress;
        private static ILoadoutView loadout;
        private static INavigation navigation;
        private static ISettings settings;
        private static IWardrobeView wardrobe;
        private static IRelicsView relics;
        private static UiPreviewData fallback;

        public static IProgressView Progress { get => progress ?? Fallback(nameof(IProgressView)); set => progress = value; }
        public static ILoadoutView Loadout { get => loadout ?? Fallback(nameof(ILoadoutView)); set => loadout = value; }
        public static INavigation Navigation { get => navigation ?? Fallback(nameof(INavigation)); set => navigation = value; }
        public static ISettings Settings { get => settings ?? Fallback(nameof(ISettings)); set => settings = value; }
        public static IWardrobeView Wardrobe { get => wardrobe ?? Fallback(nameof(IWardrobeView)); set => wardrobe = value; }
        public static IRelicsView Relics { get => relics ?? Fallback(nameof(IRelicsView)); set => relics = value; }
        public static IMoveTechStatus MoveTech { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { progress = null; loadout = null; navigation = null; settings = null; wardrobe = null; relics = null; fallback = null; MoveTech = null; }

        // Keeps a half-wired scene usable, but says so, and never invents progress.
        private static UiPreviewData Fallback(string missing)
        {
            if (fallback != null) return fallback;
            Debug.LogWarning("UiServices: no " + missing + " registered. Menus are using empty stand-in data.");
            return fallback = new UiPreviewData(false);
        }
    }
}

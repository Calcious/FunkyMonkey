using System;
using System.Collections.Generic;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Connects the menus to saved progress, settings and scene changes. Registers itself at startup.</summary>
    public sealed class GameServices : IProgressView, ILoadoutView, INavigation, ISettings
    {
        public const string TitleScene = "MainMenu", BossSelectScene = "LevelSelect";

        /// <summary>Bosses whose encounter is finished and playable. The rest show as not ready.</summary>
        private static readonly string[] Playable = { BossIds.MetalGoat };

        public static event Action LoadoutChanged, ControlsChanged;

        private readonly MoveLibrary library;
        private readonly PortraitLibrary portraits;
        private readonly List<MoveView> moves = new List<MoveView>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            var services = new GameServices();
            UiServices.Progress = services;
            UiServices.Loadout = services;
            UiServices.Navigation = services;
            UiServices.Settings = services;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => LoadoutChanged = ControlsChanged = null;

        public GameServices()
        {
            library = MoveLibrary.CreateStarting();
            portraits = Resources.Load<PortraitLibrary>(PortraitLibrary.ResourcePath);
            foreach (string id in MoveIds.Starting)
            {
                MoveDefinition move = library.Find(id);
                if (move != null) moves.Add(new MoveView(id, move.displayName, Describe(id)));
            }
        }

        private static string Describe(string id)
        {
            switch (id)
            {
                case MoveIds.QuickDraw: return "Unsheathe and slash in one motion. Fast and reliable.";
                case MoveIds.Rake: return "Two angled cuts.";
                case MoveIds.BananaBoogie: return "A leaping overhead strike.";
                case MoveIds.FunkyCyclone: return "A spinning slash.";
                case MoveIds.Execution: return "Sheathe the blade. The cut lands a beat later.";
                default: return "";
            }
        }

        // ---------------------------------------------------------------- progress

        public bool HasSave => GameProgress.HasSave;
        // The prototype locked beaten bosses. Kept until the replay rule is decided.
        public bool AllowRematch => false;
        public bool IsCleared(string bossId) => GameProgress.IsCleared(bossId);
        public bool IsAvailable(string bossId) => Array.IndexOf(Playable, bossId) >= 0;
        public Sprite Portrait(string id, int size) => portraits != null ? portraits.Find(id, size) : null;
        // What a victory unlocks is still an open design decision, so nothing is promised here.
        public string RewardText(string bossId) => "";

        // ---------------------------------------------------------------- loadout

        public IReadOnlyList<MoveView> OwnedMoves => moves;
        public IReadOnlyList<MoveView> OwnedTechs { get; } = new[]
        {
            new MoveView(MoveTechIds.Dodge, "Dodge", "A low sidestep that slips through attacks. Cancels straight into a slash.")
        };
        // Each boss teaches Funky a remix in its style. The moves are not designed yet, so they stay unnamed.
        public IReadOnlyList<LockedView> LockedMoves => Lessons(_ => "Unknown remix");
        public IReadOnlyList<LockedView> LockedTechs => Lessons(TechName);

        private static List<LockedView> Lessons(Func<string, string> name)
        {
            var list = new List<LockedView>();
            foreach (BossCard boss in BossCatalog.Bosses)
                list.Add(new LockedView(boss.Id, name(boss.Id), GameProgress.IsCleared(boss.Id)
                    ? boss.Name + " is beaten. This lesson is still in the works."
                    : "Beat " + boss.Name + " to learn it. Coming in a later update."));
            return list;
        }

        private static string TechName(string bossId)
        {
            switch (bossId)
            {
                case BossIds.SynthHawk: return "Phase Shift";
                case BossIds.BassPeacock: return "Bass Drop";
                case BossIds.McBamboo: return "Parry";
                case BossIds.KurtCrowbain: return "Shoulder Rush";
                case BossIds.EmoOwl: return "Shadow Glide";
                case BossIds.PunkRat: return "Scurry";
                case BossIds.MetalGoat: return "Iron Guard";
                case BossIds.ElectroPopFlamingo: return "Spotlight Step";
                default: return "Unknown technique";
            }
        }

        public string MoveIn(ComboSlot slot) => GameProgress.Loadout[(int)slot];
        public string EquippedTech => GameProgress.EquippedMoveTech;

        public bool CanAssign(ComboSlot slot, string moveId)
        {
            MoveDefinition move = library.Find(moveId);
            return move != null && move.IsEligible(slot);
        }

        public void Assign(ComboSlot slot, string moveId)
        {
            if (!CanAssign(slot, moveId) || MoveIn(slot) == moveId) return;
            var next = new List<string>(GameProgress.Loadout) { [(int)slot] = moveId };
            GameProgress.SetLoadout(next);
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        public void EquipTech(string techId) { }   // Dodge is the only technique so far

        // ---------------------------------------------------------------- navigation

        public void NewGame() { GameProgress.NewGame(); GoToShrine(); }
        public void Continue() { GameProgress.Continue(); GoToShrine(); }
        public void GoToShrine() => SceneFlow.Load(EncounterSession.ShrineScene);
        public void GoToTitle() => SceneFlow.Load(TitleScene);
        public void StartBoss(string bossId) { if (IsAvailable(bossId)) SceneFlow.Load(bossId); }

        public void RetryBoss(string bossId) { if (IsAvailable(bossId)) SceneFlow.Load(bossId, true); }

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------------------------------------------------------------- settings

        public float MasterVolume { get => AudioSettingsStore.Get(AudioBus.Master); set => SetVolume(AudioBus.Master, value); }
        public float MusicVolume { get => AudioSettingsStore.Get(AudioBus.Music); set => SetVolume(AudioBus.Music, value); }
        public float SfxVolume { get => AudioSettingsStore.Get(AudioBus.Sfx); set => SetVolume(AudioBus.Sfx, value); }

        private static void SetVolume(AudioBus bus, float value)
        {
            if (AudioDirector.Instance != null) AudioDirector.Instance.SetVolume(bus, value);
            else AudioSettingsStore.Set(bus, value);
        }

        public float ShakeStrength
        {
            get => PresentationSettings.ScreenShake;
            set { PlayerPrefs.SetFloat(PresentationSettings.ScreenShakeKey, Mathf.Clamp01(value)); PresentationSettings.Refresh(); }
        }

        public bool ReducedFlashing
        {
            get => PresentationSettings.ReducedFlashing;
            set { PlayerPrefs.SetInt(PresentationSettings.ReducedFlashingKey, value ? 1 : 0); PresentationSettings.Refresh(); }
        }

        public bool Fullscreen { get => Screen.fullScreen; set => Screen.fullScreen = value; }
        public bool HoldToAttack
        {
            get => GameplaySettings.HoldToAttack;
            set { GameplaySettings.HoldToAttack = value; ControlsChanged?.Invoke(); }
        }

        public void Save() => PlayerPrefs.Save();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Connects the menus to saved progress, settings and scene changes. Registers itself at startup.</summary>
    public sealed class GameServices : IProgressView, ILoadoutView, INavigation, ISettings, IWardrobeView
    {
        public const string TitleScene = "MainMenu", BossSelectScene = "LevelSelect";

        /// <summary>Bosses whose encounter is finished and playable. The rest show as not ready.</summary>
        private static readonly string[] Playable = { BossIds.MetalGoat };

        public static event Action LoadoutChanged, ControlsChanged, OutfitChanged;

        private readonly MoveLibrary library;
        private readonly PortraitLibrary portraits;
        private readonly List<MoveView> moves = new List<MoveView>();
        private readonly List<MoveView> techs = new List<MoveView>
        {
            new MoveView(MoveTechIds.Dodge, "Dodge", "A low sidestep that slips through attacks. Cancels straight into a slash."),
            new MoveView(MoveTechIds.IronGuard, "Iron Guard", "Stand firm and turn to iron. Hits barely hurt, and your next attack staggers far more.")
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            var services = new GameServices();
            UiServices.Progress = services;
            UiServices.Loadout = services;
            UiServices.Navigation = services;
            UiServices.Settings = services;
            UiServices.Wardrobe = services;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => LoadoutChanged = ControlsChanged = OutfitChanged = null;

        public GameServices()
        {
            library = MoveLibrary.CreateStarting();
            portraits = Resources.Load<PortraitLibrary>(PortraitLibrary.ResourcePath);
            foreach (string id in MoveIds.All)
            {
                MoveDefinition move = library.Find(id);
                if (move != null) moves.Add(new MoveView(id, move.displayName, Describe(id) ?? move.description));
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
                default: return null;
            }
        }

        // ---------------------------------------------------------------- progress

        public bool HasSave => GameProgress.HasSave;
        public bool IsCleared(string bossId) => GameProgress.IsCleared(bossId);
        public DuelRecord Record(string bossId) => GameProgress.Record(bossId);
        public bool IsAvailable(string bossId) => Array.IndexOf(Playable, bossId) >= 0;
        public Sprite Portrait(string id, int size)
        {
            if (portraits == null) return null;
            Sprite dressed = id == BossCatalog.FunkyId ? portraits.Find(id + "." + GameProgress.Outfit, size) : null;
            return dressed != null ? dressed : portraits.Find(id, size);
        }
        public string RewardText(string bossId) => bossId == BossIds.MetalGoat ? "Learned five remixed moves and Iron Guard. Equip them at the Shrine." : "";

        // ---------------------------------------------------------------- loadout

        public IReadOnlyList<MoveView> OwnedMoves => moves.FindAll(m => GameProgress.Knows(m.Id));
        public IReadOnlyList<MoveView> OwnedTechs => techs.FindAll(t => GameProgress.Knows(t.Id));
        // Each boss teaches Funky a remix in its style. Lessons already learned leave this list.
        public IReadOnlyList<LockedView> LockedMoves(ComboSlot slot) => Lessons(id => RemixNames.Move(id, slot));
        public IReadOnlyList<LockedView> LockedTechs => Lessons(RemixNames.Tech);

        private static List<LockedView> Lessons(Func<string, string> name)
        {
            var list = new List<LockedView>();
            // Bosses that can be fought today come first, so their lessons are the ones a player sees.
            foreach (BossCard boss in BossCatalog.Bosses.OrderByDescending(b => Array.IndexOf(Playable, b.Id) >= 0))
            {
                bool playable = Array.IndexOf(Playable, boss.Id) >= 0;
                if (playable && GameProgress.IsCleared(boss.Id)) continue;   // learned: it is among the owned moves
                list.Add(new LockedView(boss.Id, name(boss.Id), "Beat " + boss.Name + " to learn it." + (playable ? "" : " Coming in a later update.")));
            }
            return list;
        }

        public string MoveIn(ComboSlot slot) => GameProgress.Loadout[(int)slot];
        public string EquippedTech => GameProgress.EquippedMoveTech;

        public bool CanAssign(ComboSlot slot, string moveId)
        {
            MoveDefinition move = library.Find(moveId);
            return move != null && move.IsEligible(slot) && GameProgress.Knows(moveId);
        }

        public void Assign(ComboSlot slot, string moveId)
        {
            if (!CanAssign(slot, moveId) || MoveIn(slot) == moveId) return;
            var next = new List<string>(GameProgress.Loadout) { [(int)slot] = moveId };
            GameProgress.SetLoadout(next);
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        public void EquipTech(string techId)
        {
            if (EquippedTech == techId || !GameProgress.Knows(techId) || !techs.Exists(t => t.Id == techId)) return;
            GameProgress.SetMoveTech(techId);
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        // ---------------------------------------------------------------- wardrobe

        public IReadOnlyList<OutfitView> Outfits { get; } = new[]
        {
            new OutfitView(OutfitIds.Classic, "Classic Funk", "Teal, maroon and a straw hat. The look that started it all."),
            new OutfitView(OutfitIds.SaturdayNight, "Saturday Night", "Wide lapels, wider flares. Ivory and gold, ready for the dance floor.")
        };
        public string Worn => GameProgress.Outfit;

        public void Wear(string outfitId)
        {
            if (Worn == outfitId || Array.IndexOf(OutfitIds.All, outfitId) < 0) return;
            GameProgress.SetOutfit(outfitId);
            OutfitChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        public SpriteAnimSet Animations(string outfitId) => OutfitLibrary.Load() != null ? OutfitLibrary.Load().Find(outfitId) : null;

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

        public bool ComboCallouts { get => GameplaySettings.ComboCallouts; set => GameplaySettings.ComboCallouts = value; }

        public void Save() => PlayerPrefs.Save();
    }
}

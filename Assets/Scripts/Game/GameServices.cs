using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Connects the menus to saved progress, settings and scene changes. Registers itself at startup.</summary>
    public sealed class GameServices : IProgressView, ILoadoutView, INavigation, ISettings, IWardrobeView, IRelicsView
    {
        public const string TitleScene = "MainMenu", BossSelectScene = "LevelSelect";

        /// <summary>Bosses whose encounter is finished and playable. The rest show as not ready.</summary>
        private static readonly string[] Playable = { BossIds.MetalGoat, BossIds.SynthHawk, BossIds.KurtCrowbain, BossIds.BassPeacock, BossIds.McBamboo, BossIds.PunkRat, BossIds.EmoOwl, BossIds.ElectroPopFlamingo, BossIds.MainstreamMantis };

        public static event Action LoadoutChanged, ControlsChanged, OutfitChanged;
        /// <summary>Another katana is worn. GameProgress.Katana says which.</summary>
        public static event Action KatanaChanged;

        private readonly MoveLibrary library;
        private readonly PortraitLibrary portraits;
        private readonly List<MoveView> moves = new List<MoveView>();
        private readonly List<MoveView> techs = new List<MoveView>
        {
            new MoveView(MoveTechIds.Dodge, "Dodge", "A low sidestep that slips through attacks. Cancels straight into a slash."),
            new MoveView(MoveTechIds.IronGuard, "Iron Guard", "Stand firm and turn to iron. Hits barely hurt, and your next attack staggers far more."),
            new MoveView(MoveTechIds.PhaseShift, "Phase Shift", "Blink a short way in any direction you hold, even up. Nothing can touch you on the way."),
            new MoveView(MoveTechIds.ShoulderRush, "Shoulder Rush", "Barge ahead shoulder first. Hits hurt far less and cannot stop you. Attack right out of it."),
            new MoveView(MoveTechIds.BassLeap, "Bass Drop", "Leap high out of reach, steer, and crash back down. The landing sends out a shockwave."),
            new MoveView(MoveTechIds.Parry, "Parry", "Flick the blade just as a hit lands. It stops cold, staggers the boss and powers up your next attack."),
            new MoveView(MoveTechIds.Scurry, "Scurry", "One press, three short bolts. Steer each with the stick. Barely safe, never still."),
            new MoveView(MoveTechIds.ShadowGlide, "Shadow Glide", "Turn into a shadow and glide far ahead, up or down, right through the boss. Its recharge is long."),
            new MoveView(MoveTechIds.SpotlightStep, "Spotlight Step", "A curved step that ends behind the boss when he is near, and out of harm's way all along. Attack right out of it."),
            new MoveView(MoveTechIds.StandStill, "Stand Still", "Freeze for a moment. A blow that lands then only cuts a leaf, and you strike the boss from behind.")
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            DisplaySettings.ApplyAtStart();
            var services = new GameServices();
            UiServices.Progress = services;
            UiServices.Loadout = services;
            UiServices.Navigation = services;
            UiServices.Settings = services;
            UiServices.Wardrobe = services;
            UiServices.Relics = services;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => LoadoutChanged = ControlsChanged = OutfitChanged = KatanaChanged = null;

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
        public int Growth(string bossId) => BossGrowth.Level(GameProgress.Rivals(bossId));
        public Sprite Portrait(string id, int size)
        {
            if (portraits == null) return null;
            Sprite dressed = id == BossCatalog.FunkyId ? portraits.Find(id + "." + GameProgress.Outfit, size) : null;
            return dressed != null ? dressed : portraits.Find(id, size);
        }
        public string RewardText(string bossId) =>
            Array.IndexOf(Playable, bossId) < 0 ? "" : "Learned five remixed moves, " + RemixNames.Tech(bossId) + ", the Remix Attack " + RemixAttacks.OfBoss(bossId)?.Name + " and a new throw, " + OffHands.OfBoss(bossId)?.Name + ". New katana: " + Katanas.OfBoss(bossId)?.Name + "." + (bossId == BossIds.MainstreamMantis ? " Funky's own five moves have found their true style. New in the Shrine: the outfit Hitmaker and the relic Royalties." : "");

        // ---------------------------------------------------------------- loadout

        public IReadOnlyList<MoveView> OwnedMoves => moves.FindAll(m => GameProgress.Knows(m.Id));
        public IReadOnlyList<MoveView> OwnedTechs => techs.FindAll(t => GameProgress.Knows(t.Id));
        // Each boss teaches Funky a remix in its style. Lessons already learned leave this list.
        public IReadOnlyList<LockedView> LockedMoves(ComboSlot slot) => Lessons(id => RemixNames.Move(id, slot), id => moves.Find(m => m.Id == MoveIds.SetOf(id)[(int)slot]));
        public IReadOnlyList<LockedView> LockedTechs => Lessons(RemixNames.Tech, id => techs.Find(t => MoveIds.BossOf(t.Id) == id));

        private static List<LockedView> Lessons(Func<string, string> name, Func<string, MoveView> lesson)
        {
            var list = new List<LockedView>();
            // Bosses that can be fought today come first, so their lessons are the ones a player sees.
            foreach (BossCard boss in BossCatalog.Bosses.Append(BossCatalog.Mantis).OrderByDescending(b => Array.IndexOf(Playable, b.Id) >= 0))
            {
                bool playable = Array.IndexOf(Playable, boss.Id) >= 0;
                if (playable && GameProgress.IsCleared(boss.Id)) continue;   // learned: it is among the owned moves
                list.Add(new LockedView(boss.Id, name(boss.Id), "Beat " + boss.Name + " to learn it." + (playable ? "" : " Coming in a later update."), lesson(boss.Id)));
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

        public bool OwnsSet(string bossId)
        {
            string[] set = MoveIds.SetOf(bossId);
            for (int i = 0; i < set.Length; i++) if (!CanAssign((ComboSlot)i, set[i])) return false;
            return set.Length == GameProgress.Loadout.Count;
        }

        public bool EquipSet(string bossId)
        {
            string[] set = MoveIds.SetOf(bossId);
            if (!OwnsSet(bossId) || set.SequenceEqual(GameProgress.Loadout)) return false;
            GameProgress.SetLoadout(set);   // all five in one go, so it is saved once
            Announce();
            return true;
        }

        public void EquipTech(string techId)
        {
            if (EquippedTech == techId || !GameProgress.Knows(techId) || !techs.Exists(t => t.Id == techId)) return;
            GameProgress.SetMoveTech(techId);
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        public IReadOnlyList<MoveView> OwnedRemixes => RemixAttacks.All.Where(a => GameProgress.OwnsRemix(a.Id)).OrderBy(a => a.IsOwn ? 0 : 1).Select(a => new MoveView(a.Id, a.Name, a.Text)).ToList();   // his own first
        public IReadOnlyList<LockedView> LockedRemixes => Lessons(id => RemixAttacks.OfBoss(id)?.Name ?? "A Remix Attack", id => RemixAttacks.OfBoss(id) is RemixAttack a ? new MoveView(a.Id, a.Name, a.Text) : null);
        public string EquippedRemix => string.IsNullOrEmpty(GameProgress.RemixAttack) ? null : GameProgress.RemixAttack;

        public void EquipRemix(string remixId)
        {
            if (EquippedRemix != remixId && GameProgress.SetRemixAttack(remixId)) Announce();
        }

        public IReadOnlyList<MoveView> OwnedOffHands => Array.ConvertAll(Array.FindAll(OffHands.All, h => GameProgress.OwnsOffHand(h.Id)), h => new MoveView(h.Id, h.Name, h.Text));
        public IReadOnlyList<LockedView> LockedOffHands => Lessons(id => OffHands.OfBoss(id)?.Name ?? "Something to throw", id => OffHands.OfBoss(id) is OffHand h ? new MoveView(h.Id, h.Name, h.Text) : null);
        public string EquippedOffHand => GameProgress.OffHand;

        public void EquipOffHand(string offHandId)
        {
            if (EquippedOffHand != offHandId && GameProgress.SetOffHand(offHandId)) Announce();
        }

        /// <summary>0 up to 1. Tests replace it.</summary>
        public static Func<float> Dice = () => UnityEngine.Random.value;

        public void Randomize()
        {
            var old = new List<string>(GameProgress.Loadout);
            var next = new List<string>(old);
            // A few throws are enough to get something new. With only his own five moves there is nothing to roll.
            for (int attempt = 0; attempt < 8 && next.SequenceEqual(old); attempt++)
                for (int i = 0; i < next.Count; i++)
                    next[i] = Pick(OwnedMoves.Where(m => CanAssign((ComboSlot)i, m.Id)).Select(m => m.Id).ToList(), next[i]);
            GameProgress.SetLoadout(next);
            GameProgress.SetMoveTech(Pick(OwnedTechs.Select(t => t.Id).ToList(), EquippedTech));
            string remix = Pick(OwnedRemixes.Select(r => r.Id).ToList(), null);
            if (remix != null) GameProgress.SetRemixAttack(remix);
            GameProgress.SetOffHand(Pick(OwnedOffHands.Select(h => h.Id).ToList(), EquippedOffHand));
            Announce();
        }

        private BuildShuffle suggested;

        public Suggestion Suggest(Term keyword)
        {
            suggested = suggested ?? new BuildShuffle(library);
            var pool = new ShufflePool { Moves = OwnedMoves, Techs = OwnedTechs, Remixes = OwnedRemixes, OffHands = OwnedOffHands, Relics = GameProgress.EquippedRelics, Equipped = GameProgress.Loadout, Katana = GameProgress.Katana, Outfit = GameProgress.Outfit };
            Suggestion found = suggested.Roll(pool, keyword, () => Dice());
            if (found == null) return null;
            GameProgress.SetLoadout(found.Moves);
            if (found.Tech != null) GameProgress.SetMoveTech(found.Tech);
            if (found.Remix != null) GameProgress.SetRemixAttack(found.Remix);
            if (found.OffHand != null) GameProgress.SetOffHand(found.OffHand);
            Announce();
            return found;
        }

        private static string Pick(List<string> from, string otherwise) => from.Count == 0 ? otherwise : from[Mathf.Clamp(Mathf.FloorToInt(Dice() * from.Count), 0, from.Count - 1)];

        public int SavedSlots => ProgressData.MaxSaved;
        public SavedLoadout Saved(int slot) => GameProgress.SavedLoadout(slot);
        public void SaveTo(int slot) { if (GameProgress.SaveLoadout(slot)) UiSignals.GameSaved?.Invoke(); }
        public void Delete(int slot) { if (GameProgress.DeleteLoadout(slot)) UiSignals.GameSaved?.Invoke(); }
        public bool LoadFrom(int slot)
        {
            string worn = GameProgress.Katana;
            if (!GameProgress.LoadLoadout(slot)) return false;
            Announce();
            if (GameProgress.Katana != worn) KatanaChanged?.Invoke();
            return true;
        }

        /// <summary>The tutorial has lent him something, or taken it back: everybody looks again. Nothing is saved.</summary>
        public static void AnnounceLent()
        {
            LoadoutChanged?.Invoke();
            OutfitChanged?.Invoke();
            KatanaChanged?.Invoke();
            UiSignals.LoadoutChanged?.Invoke();
        }

        private static void Announce()
        {
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        // ---------------------------------------------------------------- wardrobe

        // One outfit per beaten boss joins the two Funky owns. Each new one needs an entry here, its art and OutfitIds.BossOf.
        public IReadOnlyList<OutfitView> Outfits => new[]
        {
            Dress(OutfitIds.Classic, "Classic Funk", "Teal, maroon and a straw hat. The look that started it all."),
            Dress(OutfitIds.SaturdayNight, "Saturday Night", "Wide lapels, wider flares. Ivory and gold, ready for the dance floor."),
            Dress(OutfitIds.TourShirt, "Tour Shirt", "Ripped sleeves, studs and a hat the goat signed himself. Front row, every night."),
            Dress(OutfitIds.NeonRider, "Neon Rider", "Midnight leather, chrome shades and a cyan stripe that never quite cools down."),
            Dress(OutfitIds.FlannelDrifter, "Flannel Drifter", "Soft flannel, torn denim and one borrowed feather. Smells faintly of rain."),
            Dress(OutfitIds.MainStage, "Main Stage", "Midnight violet, a collar of teal feathers and a hat that lights up. Doors open at nine."),
            Dress(OutfitIds.GoldenEra, "Golden Era", "Black haori, gold brocade and a rope of beads as thick as a wrist. Never out of style."),
            Dress(OutfitIds.RiotGear, "Riot Gear", "Studs, tartan and more safety pins than stitches. The hat has been thrown at people."),
            Dress(OutfitIds.Nocturne, "Nocturne", "A long black coat with a feathered hem, striped sleeves and a plum scarf. It is not a phase."),
            Dress(OutfitIds.Headliner, "Headliner", "White tails with gold star buttons, feathered shoulders and star-shaped shades. The plume has its own dressing room."),
            Dress(OutfitIds.Hitmaker, "Hitmaker", "His white jacket, two sizes too long, over gold trousers, with one gold record on the shoulder. Every hit is his own.")
        };

        private static OutfitView Dress(string id, string name, string description)
        {
            if (GameProgress.OwnsOutfit(id)) return new OutfitView(id, name, description);
            string hint = "Beat " + BossCatalog.Find(OutfitIds.BossOf(id)).Name + " to earn it.";
            return new OutfitView(id, name, description, hint);
        }
        string IWardrobeView.Worn => GameProgress.Outfit;

        public void Wear(string outfitId)
        {
            if (((IWardrobeView)this).Worn == outfitId || !GameProgress.OwnsOutfit(outfitId)) return;
            GameProgress.SetOutfit(outfitId);
            OutfitChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
        }

        public SpriteAnimSet Animations(string outfitId) => OutfitLibrary.Load() != null ? OutfitLibrary.Load().Find(outfitId) : null;
        public SpriteAnimSet Mirror(string outfitId) => OutfitLibrary.Load() != null ? OutfitLibrary.Load().Mirror(outfitId) : null;

        // ---------------------------------------------------------------- katanas

        /// <summary>Puts on a katana he owns, saves it and tells everybody. For the rack in the Shrine.</summary>
        /// <returns>False when nothing changed: not his yet, unknown, or worn already.</returns>
        public static bool WearKatana(string katanaId)
        {
            if (GameProgress.Katana == katanaId || !GameProgress.SetKatana(katanaId)) return false;
            KatanaChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
            return true;
        }

        // ---------------------------------------------------------------- relics

        IReadOnlyList<RelicView> IRelicsView.Relics => Array.ConvertAll(Relics.All, r => new RelicView
        {
            Relic = r, Progress = r.Boss != null ? GameProgress.IsCleared(r.Boss) ? r.Target : 0 : GameProgress.ChallengeCount(r.Challenge),
            Unlocked = GameProgress.HasRelic(r.Id), Equipped = GameProgress.EquippedRelics.Contains(r.Id)
        });
        IReadOnlyList<string> IRelicsView.Worn => GameProgress.EquippedRelics;
        public bool CriticalsOff => Relics.Total(GameProgress.EquippedRelics).NoCriticals;
        public int BonusCap => Relics.Total(GameProgress.EquippedRelics).BonusCap;

        public bool Toggle(string relicId)
        {
            if (!GameProgress.RemoveRelic(relicId) && !GameProgress.EquipRelic(relicId)) return false;
            LoadoutChanged?.Invoke();
            UiSignals.GameSaved?.Invoke();
            return true;
        }

        // ---------------------------------------------------------------- navigation

        public void NewGame() { GameProgress.NewGame(); GoToShrine(); }
        public void Continue() { GameProgress.Continue(); GoToShrine(); }
        public void GoToShrine() => SceneFlow.Load(EncounterSession.ShrineScene);
        public void GoToTitle() => SceneFlow.Load(TitleScene);
        public void GoToTutorial() => SceneFlow.Load(TutorialDirector.SceneName);
        public void StartBoss(string bossId)
        {
            if (!IsAvailable(bossId)) return;
            RematchHeat.Forget();   // a Venture is always the real thing
            SceneFlow.Load(bossId);
        }

        public void StartRematch(string bossId, int step)
        {
            if (!IsAvailable(bossId) || !IsCleared(bossId)) return;
            RematchHeat.Choose(bossId, step);
            SceneFlow.Load(bossId);
        }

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

        public bool Fullscreen { get => DisplaySettings.Fullscreen; set => DisplaySettings.Fullscreen = value; }
        public bool HoldToAttack
        {
            get => GameplaySettings.HoldToAttack;
            set { GameplaySettings.HoldToAttack = value; ControlsChanged?.Invoke(); }
        }

        public bool ComboCallouts { get => GameplaySettings.ComboCallouts; set => GameplaySettings.ComboCallouts = value; }
        public bool RemixCinematics
        {
            get => GameplaySettings.RemixCinematics;
            set { GameplaySettings.RemixCinematics = value; ControlsChanged?.Invoke(); }
        }

        public bool DamageNumbers { get => GameplaySettings.DamageNumbers; set => GameplaySettings.DamageNumbers = value; }
        public bool RematchIntros { get => GameplaySettings.RematchIntros; set => GameplaySettings.RematchIntros = value; }
        public bool SuggestedShuffle { get => GameplaySettings.SuggestedShuffle; set => GameplaySettings.SuggestedShuffle = value; }

        public void Save() => PlayerPrefs.Save();
    }
}

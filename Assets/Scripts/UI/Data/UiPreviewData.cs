using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Stand-in for the game's data. With samples it shows a mid-game state; without, a fresh start.</summary>
    public sealed class UiPreviewData : IProgressView, ILoadoutView, INavigation, ISettings, IMoveTechStatus, IWardrobeView, IRelicsView
    {
        private readonly bool samples;
        private readonly string[] slots = (string[])MoveIds.Starting.Clone();
        private float techUsedAt = -10f;

        public UiPreviewData(bool withSamples)
        {
            samples = withSamples;
            EquippedRemix = samples ? RemixAttacks.HellOfASolo : RemixAttacks.FunkyExplosion;
            Katanas = new SampleKatanas(this);
        }

        public bool HasSave => samples;
        /// <summary>Sample bosses that count as beaten, and those that can be fought.</summary>
        public string[] Cleared { get; set; } = { BossIds.ElectroPopFlamingo };
        public string[] Playable { get; set; } = { BossIds.MetalGoat, BossIds.ElectroPopFlamingo };
        /// <summary>The last place a screen asked to go to.</summary>
        public string LastRequest { get; private set; }

        public bool IsCleared(string bossId) => samples && System.Array.IndexOf(Cleared, bossId) >= 0;
        public DuelRecord Record(string bossId)
        {
            if (!samples || bossId != BossIds.MetalGoat && !IsCleared(bossId)) return null;
            var record = new DuelRecord { bossId = bossId };
            foreach (var (seconds, hits, flasks, won) in new[] { (97f, 6, 1, false), (341f, 9, 2, true), (263f, 2, 0, true) })
            {
                var stats = new DuelStats { seconds = seconds, hitsTaken = hits, flasksUsed = flasks, flasksRegained = flasks / 2, perfectDodges = 14 - hits, act = won ? 5 : 3 };
                int score = DuelGrading.Score(stats, 300f);
                record.Add(new DuelRun { stats = stats, score = score, grade = won ? DuelGrading.Grade(score) : DuelGrade.None });
            }
            return record;
        }
        public bool IsAvailable(string bossId) => samples && System.Array.IndexOf(Playable, bossId) >= 0;
        public Sprite Portrait(string id, int size) => null;
        public string RewardText(string bossId) => "";

        public IReadOnlyList<MoveView> OwnedMoves { get; } = new[]
        {
            new MoveView(MoveIds.QuickDraw, "Quick Draw", "Unsheathe and slash in one motion. Fast and reliable."),
            new MoveView(MoveIds.Rake, "Rake", "Two angled cuts."),
            new MoveView(MoveIds.BananaBoogie, "Banana Boogie", "A leaping overhead strike."),
            new MoveView(MoveIds.FunkyCyclone, "Funky Cyclone", "A spinning slash."),
            new MoveView(MoveIds.Execution, "Execution", "Sheathe the blade. The cut lands a beat later."),
            new MoveView(MoveIds.HornRushRemix, "Horn Rush Remix", "Tip the hat like horns and charge."),
            new MoveView(MoveIds.IronCleaveRemix, "Iron Cleave Remix", "A two-handed drag of the blade, with an echo."),
            new MoveView(MoveIds.ForgeHammerRemix, "Forge Hammer Remix", "Leap, then slam the floor."),
            new MoveView(MoveIds.SteelTempestRemix, "Steel Tempest Remix", "A windmill headbang with a blade in it."),
            new MoveView(MoveIds.ApocalypseRemix, "Apocalypse Remix", "Knee slide, one big strum, then fire.")
        };
        public IReadOnlyList<MoveView> OwnedTechs { get; } = new[]
        {
            new MoveView(MoveTechIds.Dodge, "Dodge", "A low sidestep that slips through attacks. Cancels straight into a slash."),
            new MoveView(MoveTechIds.IronGuard, "Iron Guard", "Plant the blade and turn to iron.")
        };
        public IReadOnlyList<LockedView> LockedMoves(ComboSlot slot) => System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, RemixNames.Move(b.Id, slot), "Beat " + b.Name + " to learn it.", new MoveView(MoveIds.SetOf(b.Id)[(int)slot], RemixNames.Move(b.Id, slot), "")));
        public IReadOnlyList<LockedView> LockedTechs { get; } = System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, "Unknown technique", "Beat " + b.Name + " to learn it."));
        public string MoveIn(ComboSlot slot) => slots[(int)slot];
        public string EquippedTech { get; private set; } = MoveTechIds.Dodge;
        public bool CanAssign(ComboSlot slot, string moveId) => true;
        public void Assign(ComboSlot slot, string moveId) => slots[(int)slot] = moveId;
        public bool OwnsSet(string bossId) => bossId == null || samples && (bossId == BossIds.MetalGoat || IsCleared(bossId));
        public bool EquipSet(string bossId)
        {
            if (!OwnsSet(bossId)) return false;
            MoveIds.SetOf(bossId).CopyTo(slots, 0);
            return true;
        }
        public void EquipTech(string techId) => EquippedTech = techId;

        /// <summary>Sample growth for every boss, 0 to 3. Null is level 1.</summary>
        public System.Func<string, int> GrowthOf { get; set; }
        public int Growth(string bossId) => !samples ? 0 : GrowthOf != null ? GrowthOf(bossId) : 1;
        public IReadOnlyList<MoveView> OwnedOffHands => System.Array.ConvertAll(System.Array.FindAll(OffHands.All, h => samples || h.Boss == null), h => new MoveView(h.Id, h.Name, h.Text));
        public IReadOnlyList<LockedView> LockedOffHands { get; } = System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, OffHands.OfBoss(b.Id)?.Name ?? "Something to throw", "Beat " + b.Name + " to learn it."));
        public string EquippedOffHand { get; private set; } = OffHands.Kunai;
        public void EquipOffHand(string offHandId) => EquippedOffHand = offHandId;
        public IReadOnlyList<MoveView> OwnedRemixes => System.Array.ConvertAll(samples ? new[] { RemixAttacks.FunkyExplosion, RemixAttacks.HellOfASolo } : new[] { RemixAttacks.FunkyExplosion }, id => new MoveView(id, RemixAttacks.Find(id).Name, RemixAttacks.Find(id).Text));
        public IReadOnlyList<LockedView> LockedRemixes { get; } = System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, RemixAttacks.OfBoss(b.Id)?.Name ?? "A Remix Attack", "Beat " + b.Name + " to learn it."));
        public string EquippedRemix { get; private set; }
        public void EquipRemix(string remixId) => EquippedRemix = remixId;
        public void Randomize()
        {
            string first = slots[0];
            for (int i = 0; i < slots.Length; i++) slots[i] = OwnedMoves[Random.Range(0, OwnedMoves.Count)].Id;
            if (slots[0] == first) slots[0] = first == MoveIds.Rake ? MoveIds.QuickDraw : MoveIds.Rake; // always a change, like the game
            EquippedTech = OwnedTechs[Random.Range(0, OwnedTechs.Count)].Id;
            EquippedOffHand = OwnedOffHands[Random.Range(0, OwnedOffHands.Count)].Id;
        }
        private BuildShuffle suggested;
        public Suggestion Suggest(Term keyword)
        {
            suggested = suggested ?? new BuildShuffle(MoveLibrary.CreateStarting());
            Suggestion found = suggested.Roll(new ShufflePool { Moves = OwnedMoves, Techs = OwnedTechs, Remixes = OwnedRemixes, OffHands = OwnedOffHands, Relics = relicsWorn, Equipped = slots, Katana = Katanas.Worn, Outfit = Worn }, keyword, () => Random.value);
            if (found == null) return null;
            found.Moves.CopyTo(slots, 0);
            EquippedTech = found.Tech ?? EquippedTech;
            EquippedRemix = found.Remix ?? EquippedRemix;
            EquippedOffHand = found.OffHand ?? EquippedOffHand;
            return found;
        }
        private readonly SavedLoadout[] saved = new SavedLoadout[ProgressData.MaxSaved];
        public int SavedSlots => saved.Length;
        public SavedLoadout Saved(int slot) => saved[slot];
        public void SaveTo(int slot) => saved[slot] = new SavedLoadout { slot = slot, moves = (string[])slots.Clone(), moveTech = EquippedTech, remixAttack = EquippedRemix, offHand = EquippedOffHand, katana = Katanas.Worn };
        public void Delete(int slot) => saved[slot] = null;
        public bool LoadFrom(int slot)
        {
            if (saved[slot] == null) return false;
            saved[slot].moves.CopyTo(slots, 0);
            EquippedTech = saved[slot].moveTech;
            EquippedRemix = saved[slot].remixAttack;
            if (!string.IsNullOrEmpty(saved[slot].offHand)) EquippedOffHand = saved[slot].offHand;
            Katanas.Wear(saved[slot].katana);
            return true;
        }

        /// <summary>Funky's own and those of the bosses whose moves he has. A preview puts this into KatanaShelf.Current.</summary>
        public KatanaShelf Katanas { get; }

        private sealed class SampleKatanas : KatanaShelf
        {
            private readonly UiPreviewData data;
            private string worn = KatanaIds.Funky;
            public SampleKatanas(UiPreviewData data) => this.data = data;
            public override string Worn => worn;
            public override bool Owns(string id) => FunkyMonkey.Katanas.Find(id) is Katana k && data.OwnsSet(k.Boss);
            public override void Wear(string id) { if (Owns(id)) worn = id; }
            public override bool IsNew(string id) => false;
            public override void Remember(string id) { }
        }

        public IReadOnlyList<OutfitView> Outfits { get; set; } = new[]
        {
            new OutfitView(OutfitIds.Classic, "Classic Funk", "Teal, maroon and a straw hat."),
            new OutfitView(OutfitIds.SaturdayNight, "Saturday Night", "Ivory and gold, ready for the dance floor."),
            new OutfitView(OutfitIds.TourShirt, "Tour Shirt", "Black shirt, ripped sleeves, loud print.", "Beat Metal Goat to earn it.")
        };

        private readonly List<string> relicsWorn = new List<string>();
        /// <summary>Sample progress in the order of Relics.All; at or above the target counts as unlocked.</summary>
        public int[] RelicProgress { get; set; } = { 100, 4, 63, 30, 9, 80, 41, 3, 25, 2, 8240 };
        IReadOnlyList<RelicView> IRelicsView.Relics
        {
            get
            {
                var views = new List<RelicView>();
                for (int i = 0; i < Relics.All.Length; i++)
                {
                    RelicDefinition r = Relics.All[i];
                    int progress = samples && i < RelicProgress.Length ? RelicProgress[i] : 0;
                    views.Add(new RelicView { Relic = r, Progress = progress, Unlocked = progress >= r.Target, Equipped = relicsWorn.Contains(r.Id) });
                }
                return views;
            }
        }
        IReadOnlyList<string> IRelicsView.Worn => relicsWorn;
        public bool CriticalsOff => Relics.Total(relicsWorn).NoCriticals;
        public int BonusCap => Relics.Total(relicsWorn).BonusCap;
        public bool Toggle(string relicId)
        {
            if (relicsWorn.Remove(relicId)) return true;
            foreach (RelicView v in ((IRelicsView)this).Relics)
                if (v.Relic.Id == relicId && v.Unlocked && relicsWorn.Count < Relics.Slots) { relicsWorn.Add(relicId); return true; }
            return false;
        }

        public string Worn { get; private set; } = OutfitIds.Classic;
        public void Wear(string outfitId) => Worn = outfitId;
        public SpriteAnimSet Animations(string outfitId) => null;
        public SpriteAnimSet Mirror(string outfitId) => null;

        public void NewGame() => Report("New Game");
        public void Continue() => Report("Continue");
        public void GoToShrine() => Report("Shrine");
        public void GoToTitle() => Report("Title");
        public void GoToTutorial() => Report("Tutorial");
        public void StartBoss(string bossId) => Report("Boss " + bossId);
        public void RetryBoss(string bossId) => Report("Retry " + bossId);
        public void StartRematch(string bossId, int step) => Report("Rematch " + bossId + " " + step);
        public void Quit() => Report("Quit");
        private void Report(string action)
        {
            LastRequest = action;
            Debug.LogWarning("UI preview: no navigation connected for " + action + ".");
        }

        public float MasterVolume { get; set; } = .8f;
        public float MusicVolume { get; set; } = .8f;
        public float SfxVolume { get; set; } = 1f;
        public float ShakeStrength { get; set; } = 1f;
        public bool ReducedFlashing { get; set; }
        public bool Fullscreen { get; set; } = true;
        public bool HoldToAttack { get; set; }
        public bool ComboCallouts { get; set; } = true;
        public bool RemixCinematics { get; set; } = true;
        public bool DamageNumbers { get; set; } = true;
        public bool RematchIntros { get; set; } = true;
        public bool SuggestedShuffle { get; set; }
        public void Save() { }

        public void UseTech() => techUsedAt = Time.time;
        public float Ready => Mathf.Clamp01((Time.time - techUsedAt) / .8f);
    }
}

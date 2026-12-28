using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Stand-in for the game's data. With samples it shows a mid-game state; without, a fresh start.</summary>
    public sealed class UiPreviewData : IProgressView, ILoadoutView, INavigation, ISettings, IMoveTechStatus
    {
        private readonly bool samples;
        private readonly string[] slots = (string[])MoveIds.Starting.Clone();
        private float techUsedAt = -10f;

        public UiPreviewData(bool withSamples) => samples = withSamples;

        public bool HasSave => samples;
        public bool ShowRematches { get; set; }
        public bool IsCleared(string bossId) => samples && bossId == BossIds.ElectroPopFlamingo;
        public DuelRecord Record(string bossId)
        {
            if (!samples || bossId != BossIds.MetalGoat && bossId != BossIds.ElectroPopFlamingo) return null;
            var record = new DuelRecord { bossId = bossId };
            foreach (var (seconds, hits, flasks, won) in new[] { (97f, 6, 1, false), (341f, 9, 2, true), (263f, 2, 0, true) })
            {
                var stats = new DuelStats { seconds = seconds, hitsTaken = hits, flasksUsed = flasks, act = won ? 5 : 3 };
                int score = DuelGrading.Score(stats, 300f);
                record.Add(new DuelRun { stats = stats, score = score, grade = won ? DuelGrading.Grade(score) : DuelGrade.None });
            }
            return record;
        }
        public bool IsAvailable(string bossId) => samples && (bossId == BossIds.MetalGoat || bossId == BossIds.ElectroPopFlamingo);
        public Sprite Portrait(string id, int size) => null;
        public string RewardText(string bossId) => "";

        public IReadOnlyList<MoveView> OwnedMoves { get; } = new[]
        {
            new MoveView(MoveIds.QuickDraw, "Quick Draw", "Unsheathe and slash in one motion. Fast and reliable."),
            new MoveView(MoveIds.Rake, "Rake", "Two angled cuts."),
            new MoveView(MoveIds.BananaBoogie, "Banana Boogie", "A leaping overhead strike."),
            new MoveView(MoveIds.FunkyCyclone, "Funky Cyclone", "A spinning slash."),
            new MoveView(MoveIds.Execution, "Execution", "Sheathe the blade. The cut lands a beat later.")
        };
        public IReadOnlyList<MoveView> OwnedTechs { get; } = new[] { new MoveView(MoveTechIds.Dodge, "Dodge", "A low sidestep that slips through attacks. Cancels straight into a slash.") };
        public IReadOnlyList<LockedView> LockedMoves(ComboSlot slot) => System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, RemixNames.Move(b.Id, slot), "Beat " + b.Name + " to learn it."));
        public IReadOnlyList<LockedView> LockedTechs { get; } = System.Array.ConvertAll(BossCatalog.Bosses, b => new LockedView(b.Id, "Unknown technique", "Beat " + b.Name + " to learn it."));
        public string MoveIn(ComboSlot slot) => slots[(int)slot];
        public string EquippedTech { get; private set; } = MoveTechIds.Dodge;
        public bool CanAssign(ComboSlot slot, string moveId) => true;
        public void Assign(ComboSlot slot, string moveId) => slots[(int)slot] = moveId;
        public void EquipTech(string techId) => EquippedTech = techId;

        public void NewGame() => Report("New Game");
        public void Continue() => Report("Continue");
        public void GoToShrine() => Report("Shrine");
        public void GoToTitle() => Report("Title");
        public void StartBoss(string bossId) => Report("Boss " + bossId);
        public void OpenRematches() => Report("Boss Select");
        public void RetryBoss(string bossId) => Report("Retry " + bossId);
        public void Quit() => Report("Quit");
        private static void Report(string action) => Debug.LogWarning("UI preview: no navigation connected for " + action + ".");

        public float MasterVolume { get; set; } = .8f;
        public float MusicVolume { get; set; } = .8f;
        public float SfxVolume { get; set; } = 1f;
        public float ShakeStrength { get; set; } = 1f;
        public bool ReducedFlashing { get; set; }
        public bool Fullscreen { get; set; } = true;
        public bool HoldToAttack { get; set; }
        public bool ComboCallouts { get; set; } = true;
        public void Save() { }

        public void UseTech() => techUsedAt = Time.time;
        public float Ready => Mathf.Clamp01((Time.time - techUsedAt) / .8f);
    }
}

using System.Collections;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Development only: shows one screen in an empty scene with sample data. Do not put it in a shipped scene.</summary>
    public sealed class UiPreviewHost : MonoBehaviour
    {
        public enum Screen { Title, BossSelect, Story, Options, Credits, Loadout, LoadoutReadOnly, Battle, Dialogue, Victory, Defeat, Shrine, Controls, Records, PatchNotes, Rematch, Closet, SavedCombos, Relics, Glossary, Jukebox }
        [SerializeField] private Screen screen = Screen.Title;

        private void Awake()
        {
            var data = new UiPreviewData(true);
            UiServices.Progress = data;
            UiServices.Loadout = data;
            UiServices.Navigation = data;
            UiServices.Settings = data;
            UiServices.MoveTech = data;
            UiServices.Wardrobe = data; UiServices.Relics = data;
            KatanaShelf.Current = data.Katanas;
        }

        private void OnDestroy() => KatanaShelf.Current = null;

        private void Start()
        {
            switch (screen)
            {
                case Screen.Title: gameObject.AddComponent<TitleScreen>(); break;
                case Screen.BossSelect:
                    var board = (UiPreviewData)UiServices.Progress;
                    board.Playable = new[] { BossIds.ElectroPopFlamingo, BossIds.MetalGoat, BossIds.BassPeacock, BossIds.McBamboo };
                    board.GrowthOf = id => System.Array.IndexOf(board.Playable, id);
                    gameObject.AddComponent<BossSelectScreen>(); break;
                case Screen.Story: gameObject.AddComponent<StoryIntro>().Open(); break;
                case Screen.Options: gameObject.AddComponent<OptionsMenu>().Open(); break;
                case Screen.Credits: gameObject.AddComponent<CreditsScreen>().Open(); break;
                case Screen.Loadout: gameObject.AddComponent<LoadoutScreen>().Show(false); break;
                case Screen.LoadoutReadOnly: gameObject.AddComponent<LoadoutScreen>().Show(true); break;
                case Screen.Victory: gameObject.AddComponent<VictoryScreen>().Show(BossIds.MetalGoat, true, Sample(1), null); break;
                case Screen.Defeat: gameObject.AddComponent<DefeatScreen>().Show(Sample(2), null, null); break;
                case Screen.Records: gameObject.AddComponent<RecordsScreen>().Open(); break;
                case Screen.Controls: gameObject.AddComponent<ControlsScreen>().Open(); break;
                case Screen.PatchNotes: gameObject.AddComponent<PatchNotesScreen>().Open(); break;
                case Screen.SavedCombos: ((UiPreviewData)UiServices.Loadout).SaveTo(0); gameObject.AddComponent<SavedCombosScreen>().Show(false); break;
                case Screen.Relics: gameObject.AddComponent<RelicScreen>().Show(false); break;
                case Screen.Closet: gameObject.AddComponent<ClosetScreen>().Open(); break;
                case Screen.Glossary: gameObject.AddComponent<GlossaryScreen>().Open(); break;
                case Screen.Rematch:
                case Screen.Jukebox:
                    var data = (UiPreviewData)UiServices.Progress;
                    data.Cleared = data.Playable = new[] { BossIds.MetalGoat, BossIds.BassPeacock, BossIds.McBamboo, BossIds.SynthHawk };
                    data.GrowthOf = id => System.Array.IndexOf(data.Playable, id);
                    if (screen == Screen.Rematch) gameObject.AddComponent<RematchScreen>().Open(); else gameObject.AddComponent<JukeboxScreen>().Open();
                    break;
                case Screen.Shrine: gameObject.AddComponent<ShrineUi>(); UiSignals.InteractionPrompt?.Invoke("Open the duel board"); break;
                case Screen.Battle: gameObject.AddComponent<EncounterUi>(); StartCoroutine(FakeFight()); break;
                case Screen.Dialogue:
                    gameObject.AddComponent<DialogueBox>();
                    GameEvents.DialogueLine?.Invoke("Metal Goat", "This is a sample line, long enough to wrap onto a second row of the speech panel.");
                    break;
            }
        }

        private static DuelResult Sample(int recent)
        {
            DuelRecord record = UiServices.Progress.Record(BossIds.MetalGoat);
            return record == null ? null : new DuelResult { Run = record.recent[recent], PreviousBest = record.best };
        }

        private IEnumerator FakeFight()
        {
            string[] mix = { MoveIds.QuickDraw, MoveIds.IronCleaveRemix, MoveIds.BananaBoogie, MoveIds.SteelTempestRemix, MoveIds.ApocalypseRemix };
            for (int i = 0; i < mix.Length; i++) UiServices.Loadout.Assign((ComboSlot)i, mix[i]);
            GameEvents.EncounterStateChanged?.Invoke(BossIds.MetalGoat, EncounterState.OuterArea);
            GameEvents.FlasksChanged?.Invoke(0, 3);
            GameEvents.PlayerHealthChanged?.Invoke(100f, 100f);
            yield return new WaitForSeconds(3f);
            GameEvents.EncounterStateChanged?.Invoke(BossIds.MetalGoat, EncounterState.Fighting);
            gameObject.GetComponent<BattleHud>().BossUntouchable = () => Mathf.Repeat(Time.time, 8f) > 5f;
            float player = 100f, boss = 100f;
            for (int i = 0; ; i++)
            {
                GameEvents.PlayerAttackStarted?.Invoke(gameObject, mix[i % 5], (ComboSlot)(i % 5));
                GameEvents.ComboFlowChanged?.Invoke(i % 5 * 3, i % 5);
                GameEvents.RemixMeterChanged?.Invoke(Mathf.Min(1f, i % 25 / 15f), true);
                if (i % 25 == 24) GameEvents.RemixAttackStarted?.Invoke(gameObject, RemixAttacks.All[i / 25 % RemixAttacks.All.Length].Id, RemixPerformance.CinematicImpact, true);
                GameEvents.OffHandChanged?.Invoke(i / 3 % 4, 3, i % 3 / 3f);
                if (i % 12 == 1) GameEvents.OffHandDenied?.Invoke(gameObject);
                if (i == 20) GameEvents.FlasksChanged?.Invoke(1, 3);
                GameEvents.FlaskCharge?.Invoke(i < 20 ? i / 20f : 0f, i < 20);
                boss = boss > 6f ? boss - 6f : 100f;
                GameEvents.DamageShown?.Invoke(gameObject, i % 4 == 3 ? 24f : 12f, new Vector2(2f, 1f), i % 4 == 3 ? DamageKind.Critical : DamageKind.Dealt);
                GameEvents.BossHealthChanged?.Invoke(BossIds.MetalGoat, boss, 100f);
                GameEvents.BossPhaseChanged?.Invoke(BossIds.MetalGoat, boss > 66f ? 1 : boss > 40f ? 2 : 3);
                if (i % 5 == 4)
                {
                    player = player > 25f ? player - 20f : 100f;
                    GameEvents.PlayerHealthChanged?.Invoke(player, 100f);
                    GameEvents.MoveTechUsed?.Invoke(gameObject, MoveTechIds.Dodge);
                    ((UiPreviewData)UiServices.MoveTech).UseTech();
                    yield return new WaitForSeconds(1.5f);
                }
                yield return new WaitForSeconds(.35f);
            }
        }
    }
}

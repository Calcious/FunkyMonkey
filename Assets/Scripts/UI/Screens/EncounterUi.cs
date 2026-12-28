using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Everything a boss scene needs. Add to one empty object. It stands between the director and the scene exit,
    /// so the result screen appears before the original exit loads the Shrine.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class EncounterUi : MonoBehaviour, ISceneExit
    {
        [Tooltip("Empty: found in the scene.")]
        [SerializeField] private EncounterDirector director;

        private ISceneExit originalExit;
        private VictoryScreen victory;
        private DefeatScreen defeat;
        private PauseMenu pause;
        private AreaTitleCard areaTitle;
        private string bossId = "";
        private bool won, firstClear;

        private void Awake()
        {
            gameObject.AddComponent<BattleHud>();
            gameObject.AddComponent<DialogueBox>();
            victory = gameObject.AddComponent<VictoryScreen>();
            defeat = gameObject.AddComponent<DefeatScreen>();
            pause = gameObject.AddComponent<PauseMenu>();
            pause.Loadout = gameObject.AddComponent<LoadoutScreen>();
            areaTitle = gameObject.AddComponent<AreaTitleCard>();
            gameObject.AddComponent<InteractionPrompt>();
            gameObject.AddComponent<SaveToast>();

            if (director == null) director = FindFirstObjectByType<EncounterDirector>();
            if (director == null) return;
            originalExit = director.exitSource as ISceneExit;
            director.exitSource = this;
            // The dialogue box reads the same buttons; two readers would skip lines.
            if (director.TryGetComponent(out EncounterDialogueInput input)) input.enabled = false;
        }

        private void OnEnable()
        {
            GameEvents.EncounterStateChanged += OnState;
            GameEvents.VictoryRecorded += OnVictory;
            UiSignals.DialogueAdvanced += OnDialogueAdvanced;
        }

        private void OnDisable()
        {
            GameEvents.EncounterStateChanged -= OnState;
            GameEvents.VictoryRecorded -= OnVictory;
            UiSignals.DialogueAdvanced -= OnDialogueAdvanced;
        }

        private void OnDialogueAdvanced() { if (director != null) director.AdvanceDialogue(); }
        private void OnVictory(string id, bool first) => firstClear = first;

        private void OnState(string id, EncounterState state)
        {
            bossId = id;
            BossCard card = BossCatalog.Find(id);
            if (state == EncounterState.OuterArea && card != null) areaTitle.Show(card.LeisureArea, "Home of " + card.Name);
            if (state == EncounterState.GateOpening && card != null) areaTitle.Show(card.Arena, card.Genre);
            if (state == EncounterState.Victory) won = true;
            if (state == EncounterState.Leaving) pause.CanPause = false;
        }

        /// <summary>Called by the director when the duel is over.</summary>
        void ISceneExit.ReturnToShrine()
        {
            if (won) victory.Show(bossId, firstClear, Leave); else defeat.Show(Leave);
        }

        private void Leave()
        {
            if (originalExit != null) originalExit.ReturnToShrine(); else UiServices.Navigation.GoToShrine();
        }
    }
}

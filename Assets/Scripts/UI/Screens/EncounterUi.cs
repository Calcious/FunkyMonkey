using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Everything a boss scene needs. Add to one empty object. It stands between the director and the scene exit,
    /// so the result screen appears first; a loss can then retry the boss instead of leaving.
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
        private DuelResult result;

        private void Awake()
        {
            var hud = gameObject.AddComponent<BattleHud>();
            hud.BossUntouchable = IsBossUntouchable;
            hud.BossOwes = () => Boss != null && Boss.OwesRest;
            hud.BossStagger = () => Boss != null ? Boss.StaggerShare : 0f;
            hud.BossShowsStagger = () => Boss != null && Boss.ShowsStagger;
            hud.BossDazed = () => Boss != null && Boss.IsStaggered;
            hud.BossImmunity = () => Boss != null ? Boss.ImmunityShare : 0f;
            gameObject.AddComponent<MoveCallout>();
            gameObject.AddComponent<MoveTechRing>();
            gameObject.AddComponent<RunSign>();
            gameObject.AddComponent<RemixCinema>();
            gameObject.AddComponent<StaggerCallout>();
            gameObject.AddComponent<DamageNumbers>();
            gameObject.AddComponent<PoseSign>();
            gameObject.AddComponent<DialogueBox>();
            victory = gameObject.AddComponent<VictoryScreen>();
            defeat = gameObject.AddComponent<DefeatScreen>();
            pause = gameObject.AddComponent<PauseMenu>();
            pause.Loadout = gameObject.AddComponent<LoadoutScreen>();
            areaTitle = gameObject.AddComponent<AreaTitleCard>();
            gameObject.AddComponent<LocationLabel>();
            gameObject.AddComponent<InteractionPrompt>();
            gameObject.AddComponent<SaveToast>();
            gameObject.AddComponent<RelicToast>();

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
            GameEvents.DuelFinished += OnResult;
            UiSignals.DialogueAdvanced += OnDialogueAdvanced;
        }

        private void OnDisable()
        {
            GameEvents.EncounterStateChanged -= OnState;
            GameEvents.VictoryRecorded -= OnVictory;
            GameEvents.DuelFinished -= OnResult;
            UiSignals.DialogueAdvanced -= OnDialogueAdvanced;
        }

        private BossController Boss => director != null ? director.boss : null;

        private bool IsBossUntouchable()
        {
            BossController boss = Boss;
            return boss != null && boss.IsFighting && boss.IsAlive && boss.IsInvulnerable;
        }

        private void OnDialogueAdvanced() { if (director != null) director.AdvanceDialogue(); }
        private void OnVictory(string id, bool first) => firstClear = first;

        private void OnResult(string id, DuelResult finished) => result = finished;

        private void OnState(string id, EncounterState state)
        {
            bossId = id;
            BossCard card = BossCatalog.Find(id);
            if (state == EncounterState.OuterArea && card != null) areaTitle.Show(card.LeisureArea, "Home of " + card.Name);
            if (state == EncounterState.GateOpening && card != null) areaTitle.Show(card.Arena, card.Genre);
            if (state == EncounterState.OuterArea && card != null) GameEvents.LocationEntered?.Invoke(card.LeisureArea);
            if (state == EncounterState.Intro && card != null) GameEvents.LocationEntered?.Invoke(card.Arena);
            if (state == EncounterState.Victory) won = true;
            if (state == EncounterState.Leaving) pause.CanPause = false;
        }

        /// <summary>Called by the director when the duel is over.</summary>
        void ISceneExit.ReturnToShrine()
        {
            if (won) victory.Show(bossId, firstClear, result, Leave); else defeat.Show(result, () => UiServices.Navigation.RetryBoss(bossId), Leave);
        }

        private void Leave()
        {
            if (originalExit != null) originalExit.ReturnToShrine(); else UiServices.Navigation.GoToShrine();
        }
    }
}

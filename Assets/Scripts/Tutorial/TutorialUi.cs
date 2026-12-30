using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Every screen of the tutorial, and what the director shows on them. The menus are the real ones of the game.</summary>
    public sealed class TutorialUi : MonoBehaviour
    {
        public LoadoutScreen Loadout { get; private set; }
        public RelicScreen Relics { get; private set; }
        public AreaTitleCard Title { get; private set; }
        public BattleHud Hud { get; private set; }
        public TutorialHud Deck { get; private set; }
        public TutorialPause Pause { get; private set; }
        public TutorialEnd Ending { get; private set; }

        private TutorialCue cue;
        private StoryIntro story;
        private ConfirmDialog confirm;
        private TutorialDirector tape;
        private bool showsStagger;
        private DuelRun lastRun;

        private BossController Rival => tape.Samurai != null ? (BossController)tape.Samurai : tape.Dummy;

        public void Prepare(TutorialDirector director)
        {
            tape = director;
            Loadout = gameObject.AddComponent<LoadoutScreen>();
            Relics = gameObject.AddComponent<RelicScreen>();
            Hud = gameObject.AddComponent<BattleHud>();
            Hud.BossStagger = () => Rival.StaggerShare;
            Hud.BossShowsStagger = () => showsStagger && Rival.ShowsStagger;
            Hud.BossDazed = () => Rival.IsStaggered;
            Hud.BossImmunity = () => showsStagger ? Rival.ImmunityShare : 0f;
            Hud.BossUntouchable = () => tape.Samurai != null && tape.Samurai.IsFighting && tape.Samurai.IsAlive && tape.Samurai.IsInvulnerable;
            gameObject.AddComponent<MoveCallout>();
            gameObject.AddComponent<MoveTechRing>();
            gameObject.AddComponent<RemixCinema>();
            gameObject.AddComponent<StaggerCallout>();
            gameObject.AddComponent<DamageNumbers>();
            gameObject.AddComponent<DialogueBox>();
            Deck = gameObject.AddComponent<TutorialHud>();
            cue = gameObject.AddComponent<TutorialCue>();
            Pause = gameObject.AddComponent<TutorialPause>();
            Pause.Tape = director;
            Ending = gameObject.AddComponent<TutorialEnd>();
            confirm = gameObject.AddComponent<ConfirmDialog>();
            story = gameObject.AddComponent<StoryIntro>();
            story.Finished += () => tape.Leave(UiServices.Navigation.NewGame);
            Title = gameObject.AddComponent<AreaTitleCard>();
            Loadout.Closed += cue.Close;
            Relics.Closed += cue.Close;
        }

        /// <summary>Nothing left over from the track before.</summary>
        public void Clear()
        {
            Loadout.Close();
            Relics.Close();
            cue.Close();
            Ending.Close();
            Deck.HideGoal();
            Title.Close();
            SetHud(TutorialHudMode.Hidden, false);
        }

        public void SetHud(TutorialHudMode mode, bool stagger)
        {
            showsStagger = stagger;
            if (mode == TutorialHudMode.Hidden) Hud.Practice(false);
            else if (mode == TutorialHudMode.Fighter) Hud.Practice(true);
            else Hud.Spar(ShowtimeDummy.DisplayName, Palette.Gold, 3);
        }

        public void ShowCard(int index, string title) => Deck.ShowCard(TutorialTape.Label(index), title);
        public void HideCard() => Deck.HideCard();
        public void ShowGoal(TutorialStep step) => Deck.ShowGoal(step.Goal, step.Note, step.Done, step.Need);
        public void ShowDuelGoal(int act) => Deck.ShowGoal(Showtime.Goal(act), Showtime.Note(act), 0, 0);
        public void HideGoal() => Deck.HideGoal();
        public void ShowNote(string words) => Deck.ShowNote(words, false);
        public void ShowHint(string words) => Deck.ShowNote(words, true);
        public void ShowDone(string words) => Deck.Say(words, Palette.Gold);
        public void ShowRewind(string words) => Deck.Say(words, Palette.Aqua);

        public void OpenLoadout(string words) { Loadout.Show(false); cue.Show(words); }
        public void OpenRelics(string words) { Relics.Show(false); cue.Show(words); }

        public void ShowEnd(DuelRun run)
        {
            lastRun = run;
            Deck.HideGoal();
            Ending.Show(run, UiServices.Progress.HasSave, GoOn, NewGame, Menu);
        }

        private void GoOn() => tape.Leave(UiServices.Navigation.Continue);
        private void Menu() => tape.Leave(UiServices.Navigation.GoToTitle);

        private void NewGame()
        {
            if (!UiServices.Progress.HasSave) { story.Open(); return; }
            bool sure = false;
            confirm.Ask("Start a new game?\nYour current progress will be erased.", "Start over", "Keep it", () => { sure = true; story.Open(); });
            confirm.Closed += Asked;
            void Asked()
            {
                confirm.Closed -= Asked;
                if (!sure) StartCoroutine(Later());
            }
            System.Collections.IEnumerator Later()
            {
                yield return null;   // the dialog closes first and runs its answer after that
                if (!sure) Ending.Again(lastRun, GoOn, NewGame, Menu);
            }
        }
    }
}

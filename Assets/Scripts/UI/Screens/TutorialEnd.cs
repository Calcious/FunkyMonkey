using System;
using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>The end of the tape: the grade of the small duel, which nobody writes down, and where to go now.</summary>
    public sealed class TutorialEnd : ResultScreen
    {
        private bool saved;

        protected override string Title => "End of the Tape";
        protected override UnityEngine.Color TitleColor => Palette.Gold;
        protected override string[] Choices => saved ? new[] { "Continue", "New Game", "Main Menu" } : new[] { "New Game", "Main Menu" };

        /// <param name="run">Null when the duel was skipped.</param>
        public void Show(DuelRun run, bool hasSave, Action goOn, Action newGame, Action menu)
        {
            saved = hasSave;
            var next = new List<Action>();
            if (hasSave) next.Add(goOn);
            next.Add(newGame);
            next.Add(menu);
            ShowResult(run != null ? ShowtimeDummy.Id : BossCatalog.FunkyId, FinishPlan.For(FinishLevel.Plain), BossCatalog.Shrine.Color, run != null ? run.grade : DuelGrade.None, next.ToArray());
            Scene.Medal = run != null ? VictoryScreen.LevelOf(run.grade) : FinishLevel.Defeat;
            Scene.Ruled = run != null;
            Say(run != null ? "Dummy Samurai has been outplayed.\nYour saved game was not touched." : "You know enough. The rest is style.\nYour saved game was not touched.");
            if (run == null)
            {
                UiKit.Label(Extra, "That's the tape.", UiLayout.Tutorial.EndFirst, Palette.Gold, TextAlign.Center, big: true);
                UiKit.Label(Extra, "Go be somebody.", UiLayout.Tutorial.EndSecond, Palette.Cream, TextAlign.Center, big: true);
                Begin();
                return;
            }
            ShowStats(run, "Score", run.score, " of 100");
            ShowGrade(run.grade);
            Begin();
        }

        /// <summary>A question was answered with no, so the buttons work again.</summary>
        public void Again(DuelRun run, Action goOn, Action newGame, Action menu) { Close(); Show(run, saved, goOn, newGame, menu); }
    }
}

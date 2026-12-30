using System;
using System.Collections.Generic;

namespace FunkyMonkey.UI
{
    /// <summary>The end of the tape: the grade of the small duel, which nobody writes down, and where to go now.</summary>
    public sealed class TutorialEnd : ResultScreen
    {
        private bool saved;

        protected override string Title => "End of the Tape";
        protected override string Banner => "banner_big";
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
            ShowResult(run != null ? ShowtimeDummy.Id : BossCatalog.FunkyId, next.ToArray());
            Slash.enabled = false;
            Line.Text = run != null ? "Dummy Samurai has been outplayed. Your saved game was not touched." : "You know enough. The rest is style. Your saved game was not touched.";
            UiKit.Clear(Extra);
            if (run == null)
            {
                UiKit.Label(Extra, "That's the tape.", UiLayout.Tutorial.EndFirst, Palette.Gold, TextAlign.Center, big: true);
                UiKit.Label(Extra, "Go be somebody.", UiLayout.Tutorial.EndSecond, Palette.Cream, TextAlign.Center, big: true);
                return;
            }
            ShowStats(run, "Score", run.score + " of 100");
            GradeText.Create(Extra, run.grade, UiLayout.Result.Grade, 3);
        }

        /// <summary>A question was answered with no, so the buttons work again.</summary>
        public void Again(DuelRun run, Action goOn, Action newGame, Action menu) { Close(); Show(run, saved, goOn, newGame, menu); }
    }
}

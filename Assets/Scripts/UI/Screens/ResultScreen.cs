using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Shared layout for the end of a duel: banner, portrait, a line and one or two ways onward.</summary>
    public abstract class ResultScreen : UiScreen
    {
        protected Image Portrait, Slash;
        protected PixelText Line;
        protected RectTransform Extra;
        private readonly List<UiControl> buttons = new List<UiControl>();
        private Action[] actions;

        protected abstract string Title { get; }
        protected abstract string Banner { get; }
        protected abstract Color TitleColor { get; }
        /// <summary>Button texts from top to bottom. The first has the focus.</summary>
        protected abstract string[] Choices { get; }

        protected override int Order => 30;
        protected override float InputGuard => .6f; // attack mashing must not skip the result
        protected override UiControl DefaultFocus => buttons[0];

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .68f)).transform.SetAsFirstSibling();
            UiKit.Img(Frame, Banner, UiLayout.Result.Banner);
            UiKit.Label(Frame, Title, UiLayout.Result.Banner, TitleColor, TextAlign.Center, big: true);
            UiKit.Img(Frame, "panel_teal", UiLayout.Result.Panel);
            Portrait = UiKit.Icon(Frame, "icon_funky_96", UiLayout.Result.Portrait);
            Slash = UiKit.Icon(Frame, "slash_big", UiLayout.Result.Portrait);
            Line = UiKit.Label(Frame, "", UiLayout.Result.Line, Palette.Cream, TextAlign.Center, TextAlign.Start, wrap: true);
            Extra = UiKit.Group(Frame, "Stats", UiLayout.Full);
            for (int i = 0; i < Choices.Length; i++)
            {
                int index = i;
                UiRect r = Choices.Length == 1 ? UiLayout.Result.Button : UiLayout.Result.FirstOfTwo.Row(i, UiLayout.Result.ButtonStep);
                buttons.Add(UiKit.Button(Frame, Choices[i], r, () => Choose(index), true));
            }
            if (buttons.Count > 1) UiKit.LinkColumn(buttons); else buttons[0].Link(null, null, null, null);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Select");
        }

        /// <param name="next">One action per entry in Choices.</param>
        protected void ShowResult(string pictureId, params Action[] next)
        {
            Open();
            actions = next;
            UiKit.SetIcon(Portrait, UiTheme.Portrait(pictureId, 96), UiLayout.Result.Portrait);
        }

        /// <summary>Time, hits, flasks and dodges of the fight, plus one line of the screen's own.</summary>
        protected void ShowStats(DuelRun run, string lastName, string lastValue)
        {
            UiKit.Clear(Extra);
            if (run == null) return;
            string[,] rows =
            {
                { "Time", DuelGrading.Clock(run.stats.seconds) },
                { "Hits taken", run.stats.hitsTaken.ToString() },
                { "Perfect dodges", run.stats.perfectDodges.ToString() },
                { "Flasks used", run.stats.flasksUsed.ToString() },
                { "Flasks regained", run.stats.flasksRegained.ToString() },
                { lastName, lastValue }
            };
            for (int i = 0; i < rows.GetLength(0); i++)
            {
                UiKit.Label(Extra, rows[i, 0], UiLayout.Result.Stat.Row(i, UiLayout.Result.StatStep), UiTheme.Dim);
                UiKit.Label(Extra, rows[i, 1], UiLayout.Result.StatValue.Row(i, UiLayout.Result.StatStep), Palette.Cream);
            }
        }

        /// <summary>The screen stays up until the next scene loads, so only the first choice counts.</summary>
        protected void Choose(int index)
        {
            Action[] pending = actions;
            actions = null;
            if (pending != null && index < pending.Length) pending[index]?.Invoke();
        }
    }
}

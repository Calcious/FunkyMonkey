using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Shared layout for the end of a duel: banner, portrait, a line and one way onward.</summary>
    public abstract class ResultScreen : UiScreen
    {
        protected Image Portrait, Slash;
        protected PixelText Line;
        private UiButton button;
        private Action onContinue;

        protected abstract string Title { get; }
        protected abstract string Banner { get; }
        protected abstract Color TitleColor { get; }

        protected override int Order => 30;
        protected override float InputGuard => .6f; // attack mashing must not skip the result
        protected override UiControl DefaultFocus => button;

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .68f)).transform.SetAsFirstSibling();
            UiKit.Img(Frame, Banner, UiLayout.Result.Banner);
            UiKit.Label(Frame, Title, UiLayout.Result.Banner, TitleColor, TextAlign.Center, big: true);
            Portrait = UiKit.Icon(Frame, "icon_funky_96", UiLayout.Result.Portrait);
            Slash = UiKit.Icon(Frame, "slash_big", UiLayout.Result.Portrait);
            Line = UiKit.Label(Frame, "", UiLayout.Result.Line, Palette.Cream, TextAlign.Center, TextAlign.Start, wrap: true);
            button = UiKit.Button(Frame, "Return to Shrine", UiLayout.Result.Button, Continue, true);
            button.Link(null, null, null, null);
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Continue");
        }

        protected void ShowResult(string pictureId, Action next)
        {
            Open();
            onContinue = next;
            UiKit.SetIcon(Portrait, UiTheme.Portrait(pictureId, 96), UiLayout.Result.Portrait);
        }

        // The screen stays up until the next scene loads; the action runs once.
        private void Continue()
        {
            Action next = onContinue;
            onContinue = null;
            next?.Invoke();
        }
    }
}

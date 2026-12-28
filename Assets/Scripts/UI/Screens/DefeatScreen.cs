using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a loss. The design sends the player back to the Shrine, so there is no retry here.</summary>
    public sealed class DefeatScreen : ResultScreen
    {
        protected override string Title => "Defeated";
        protected override string Banner => "banner_dark";
        protected override Color TitleColor => UiTheme.Dim;

        public void Show(Action next)
        {
            ShowResult(BossCatalog.FunkyId, next);
            UiKit.SetIcon(Portrait, UiTheme.Get("icon_funky_96"), UiLayout.Result.Portrait); // the frowning emblem, not the grinning portrait
            Slash.enabled = false;
            Portrait.color = new Color(.6f, .65f, .7f);
            Line.Text = "Back to the Shrine. Tune up and try again.";
        }
    }
}

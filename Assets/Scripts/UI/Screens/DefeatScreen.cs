using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a loss: straight back into the arena, or home to change the combo first.</summary>
    public sealed class DefeatScreen : ResultScreen
    {
        protected override string Title => "Defeated";
        protected override string Banner => "banner_dark";
        protected override Color TitleColor => UiTheme.Dim;
        protected override string[] Choices => new[] { "Retry", "Return to Shrine" };

        public void Show(DuelResult result, Action retry, Action leave)
        {
            ShowResult(BossCatalog.FunkyId, retry, leave);
            UiKit.SetIcon(Portrait, UiTheme.Get("icon_funky_96"), UiLayout.Result.Portrait); // the plain emblem dims better than the portrait
            Slash.enabled = false;
            Portrait.color = new Color(.6f, .65f, .7f);
            ShowStats(result?.Run, "Phase reached", result != null ? result.Run.stats.act.ToString() : "");
            Line.Text = "Shake it off. Another round?";
        }

        public void Retry() => Choose(0);
        public void Leave() => Choose(1);
    }
}

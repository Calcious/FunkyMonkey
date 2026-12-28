using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a win. The slash lands across the boss portrait, as it will on the duel board.</summary>
    public sealed class VictoryScreen : ResultScreen
    {
        private const float SlashDelay = .45f, SlashTime = .1f;
        private float time;

        protected override string Title => "Victory";
        protected override string Banner => "banner_big";
        protected override Color TitleColor => Palette.Cream;
        protected override string[] Choices => new[] { "Return to Shrine" };

        public void Show(string bossId, bool firstClear, Action next)
        {
            ShowResult(bossId, next);
            BossCard card = BossCatalog.Find(bossId);
            string text = (card != null ? card.Name : "Your rival") + " has been outplayed.";
            string reward = firstClear ? UiServices.Progress.RewardText(bossId) : "";
            Line.Text = string.IsNullOrEmpty(reward) ? text : text + "\n" + reward;
            time = 0f;
            Slash.enabled = false;
            Slash.type = UnityEngine.UI.Image.Type.Filled;
            Slash.fillMethod = UnityEngine.UI.Image.FillMethod.Vertical;
            Slash.fillOrigin = (int)UnityEngine.UI.Image.OriginVertical.Top;
        }

        protected override void Update()
        {
            base.Update();
            if (!IsOpen) return;
            time += Time.unscaledDeltaTime;
            if (time < SlashDelay) return;
            if (!Slash.enabled) UiSignals.PlaySound(UiSignals.SoundConfirm);
            Slash.enabled = true;
            Slash.fillAmount = Mathf.Clamp01((time - SlashDelay) / SlashTime);
        }
    }
}

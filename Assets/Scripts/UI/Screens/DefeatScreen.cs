using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a loss: straight back into the arena, or home to change the combo first. Quiet, and never slower than the retry button.</summary>
    public sealed class DefeatScreen : ResultScreen
    {
        /// <summary>A calm blue gray, whoever won.</summary>
        private const int Dusk = 0x6E8FA0;

        protected override string Title => "Defeated";
        protected override Color TitleColor => Palette.Cream;
        protected override string[] Choices => new[] { "Retry", "Return to Shrine" };
        protected override string Dance => "idle";
        protected override Color DanceLight => new Color(.78f, .82f, .88f);

        public void Show(DuelResult result, Action retry, Action leave)
        {
            ShowResult(BossCatalog.FunkyId, FinishPlan.For(FinishLevel.Defeat), Dusk, DuelGrade.None, retry, leave);
            Portrait.color = new Color(.6f, .65f, .7f);
            if (result != null) ShowStats(result.Run, "Phase reached", result.Run.stats.act);
            Say("Shake it off. Another round?");
            Begin();
        }

        public void Retry() => Choose(0);
        public void Leave() => Choose(1);
    }
}

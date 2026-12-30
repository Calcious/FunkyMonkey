using System;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a win. The slash lands across the boss portrait, as it will on the duel board.</summary>
    public sealed class VictoryScreen : ResultScreen
    {
        private const float SlashDelay = .45f, SlashTime = .1f, GradeDelay = 1f, GradeTime = .14f;
        private const int GradeScale = 3;
        private RectTransform grade;
        private PixelText note;
        private float time;

        protected override string Title => "Victory";
        protected override string Banner => "banner_big";
        protected override Color TitleColor => Palette.Cream;
        /// <summary>Whatever comes next decides the words; the way there belongs to the scene exit.</summary>
        protected override string[] Choices => new[] { onStage ? "Take the stage" : "Return to Shrine" };
        private bool onStage;

        public void Show(string bossId, bool firstClear, DuelResult result, Action next)
        {
            onStage = EndingDirector.Follows(bossId);   // the last concert follows
            ShowResult(bossId, next);
            BossCard card = BossCatalog.Find(bossId);
            string text = (card != null ? card.Name : "Your rival") + " has been outplayed.";
            string reward = firstClear ? UiServices.Progress.RewardText(bossId) : "";
            Line.Text = string.IsNullOrEmpty(reward) ? text : text + "\n" + reward;
            ShowStats(result?.Run, "Score", result != null ? result.Run.score + " of 100" : "");
            grade = null;
            if (result != null)
            {
                grade = GradeText.Create(Extra, result.Run.grade, UiLayout.Result.Grade, GradeScale);
                DuelRun old = result.PreviousBest;
                string verdict = old == null ? "First record!" : result.NewBest ? "New best run!" : result.NewFastest ? "Fastest win!" : "Best: " + old.grade + "  " + DuelGrading.Clock(old.stats.seconds);
                note = UiKit.Label(Extra, verdict, UiLayout.Result.GradeNote, result.NewBest || result.NewFastest ? Palette.Gold : UiTheme.Dim, TextAlign.Center);
                grade.gameObject.SetActive(false);
                note.enabled = false;
            }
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
            if (grade != null && time >= GradeDelay)
            {
                // The grade is stamped on, a beat after the slash.
                if (!grade.gameObject.activeSelf) { grade.gameObject.SetActive(true); UiSignals.PlaySound(UiSignals.SoundConfirm); }
                float land = UiServices.Settings.ReducedFlashing ? 1f : Mathf.Clamp01((time - GradeDelay) / GradeTime);
                grade.localScale = Vector3.one * Mathf.Lerp(GradeScale * 2f, GradeScale, land);
                note.enabled = land >= 1f;
            }
            Slash.fillAmount = Mathf.Clamp01((time - SlashDelay) / SlashTime);
        }
    }
}

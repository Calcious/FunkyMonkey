using System;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Shown after a win. The better the grade, the bigger the show; the slash lands across the boss portrait, as it will on the duel board.</summary>
    public sealed class VictoryScreen : ResultScreen
    {
        protected override string Title => "Victory";
        protected override Color TitleColor => Palette.Cream;
        /// <summary>Whatever comes next decides the words; the way there belongs to the scene exit.</summary>
        protected override string[] Choices => new[] { onStage ? "Take the stage" : "Return to Shrine" };
        private bool onStage;
        private const float LandsIn = .25f;
        private const int FallsFrom = 14;
        private Image blade, halo;
        private KatanaGlow glow;

        protected override void Build()
        {
            base.Build();
            halo = Floating();
            blade = Floating();
        }

        /// <summary>Behind the title and the panel, so the paper falls in front of it.</summary>
        private Image Floating()
        {
            Image image = UiKit.Node(Frame, "Won").gameObject.AddComponent<Image>();
            image.transform.SetSiblingIndex(Frame.Find("Title").GetSiblingIndex());
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        /// <summary>The katana of a first win. It comes in with the seal on the portrait; without its picture only the words name it.</summary>
        private void ShowKatana(string bossId, bool firstClear)
        {
            Katana katana = firstClear ? Katanas.OfBoss(bossId) : null;
            KatanaPictures pictures = katana != null ? KatanaPictures.Load() : null;
            blade.sprite = pictures != null ? pictures.Find(katana.Art)?.big : null;
            halo.sprite = blade.sprite != null ? pictures.halo : null;
            glow = katana != null ? KatanaGlow.Of(katana.Art) : null;
        }

        protected override void OnDrawn()
        {
            float age = Skipped ? LandsIn : Clock - Scene.Plan.At(FinishCue.FirstWin);
            blade.enabled = blade.sprite != null && age >= 0f;
            halo.enabled = halo.sprite != null && blade.enabled;
            if (!blade.enabled) return;
            UiRect r = UiLayout.Result.Katana;
            float left = 1f - Mathf.Clamp01(age / LandsIn);
            UiKit.Place(blade, new UiRect(r.X, r.Y - Mathf.RoundToInt(FallsFrom * left * left), r.W, r.H));
            if (!halo.enabled) return;
            int w = Mathf.RoundToInt(halo.sprite.rect.width) * 2, h = Mathf.RoundToInt(halo.sprite.rect.height) * 2;
            UiKit.Place(halo, new UiRect(r.X + (r.W - w) / 2, r.Y + (r.H - h) / 2, w, h));
            halo.color = Palette.Alpha(glow.Halo, glow.Strength(Clock, UiServices.Settings.ReducedFlashing) * (1f - left));
        }

        public static FinishLevel LevelOf(DuelGrade grade) =>
            grade == DuelGrade.S ? FinishLevel.S : grade == DuelGrade.A ? FinishLevel.A : grade == DuelGrade.B ? FinishLevel.B : FinishLevel.C;

        /// <summary>What the scroll says.</summary>
        public static string Words(string bossId, string reward)
        {
            BossCard card = BossCatalog.Find(bossId);
            string text = (card != null ? card.Name : "Your rival") + " has been outplayed.";
            return string.IsNullOrEmpty(reward) ? text : text + "\n" + reward;
        }

        public void Show(string bossId, bool firstClear, DuelResult result, Action next)
        {
            onStage = EndingDirector.Follows(bossId);   // the last concert follows
            BossCard card = BossCatalog.Find(bossId);
            DuelGrade grade = result != null ? result.Run.grade : DuelGrade.None;
            bool proud = result != null && (result.NewBest || result.NewFastest);
            ShowResult(bossId, FinishPlan.For(LevelOf(grade), firstClear, proud), card != null ? card.Color : BossCatalog.Shrine.Color, grade, next);
            PortraitName.Text = card != null ? card.ShortName : "";
            Say(Words(bossId, firstClear ? UiServices.Progress.RewardText(bossId) : ""));
            if (result != null)
            {
                ShowStats(result.Run, "Score", result.Run.score, " of 100");
                DuelRun old = result.PreviousBest;
                ShowGrade(grade, old == null ? "First record!" : result.NewBest ? "New best run!" : result.NewFastest ? "Fastest win!" : "Best: " + old.grade + "  " + DuelGrading.Clock(old.stats.seconds), proud);
            }
            else Scene.Medal = FinishLevel.Defeat;
            ShowKatana(bossId, firstClear);
            Begin();
        }
    }
}

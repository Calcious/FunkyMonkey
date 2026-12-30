using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey.UI
{
    /// <summary>Every boss and how the fights went: best run, fastest win, wins and losses, and the last few fights.</summary>
    public sealed class RecordsScreen : UiScreen
    {
        private readonly List<UiControl> rows = new List<UiControl>();
        private RectTransform page;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => rows[0];

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Records");
            UiKit.Panel(Frame, UiLayout.Records.Panel);
            page = UiKit.Group(Frame, "Page", UiLayout.Records.Panel);
            for (int i = 0; i < BossCatalog.Bosses.Length; i++)
            {
                BossCard card = BossCatalog.Bosses[i];
                UiButton b = UiKit.Button(Frame, card.ShortName, UiLayout.Records.List.Row(i, UiLayout.Records.ListStep), () => { });
                b.FocusGained += () => ShowBoss(card);
                rows.Add(b);
            }
            UiKit.LinkColumn(rows);
            UiKit.Prompts(Frame).Add(PromptAction.Navigate, "Browse").Add(PromptAction.Back, "Back", Close);
        }

        protected override void OnOpened()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                DuelRecord record = UiServices.Progress.Record(BossCatalog.Bosses[i].Id);
                ((UiButton)rows[i]).Badge = record != null && record.HasWin ? record.best.grade.ToString() : "-";
            }
            ShowBoss(BossCatalog.Bosses[0]);
        }

        private void ShowBoss(BossCard card)
        {
            UiKit.Clear(page);
            DuelRecord record = UiServices.Progress.Record(card.Id);
            bool fought = record != null && record.Fights > 0;
            UiKit.Icon(page, UiTheme.Portrait(card.Id, 96), UiLayout.Records.Portrait, fought || UiServices.Progress.IsCleared(card.Id) ? Color.white : UiTheme.LockedIcon);
            UiKit.Label(page, card.Name, UiLayout.Records.Name, fought ? UiTheme.Rgb(card.Color) : UiTheme.Dim, TextAlign.Start, TextAlign.Start, true, true);
            if (!fought)
            {
                Text(UiServices.Progress.IsCleared(card.Id) ? "Beaten before records were kept.\nA rematch will set the first one." : "No fights yet.", UiLayout.Records.Empty, UiTheme.Dim);
                return;
            }

            Text("Won " + record.wins + "   Lost " + record.losses, UiLayout.Records.Tally, Palette.Cream);
            if (record.HasWin)
            {
                GradeText.Create(page, record.best.grade, UiLayout.Records.Grade, 2);
                Text("Best run" + (record.best.step > 0 ? "   " + RematchHeat.NameOf(record.best.step) : ""), UiLayout.Records.Best, Palette.Gold);
                DuelStats best = record.best.stats;
                Text(Line(record.best) + "   " + best.flasksRegained + " regained   " + Count(best.perfectDodges, "perfect dodge"), UiLayout.Records.Best.Row(1, UiLayout.Records.LineStep), Palette.Cream);
                Text("Fastest win  " + DuelGrading.Clock(record.fastestSeconds), UiLayout.Records.Best.Row(2, UiLayout.Records.LineStep), Palette.Cream);
            }
            else Text("Not beaten yet", UiLayout.Records.Best, UiTheme.Dim);

            Text("Last fights", UiLayout.Records.Recent, Palette.Gold);
            for (int i = 0; i < record.recent.Count; i++)
            {
                DuelRun run = record.recent[i];
                UiRect r = UiLayout.Records.Recent.Row(i + 1, UiLayout.Records.LineStep);
                Text(run.Won ? run.grade.ToString() : "-", new UiRect(r.X, r.Y, 14, r.H), run.Won ? GradeText.ColorOf(run.grade) : UiTheme.Dim);
                Text(run.Won ? Line(run) : "Lost in phase " + Mathf.Max(1, run.stats.act) + " after " + DuelGrading.Clock(run.stats.seconds), new UiRect(r.X + 20, r.Y, r.W - 20, r.H), run.Won ? Palette.Cream : UiTheme.Dim);
            }
        }

        private static string Line(DuelRun run) => DuelGrading.Clock(run.stats.seconds) + "   " + Count(run.stats.hitsTaken, "hit") + "   " + Count(run.stats.flasksUsed, "flask");
        public static string Count(int n, string thing) => n + " " + thing + (n == 1 ? "" : "s");

        private void Text(string text, UiRect r, Color color) => UiKit.Label(page, text, r, color, TextAlign.Start, TextAlign.Start, wrap: true);

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }
    }

    /// <summary>A grade as a big letter: the headline font enlarged by whole steps, so its pixels stay square.</summary>
    public static class GradeText
    {
        public static Color ColorOf(DuelGrade grade) =>
            grade == DuelGrade.S ? Palette.Gold : grade == DuelGrade.A ? Palette.Magenta : grade == DuelGrade.B ? Palette.BrightTeal : Palette.Cream;

        /// <param name="box">The letter is centred in this box.</param>
        public static RectTransform Create(Transform parent, DuelGrade grade, UiRect box, int scale)
        {
            RectTransform t = UiKit.Node(parent, "Grade");
            UiKit.Place(t, box);
            t.pivot = UiKit.Center;
            t.anchoredPosition = new Vector2(box.X + box.W / 2, -(box.Y + box.H / 2));
            int w = box.W / scale, h = box.H / scale;
            t.sizeDelta = new Vector2(w, h);
            t.localScale = Vector3.one * scale;
            UiKit.Label(t, grade.ToString(), new UiRect(0, 0, w, h), ColorOf(grade), TextAlign.Center, big: true);
            return t;
        }
    }
}

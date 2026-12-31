using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Shared picture for the end of a duel: Funky on his stage, a gilded panel with a portrait and the numbers, a scroll and one or more ways onward.
    /// The timetable (FinishPlan) decides how it comes in; without a show everything is there at once.
    /// </summary>
    public abstract class ResultScreen : UiScreen
    {
        private const float LongestStep = 1f / 15f; // a hitch while loading must not swallow a part of the show

        protected Image Portrait, Slash;
        protected PixelText Line;
        /// <summary>Holds the statistics and the grade; moves with the panel.</summary>
        protected RectTransform Extra;
        protected PixelText PortraitName;
        private readonly List<UiControl> buttons = new List<UiControl>();
        private readonly List<Row> rows = new List<Row>();
        private Action[] actions;
        private FinishView view;
        private FinishDancer dancer;
        private FinishGate gate;
        private PixelText title;
        private RectTransform panel, strip, choices, grade;
        private PixelText verdict;
        private UiPrompts prompts;
        private DuelGrade graded;
        private bool shortLine, wasOpen;
        private int raised, danceFrom;

        /// <summary>One line of the statistics: a number that can count up, and how it is written.</summary>
        private sealed class Row { public PixelText Text; public float Value; public Func<float, string> Write; }

        protected abstract string Title { get; }
        protected abstract Color TitleColor { get; }
        /// <summary>Button texts from top to bottom. The first has the focus.</summary>
        protected abstract string[] Choices { get; }
        /// <summary>What Funky does on his stage.</summary>
        protected virtual string Dance => "victory";
        protected virtual Color DanceLight => Color.white;

        protected FinishScene Scene => view != null ? view.Scene : null;
        /// <summary>Seconds since the screen came up.</summary>
        public float Clock { get; private set; }
        /// <summary>How big its show is.</summary>
        public FinishLevel Level => Scene.Plan.Level;
        /// <summary>The buttons work.</summary>
        public bool CanChoose => IsTop && Ready;
        /// <summary>The player ended the show early.</summary>
        public bool Skipped => gate != null && gate.Skipped;

        protected override int Order => 30;
        // Attack mashing must not skip the result. With a show, the gate decides instead.
        protected override float InputGuard => gate == null ? FinishGate.Guard : gate.Open ? 0f : float.PositiveInfinity;
        protected override UiControl DefaultFocus => buttons[0];

        protected override void OnDestroy() { dancer?.Destroy(); base.OnDestroy(); }

        protected override void Build()
        {
            RectTransform behind = UiKit.Group(Frame, "Behind", UiLayout.Full);
            dancer = new FinishDancer(Frame);

            RectTransform sign = UiKit.Node(Frame, "Title");
            UiRect b = UiLayout.Result.Banner;
            int w = b.W / 2, h = b.H / 2 + 1;       // even sizes, so every scale lands on whole pixels
            UiKit.Place(sign, new UiRect(b.X, b.Y, w, h));
            sign.pivot = UiKit.Center;
            title = UiKit.Label(sign, Title, new UiRect(0, 0, w, h), TitleColor, TextAlign.Center, big: true);

            panel = UiKit.Group(Frame, "Panel", UiLayout.Full);
            Portrait = UiKit.Icon(panel, "icon_funky_96", UiLayout.Result.Portrait);
            Slash = UiKit.Icon(panel, "slash_big", UiLayout.Result.Portrait);
            PortraitName = UiKit.Label(panel, "", UiLayout.Result.PortraitName, Palette.Cream, TextAlign.Center);
            Extra = UiKit.Group(panel, "Stats", UiLayout.Full);

            strip = UiKit.Group(Frame, "Strip", UiLayout.Full);
            Line = UiKit.Label(strip, "", UiLayout.Result.Line, Palette.Cream, TextAlign.Center, wrap: true);

            choices = UiKit.Group(Frame, "Choices", UiLayout.Full);
            string[] names = Choices;
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                UiRect r = names.Length == 1 ? UiLayout.Result.Button : UiLayout.Result.FirstOfTwo.Row(i, UiLayout.Result.ButtonStep);
                buttons.Add(UiKit.Button(choices, names[i], r, () => Choose(index), true));
            }
            if (buttons.Count > 1) UiKit.LinkColumn(buttons); else buttons[0].Link(null, null, null, null);
            RectTransform before = UiKit.Group(Frame, "Before", UiLayout.Full);
            prompts = UiKit.Prompts(Frame);
            view = FinishView.Create(Root, behind, before);
        }

        /// <param name="color">0xRRGGBB that tints lacquer, light and paper.</param>
        /// <param name="next">One action per entry in Choices.</param>
        protected void ShowResult(string pictureId, FinishPlan plan, int color, DuelGrade result, params Action[] next)
        {
            gate = plan.Ready > 0f ? new FinishGate(plan.Ready) : null;
            Open();
            actions = next;
            graded = result;
            Clock = 0f;
            raised = 0;
            wasOpen = gate == null;
            grade = null; verdict = null;
            rows.Clear();
            UiKit.Clear(Extra);
            UiKit.SetIcon(Portrait, UiTheme.Portrait(pictureId, 96), UiLayout.Result.Portrait);
            PortraitName.Text = "";
            Slash.enabled = false;
            Slash.type = Image.Type.Filled;
            Slash.fillMethod = Image.FillMethod.Vertical;
            Slash.fillOrigin = (int)Image.OriginVertical.Top;
            view.Begin(plan, color);
            danceFrom = plan.Level == FinishLevel.B ? FinishDancer.Airborne : plan.Level < FinishLevel.B ? FinishDancer.Standing : 0;
            dancer.Dress(Dance, DanceLight);
            choices.gameObject.SetActive(wasOpen);
            prompts.Clear();
            prompts.Add(PromptAction.Confirm, wasOpen ? "Select" : "Skip");
        }

        /// <summary>The words on the scroll. A short line gets a low scroll, and a single button moves up to it.</summary>
        protected void Say(string text)
        {
            Line.Text = text;
            shortLine = buttons.Count > 1 || UiTheme.Body.MeasureHeight(text, UiLayout.Result.ShortLine.W) <= UiLayout.Result.ShortLine.H;
            UiKit.Place(Line, shortLine ? UiLayout.Result.ShortLine : UiLayout.Result.Line);
            if (buttons.Count == 1) UiKit.Place(buttons[0], shortLine ? UiLayout.Result.ShortButton : UiLayout.Result.Button);
        }

        /// <summary>Time, hits, flasks and dodges of the fight, plus one line of the screen's own.</summary>
        protected void ShowStats(DuelRun run, string lastName, int lastValue, string lastEnd = "")
        {
            if (run == null) return;
            Add("Time", run.stats.seconds, DuelGrading.Clock);
            Add("Hits taken", run.stats.hitsTaken);
            Add("Perfect dodges", run.stats.perfectDodges);
            Add("Flasks used", run.stats.flasksUsed);
            Add("Flasks regained", run.stats.flasksRegained);
            Add(lastName, lastValue, v => Mathf.RoundToInt(v) + lastEnd);
        }

        private void Add(string name, float value, Func<float, string> write = null)
        {
            write = write ?? (v => Mathf.RoundToInt(v).ToString());
            UiKit.Label(Extra, name, UiLayout.Result.Stat.Row(rows.Count, UiLayout.Result.StatStep), UiTheme.Dim);
            PixelText text = UiKit.Label(Extra, write(value), UiLayout.Result.StatValue.Row(rows.Count, UiLayout.Result.StatStep), Palette.Cream);
            rows.Add(new Row { Text = text, Value = value, Write = write });
        }

        /// <summary>The letter on the medal, and a short verdict below it.</summary>
        protected void ShowGrade(DuelGrade letter, string note = "", bool proud = false)
        {
            grade = GradeText.Create(Extra, letter, UiLayout.Result.Grade, 3);
            verdict = UiKit.Label(Extra, note, UiLayout.Result.GradeNote, proud ? Palette.Cream : UiTheme.Dim, TextAlign.Center);
        }

        /// <summary>After every picture of the show, for what only one screen has.</summary>
        protected virtual void OnDrawn() { }

        /// <summary>Everything has been said: shows the first moment.</summary>
        protected void Begin() => Draw(true);

        protected override void Update()
        {
            if (IsOpen && Scene != null)
            {
                Clock += Mathf.Min(Time.unscaledDeltaTime, LongestStep);
                bool skipped = Skipped;
                gate?.Step(Clock, IsTop && UiInput.AnyPress);
                RaiseCues(!skipped && Skipped);
                if (!wasOpen && gate.Open)
                {
                    wasOpen = true;
                    choices.gameObject.SetActive(true);
                    prompts.Clear();
                    prompts.Add(PromptAction.Confirm, "Select");
                    Cue(FinishCue.Ready, 0);
                }
                Draw(!skipped && Skipped);
            }
            base.Update();
        }

        private void RaiseCues(bool justSkipped)
        {
            IReadOnlyList<FinishBeat> beats = Scene.Plan.Beats;
            if (justSkipped) { raised = beats.Count; Cue(FinishCue.Skipped, 0); }
            for (; raised < beats.Count && beats[raised].At <= Clock; raised++)
                if (beats[raised].Cue != FinishCue.Ready) Cue(beats[raised].Cue, beats[raised].Index);
        }

        private void Cue(FinishCue cue, int index)
        {
            if (UiSignals.FinishCued != null) UiSignals.FinishCued(cue, graded, index);
            else if (cue == FinishCue.Slash || cue == FinishCue.Grade) UiSignals.PlaySound(UiSignals.SoundConfirm); // nobody plays the show yet
        }

        /// <summary>Moves the texts and Funky to where the scene has them.</summary>
        private void Draw(bool now)
        {
            FinishScene s = Scene;
            view.Show(Clock, Skipped, shortLine, now);
            s.Shake(UiServices.Settings.ShakeStrength, out int x, out int y);
            Frame.anchoredPosition = new Vector2(x, -y);

            UiRect b = UiLayout.Result.Banner;
            title.enabled = s.TitleShown;
            RectTransform sign = (RectTransform)title.transform.parent;
            sign.anchoredPosition = new Vector2(b.X + b.W / 2, -(b.Y + b.H / 2 + s.TitleY));
            sign.localScale = Vector3.one * s.TitleScale;
            panel.anchoredPosition = new Vector2(s.PanelX, 0f);
            strip.anchoredPosition = new Vector2(0f, -s.StripY);
            dancer.Pose(Dance == "victory" ? s.FunkyClock : Clock, danceFrom, Dance == "victory", s.FunkyUp);

            Slash.enabled = s.SlashShare > 0f;
            Slash.fillAmount = s.SlashShare;
            for (int i = 0; i < rows.Count; i++)
            {
                float done = s.Counted(i, rows.Count);
                rows[i].Text.enabled = done > 0f;
                if (done > 0f) rows[i].Text.Text = rows[i].Write(rows[i].Value * done);
            }
            OnDrawn();
            if (grade == null) return;
            bool still = s.Plan.Level == FinishLevel.Plain;
            grade.gameObject.SetActive(still || s.GradeShown);
            grade.localScale = Vector3.one * (still ? 3 : s.GradeScale);
            verdict.enabled = still || s.VerdictShown;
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

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>What changed in each update, read from Resources/PatchNotes.txt. Versions left, scrolling notes right.</summary>
    public sealed class PatchNotesScreen : UiScreen
    {
        private const string SeenKey = "ui.patchNotesSeen", FileName = "PatchNotes";
        private const float StickSpeed = 260f; // canvas pixels per second
        private const int Unset = -2;
        private static List<PatchVersion> versions;

        private readonly ListWindow window = new ListWindow(UiLayout.Patch.ListRows);
        private readonly List<UiButton> rows = new List<UiButton>();
        private RectTransform content;
        private NotesPane pane;
        private UiScrollbar listBar, notesBar;
        private int current, contentHeight, shown = Unset;
        private float scroll;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => Versions.Count > 0 ? rows[Mathf.Max(0, current - window.Offset)] : null;

        private static List<PatchVersion> Versions
        {
            get
            {
                if (versions != null) return versions;
                var file = Resources.Load<TextAsset>(FileName);
                return versions = PatchNotesParser.Parse(file != null ? file.text : null);
            }
        }

        /// <summary>True until the newest version has been opened once on this computer.</summary>
        public static bool HasUnread => Versions.Count > 0 && PlayerPrefs.GetString(SeenKey, "") != Versions[0].Number;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => versions = null;

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Patch Notes");

            pane = UiKit.Group(Frame, "Notes", UiLayout.Patch.Panel).gameObject.AddComponent<NotesPane>();
            pane.Build(UiLayout.Patch.Panel);
            pane.MoveOverride = OnPaneMove;
            RectTransform view = UiKit.Group(Frame, "View", UiLayout.Patch.View);
            view.gameObject.AddComponent<RectMask2D>();
            content = UiKit.Group(view, "Content", new UiRect(0, 0, UiLayout.Patch.View.W, UiLayout.Patch.View.H));
            notesBar = UiScrollbar.Create(Frame, UiLayout.Patch.Bar);
            listBar = UiScrollbar.Create(Frame, UiLayout.Patch.ListBar);

            for (int i = 0; i < Mathf.Min(window.Rows, Versions.Count); i++)
            {
                int row = i;
                UiButton b = UiKit.Button(Frame, "", UiLayout.Patch.List.Row(i, UiLayout.Patch.ListStep), () => Focus(pane));
                b.FocusGained += () => Show(window.At(row));
                b.MoveOverride = direction => PushList(row, direction);
                rows.Add(b);
            }
            for (int i = 0; i < rows.Count; i++) rows[i].Link(rows[Mathf.Max(0, i - 1)], rows[Mathf.Min(rows.Count - 1, i + 1)], null, pane);

            UiPrompts prompts = UiKit.Prompts(Frame);
            if (Versions.Count > 0) prompts.Add(PromptAction.Navigate, "Browse").Add(PromptAction.Confirm, "Read");
            prompts.Add(PromptAction.Back, "Back", Close);
        }

        protected override void OnOpened()
        {
            window.Reset(Versions.Count);
            shown = Unset;
            DrawList();
            Show(Versions.Count > 0 ? 0 : -1);
        }

        private void DrawList()
        {
            for (int i = 0; i < rows.Count; i++) rows[i].Text = RowText(Versions[window.At(i)]);
            listBar.Set(window.Offset, window.Rows, window.Count);
        }

        // The date goes in only when it fits beside the number.
        private static string RowText(PatchVersion v)
        {
            string full = v.Number + "  " + v.Date;
            return v.Date.Length > 0 && UiTheme.Body.Measure(full) <= UiLayout.Patch.List.W - 30 ? full : v.Number;
        }

        private bool PushList(int row, MoveDirection direction)
        {
            int by = direction == MoveDirection.Up && row == 0 ? -1 : direction == MoveDirection.Down && row == rows.Count - 1 ? 1 : 0;
            if (by == 0 || !window.Scroll(by)) return false;
            DrawList();
            Show(window.At(row));
            UiSignals.PlaySound(UiSignals.SoundMove);
            return true;
        }

        private bool OnPaneMove(MoveDirection direction)
        {
            if (direction == MoveDirection.Left) { if (rows.Count > 0) Focus(rows[window.Reveal(current)]); }
            else if (direction == MoveDirection.Up) ScrollNotes(-UiLayout.Patch.ScrollStep);
            else if (direction == MoveDirection.Down) ScrollNotes(UiLayout.Patch.ScrollStep);
            return true;
        }

        private void Show(int index)
        {
            if (index == shown) return; // coming back to the list keeps the reading position
            shown = index;
            current = Mathf.Max(0, index);
            UiKit.Clear(content);
            contentHeight = 0;
            if (index < 0) Write("No patch notes here right now.\nThe game itself is ready to play!", Palette.Cream, 0, 0);
            else
            {
                WriteVersion(Versions[index]);
                if (index == 0 && HasUnread) { PlayerPrefs.SetString(SeenKey, Versions[0].Number); PlayerPrefs.Save(); }
            }
            scroll = 0f;
            ScrollNotes(0f);
        }

        private void WriteVersion(PatchVersion v)
        {
            Write(v.Title.Length > 0 ? v.Title : "Update " + v.Number, Palette.Gold, 0, 8, true);
            if (v.Date.Length > 0) Write("Version " + v.Number + "  -  " + v.Date, UiTheme.Dim, 0, 8);
            if (v.Summary.Length > 0) Write(v.Summary, Palette.Cream, 0, 4);
            if (v.Sections.Count == 0 && v.Summary.Length == 0) Write("No details were written for this one.", Palette.Cream, 0, 0);
            foreach (PatchSection s in v.Sections)
            {
                contentHeight += 10;
                if (s.Title.Length > 0) Write(s.Title, Palette.Gold, 0, 6);
                foreach (string bullet in s.Bullets)
                {
                    UiKit.Img(content, "white", new UiRect(2, contentHeight + 3, 3, 3), Palette.Magenta);
                    Write(bullet, Palette.Cream, UiLayout.Patch.BulletIndent, 7);
                }
            }
        }

        private void Write(string text, Color color, int indent, int gapAfter, bool big = false)
        {
            PixelFont font = big ? UiTheme.Display : UiTheme.Body;
            int width = UiLayout.Patch.View.W - indent - 2, height = font.MeasureHeight(text, width);
            // Two spare rows keep descenders and the shadow inside the measured height of the last line.
            UiKit.Label(content, text, new UiRect(indent, contentHeight, width, height + 2), color, TextAlign.Start, TextAlign.Start, big, true);
            contentHeight += height + 2 + gapAfter;
        }

        private void ScrollNotes(float by)
        {
            int view = UiLayout.Patch.View.H;
            scroll = Mathf.Clamp(scroll + by, 0f, Mathf.Max(0, contentHeight - view));
            content.anchoredPosition = new Vector2(0f, Mathf.Round(scroll));
            notesBar.Set(Mathf.RoundToInt(scroll), view, contentHeight);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsTop || !Ready) return;
            float wheel = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0f;
            if (wheel != 0f) OnWheel(wheel > 0f ? -1 : 1);
            float stick = Gamepad.current != null ? Gamepad.current.rightStick.ReadValue().y : 0f;
            if (Mathf.Abs(stick) > .3f) ScrollNotes(-stick * StickSpeed * Time.unscaledDeltaTime);
        }

        // Over a list longer than its rows the wheel moves the list; everywhere else it scrolls the notes.
        private void OnWheel(int by)
        {
            int row = window.MaxOffset > 0 ? rows.FindIndex(r => r.Focused) : -1;
            if (row < 0) { ScrollNotes(by * UiLayout.Patch.ScrollStep); return; }
            if (!window.Scroll(by)) return;
            DrawList();
            Show(window.At(row));
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (pane.Focused && rows.Count > 0 && !UiInput.PointerLast) Focus(rows[window.Reveal(current)]); else Close();
        }

        /// <summary>The right-hand panel. It takes focus so up and down can scroll it.</summary>
        private sealed class NotesPane : UiControl
        {
            private Image body;
            public void Build(UiRect r)
            {
                AddHitArea();
                body = UiKit.Img(transform, "panel_teal", new UiRect(0, 0, r.W, r.H));
            }
            protected override void Confirm() { }
            protected override void Refresh() { if (body != null) body.sprite = UiTheme.Get(Focused ? "portrait_frame" : "panel_teal"); }
        }
    }
}

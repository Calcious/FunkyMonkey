using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Every word the game uses in its own way, in groups, with a short explanation beside the list.</summary>
    public sealed class GlossaryScreen : UiScreen
    {
        private readonly List<TermRow> rows = new List<TermRow>();
        private readonly List<Image> steps = new List<Image>();
        private readonly ListWindow window = new ListWindow(UiLayout.Glossary.Rows);
        private UiScrollbar scrollbar;
        private PixelText group, nameText, text;
        private UiTerms terms;
        private Image picture;
        private int current = 1;

        protected override int Order => 56; // may open from Controls
        protected override UiControl DefaultFocus => rows[window.Reveal(current)];
        /// <summary>The term being explained.</summary>
        public Term Current => GlossaryPages.All[current].Term;

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Glossary");
            for (int i = 0; i < UiLayout.Glossary.Rows; i++)
            {
                int row = i;
                UiRect r = UiLayout.Glossary.Row.Row(i, UiLayout.Glossary.RowStep);
                var line = UiKit.Group(Frame, "Term " + i, r).gameObject.AddComponent<TermRow>();
                line.Build(r);
                line.FocusGained += () => { if (window.At(row) >= 0 && GlossaryPages.All[window.At(row)].Term != null) { current = window.At(row); Describe(); } };
                line.MoveOverride = Move;
                line.ConfirmSound = null;
                rows.Add(line);
            }
            scrollbar = UiScrollbar.Create(Frame, UiLayout.Glossary.Bar);
            UiKit.Panel(Frame, UiLayout.Glossary.Panel);
            RectTransform about = UiKit.Group(Frame, "About", UiLayout.Glossary.Panel);
            group = UiKit.Label(about, "", UiLayout.Glossary.Group, UiTheme.Dim);
            nameText = UiKit.Label(about, "", UiLayout.Glossary.Name, Palette.Gold, big: true);
            text = UiTerms.On(UiKit.Label(about, "", UiLayout.Glossary.Text, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true));
            terms = text.GetComponent<UiTerms>();
            picture = UiKit.Icon(about, "relic_poison_48", UiLayout.Glossary.Picture);
            for (int i = 0; i < 5; i++)
            {
                UiRect r = UiLayout.Glossary.Step.Column(i, UiLayout.Glossary.StepStep);
                steps.Add(UiKit.Img(about, "tab_white", r));
                UiKit.Label(steps[i].transform, ((ComboSlot)i).ToString(), new UiRect(0, 0, r.W, r.H), Palette.Cream, TextAlign.Center);
            }
            UiKit.Label(Frame, "These words light up in descriptions all over the menus. Rest the pointer on one to read about it there.", UiLayout.Glossary.Hint, UiTheme.Dim, TextAlign.Start, TextAlign.Start, wrap: true);
            UiKit.Prompts(Frame).Add(PromptAction.Navigate, "Browse").Add(PromptAction.Terms, "Explain", NextTerm).Add(PromptAction.Back, "Back", OnBack);
        }

        protected override void OnOpened()
        {
            current = 1;
            window.Reset(GlossaryPages.All.Length);
            ShowList();
            Describe();
        }

        /// <summary>Up and down go from term to term, left and right from group to group.</summary>
        private bool Move(MoveDirection direction)
        {
            bool along = direction == MoveDirection.Up || direction == MoveDirection.Down;
            int by = direction == MoveDirection.Up || direction == MoveDirection.Left ? -1 : 1;
            Select(along ? GlossaryPages.Next(current, by) : GlossaryPages.NextGroup(current, by));
            UiSignals.PlaySound(UiSignals.SoundMove);
            return true;
        }

        private void Select(int entry)
        {
            current = entry;
            if (GlossaryPages.All[entry - 1].Term == null) window.Reveal(entry - 1); // its heading comes along
            int row = window.Reveal(entry);
            ShowList();
            Describe();
            Focus(rows[row]);
        }

        private void ShowList()
        {
            for (int i = 0; i < rows.Count; i++) rows[i].Show(GlossaryPages.All[window.At(i)]);
            scrollbar.Set(window.Offset, window.Rows, window.Count);
        }

        private void Describe()
        {
            Term term = Current;
            group.Text = Glossary.Title(term.Group);
            nameText.Text = term.Name;
            terms.Without = term;
            text.Text = term.Text;
            string art = GlossaryPages.Picture(term);
            picture.enabled = art != null;
            if (art != null) UiKit.SetIcon(picture, UiTheme.Get(art), UiLayout.Glossary.Picture);
            int step = GlossaryPages.StepOf(term);
            for (int i = 0; i < steps.Count; i++)
            {
                steps[i].gameObject.SetActive(step >= 0);
                steps[i].color = i == step ? Palette.Magenta : Palette.DeepTeal;
            }
        }

        protected override void Update()
        {
            base.Update();
            if (!IsTop || !Ready) return;
            float wheel = UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y : 0f;
            if (wheel == 0f || !window.Scroll(wheel > 0f ? -3 : 3)) return;
            ShowList();
            // The focus stays where the pointer is, on whatever term is there now.
            int focused = Mathf.Max(0, rows.FindIndex(r => r.Focused)), entry = window.At(focused);
            Select(GlossaryPages.All[entry].Term != null ? entry : GlossaryPages.Next(entry, 1));
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        /// <summary>One line of the list: a term, or a heading that cannot be chosen.</summary>
        private sealed class TermRow : UiControl
        {
            private Image body, line;
            private PixelText label;
            private UiRect size;
            private bool heading;

            public void Build(UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "row_idle", new UiRect(0, 0, r.W, r.H));
                line = UiKit.Img(transform, "white", new UiRect(2, r.H - 2, r.W - 8, 1), Palette.Alpha(Palette.Gold, .5f));
                label = UiKit.Label(transform, "", new UiRect(18, 0, r.W - 24, r.H), Palette.Cream);
                Refresh();
            }

            public void Show(GlossaryPages.Entry entry)
            {
                heading = entry.Term == null;
                label.Text = heading ? Glossary.Title(entry.Group) : entry.Term.Name;
                targetGraphic.raycastTarget = !heading;
                Refresh();
            }

            protected override void Refresh()
            {
                if (label == null) return;
                body.enabled = !heading;
                line.enabled = heading;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "row_focus" : "row_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? 8 : 0), size.H + (Focused ? 2 : 0)));
                UiKit.Place(label, new UiRect(heading ? 2 : 18, 0, size.W - 24, size.H));
                label.color = heading ? Palette.Gold : Palette.Cream;
            }
        }
    }
}

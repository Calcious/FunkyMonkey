using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>Chooses the keyword the loadout list is limited to: every glossary term that moves use, with its meaning.</summary>
    public sealed class KeywordScreen : UiScreen
    {
        private readonly List<KeywordCell> cells = new List<KeywordCell>();
        private PixelText text, count;
        private Action<Term> chosen;
        private List<(Term term, int owned, int all)> terms;

        protected override int Order => 51; // opens from the loadout
        protected override float FadeTime => .06f;
        protected override UiControl DefaultFocus => cells[0];

        /// <param name="onChosen">Not called when the player goes back.</param>
        public void Show(Action<Term> onChosen)
        {
            chosen = onChosen;
            Open();
        }

        protected override void Build()
        {
            UiKit.Fill(Root, Palette.Alpha(Palette.Ink, .6f));
            Frame.SetAsLastSibling();
            UiKit.Panel(Frame, UiLayout.Keywords.Panel);
            RectTransform panel = UiKit.Group(Frame, "Keywords", UiLayout.Keywords.Panel);
            UiKit.Label(panel, "Show only moves with", UiLayout.Keywords.Title, Palette.Gold);
            for (int i = 0; i < UiLayout.Keywords.Columns * UiLayout.Keywords.Rows; i++) cells.Add(BuildCell(panel, i));
            text = UiKit.Label(panel, "", UiLayout.Keywords.Text, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            count = UiKit.Label(panel, "", UiLayout.Keywords.Count, UiTheme.Dim);
            UiKit.Fill(UiKit.Group(Frame, "Footer", new UiRect(0, UiLayout.Footer.Y - 2, 640, 26)), Palette.Ink); // the loadout's own prompts do not count now
            UiKit.Prompts(Frame).Add(PromptAction.Confirm, "Choose").Add(PromptAction.Back, "Back", OnBack);
        }

        private KeywordCell BuildCell(Transform panel, int index)
        {
            UiRect r = UiLayout.Keywords.Cell(index);
            var cell = UiKit.Group(panel, "Keyword " + index, r).gameObject.AddComponent<KeywordCell>();
            cell.Build(r);
            cell.FocusGained += () => Describe(index);
            cell.Submitted += () => { Term term = terms[index].term; Close(); chosen?.Invoke(term); };
            return cell;
        }

        protected override void OnOpened()
        {
            terms = LoadoutList.KeywordsInUse(UiServices.Loadout);
            int shown = Mathf.Min(cells.Count, terms.Count), columns = UiLayout.Keywords.Columns;
            for (int i = 0; i < cells.Count; i++)
            {
                cells[i].gameObject.SetActive(i < shown);
                if (i >= shown) continue;
                cells[i].Show(terms[i].term.Name, terms[i].owned > 0);
                cells[i].Link(i >= columns ? cells[i - columns] : null, i + columns < shown ? cells[i + columns] : i / columns < (shown - 1) / columns ? cells[shown - 1] : null,
                    i % columns > 0 ? cells[i - 1] : null, i % columns < columns - 1 && i + 1 < shown ? cells[i + 1] : null);
            }
            Describe(0);
        }

        private void Describe(int index)
        {
            var (term, owned, all) = terms[index];
            text.Text = term.Text;
            count.Text = owned == all ? all + (all == 1 ? " move uses it, and you know it" : " moves use it, and you know them all") : "You know " + owned + " of the " + all + (all == 1 ? " move" : " moves") + " that use it";
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            Close();
        }

        protected override void Update()
        {
            base.Update();
            if (IsTop && Ready && UiInput.TakeFilter()) OnBack(); // the button that opened it
        }

        private sealed class KeywordCell : UiControl
        {
            private Image body;
            private PixelText label;
            private bool known;

            public void Build(UiRect r)
            {
                AddHitArea();
                body = UiKit.Img(transform, "row_idle", new UiRect(0, 0, r.W, r.H));
                label = UiKit.Label(transform, "", new UiRect(0, -1, r.W, r.H), Palette.Cream, TextAlign.Center);
                Refresh();
            }

            /// <param name="isKnown">Funky has at least one such move.</param>
            public void Show(string word, bool isKnown) { label.Text = word; known = isKnown; Refresh(); }

            protected override void Refresh()
            {
                if (label == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "row_focus" : "row_idle"));
                label.color = known ? Focused ? Palette.Gold : Palette.Cream : UiTheme.Dim;
            }
        }
    }
}

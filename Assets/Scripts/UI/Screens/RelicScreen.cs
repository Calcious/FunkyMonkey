using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Relics: what each one does, the challenge that unlocks it and how far along the player is. Up to three can be
    /// equipped at the Shrine; elsewhere the screen only shows them.
    /// </summary>
    public sealed class RelicScreen : UiScreen
    {
        private readonly List<UiControl> rows = new List<UiControl>();
        private readonly ListWindow window = new ListWindow(UiLayout.Relics.Rows);
        private readonly List<Image> sockets = new List<Image>();
        private PixelText readOnlyText, slotsTitle, nameText, state, gain, cost, goal, count;
        private Image icon;
        private UiBar bar;
        private UiScrollbar scrollbar;
        private UiPrompts prompts;
        private int current;
        private bool readOnly;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => rows[current - window.Offset];
        /// <summary>The relic being described, as an index into Relics.All.</summary>
        public int Current => current;

        /// <param name="viewOnly">True outside the Shrine.</param>
        public void Show(bool viewOnly)
        {
            readOnly = viewOnly;
            current = 0;
            Open();
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Relics");
            readOnlyText = UiKit.Label(Frame, "View only. Change relics at the Shrine.", new UiRect(360, 18, 264, 16), Palette.Gold, TextAlign.End);
            for (int i = 0; i < Mathf.Min(UiLayout.Relics.Rows, Relics.All.Length); i++) rows.Add(BuildRow(i));
            UiKit.LinkColumn(rows);
            scrollbar = UiScrollbar.Create(Frame, UiLayout.Relics.ListBar);

            slotsTitle = UiKit.Label(Frame, "", UiLayout.Relics.SlotsTitle, Palette.Gold);
            for (int i = 0; i < Relics.Slots; i++)
            {
                UiRect r = UiLayout.Relics.Slot.Column(i, UiLayout.Relics.SlotStep);
                UiKit.Img(Frame, "cell_idle", r);
                sockets.Add(UiKit.Icon(Frame, "lock_steel", r));
            }

            UiKit.Panel(Frame, UiLayout.Relics.Panel);
            RectTransform about = UiKit.Group(Frame, "About", UiLayout.Relics.Panel);
            icon = UiKit.Icon(about, Relics.All[0].Icon + "_96", UiLayout.Relics.Icon);
            nameText = UiKit.Label(about, "", UiLayout.Relics.Name, Palette.Gold, TextAlign.Start, TextAlign.Center, true, true);
            state = UiKit.Label(about, "", UiLayout.Relics.State, Palette.Cream);
            gain = UiTerms.On(UiKit.Label(about, "", UiLayout.Relics.Gain, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true));
            cost = UiTerms.On(UiKit.Label(about, "", UiLayout.Relics.Cost, Palette.Ember, TextAlign.Start, TextAlign.Start, wrap: true));
            UiKit.Label(about, "How to unlock", UiLayout.Relics.GoalTitle, Palette.Gold);
            goal = UiTerms.On(UiKit.Label(about, "", UiLayout.Relics.Goal, Palette.Cream));
            bar = UiBar.Create(about, UiLayout.Relics.Bar, "bar_frame", Palette.Gold);
            count = UiKit.Label(about, "", UiLayout.Relics.Count, Palette.Cream, TextAlign.End);
            prompts = UiKit.Prompts(Frame);
        }

        private UiControl BuildRow(int index)
        {
            UiRect r = UiLayout.Relics.Row.Row(index, UiLayout.Relics.RowStep);
            var row = UiKit.Group(Frame, "Relic " + index, r).gameObject.AddComponent<RelicRow>();
            row.Build(r);
            row.FocusGained += () => { current = window.At(index); Describe(); };
            row.Submitted += () => Toggle(window.At(index));
            row.MoveOverride = direction => Push(index, direction);
            return row;
        }

        protected override void OnOpened()
        {
            readOnlyText.enabled = readOnly;
            window.Reset(Relics.All.Length);
            Refresh();
        }

        /// <summary>At the first or last row the list moves under the focus; at the very end it starts over.</summary>
        private bool Push(int row, MoveDirection direction)
        {
            int by = direction == MoveDirection.Up && row == 0 ? -1 : direction == MoveDirection.Down && row == rows.Count - 1 ? 1 : 0;
            if (by == 0 || window.Count <= window.Rows) return false;
            if (ScrollList(by)) return true;
            window.Scroll(-by * window.Count);
            Refresh();
            Focus(rows[by > 0 ? 0 : rows.Count - 1]);
            UiSignals.PlaySound(UiSignals.SoundMove);
            return true;
        }

        private bool ScrollList(int by)
        {
            if (!window.Scroll(by)) return false;
            int focused = rows.FindIndex(r => r.Focused);
            current = window.At(focused >= 0 ? focused : Mathf.Clamp(current - window.Offset, 0, rows.Count - 1));
            Refresh();
            UiSignals.PlaySound(UiSignals.SoundMove);
            return true;
        }

        protected override void Update()
        {
            base.Update();
            if (!IsTop || !Ready) return;
            float wheel = UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y : 0f;
            if (wheel != 0f) ScrollList(wheel > 0f ? -1 : 1);
        }

        private void Toggle(int index)
        {
            RelicView view = UiServices.Relics.Relics[index];
            if (readOnly || !view.Unlocked) return;
            if (UiServices.Relics.Toggle(view.Relic.Id)) { Refresh(); return; }
            UiSignals.PlaySound(UiSignals.SoundDenied);
            state.Text = "Take one off first";
        }

        private void Refresh()
        {
            IReadOnlyList<RelicView> relics = UiServices.Relics.Relics;
            for (int i = 0; i < rows.Count; i++) ((RelicRow)rows[i]).Show(relics[window.At(i)], readOnly);
            scrollbar.Set(window.Offset, window.Rows, window.Count);
            IReadOnlyList<string> worn = UiServices.Relics.Worn;
            slotsTitle.Text = "Equipped " + worn.Count + " of " + Relics.Slots;
            for (int i = 0; i < sockets.Count; i++)
            {
                bool filled = i < worn.Count;
                sockets[i].gameObject.SetActive(filled);
                if (filled) UiKit.SetIcon(sockets[i], UiTheme.Get(Relics.Find(worn[i]).Icon + "_48"), UiLayout.Relics.Slot.Column(i, UiLayout.Relics.SlotStep));
            }
            Describe();
        }

        private void Describe()
        {
            RelicView view = UiServices.Relics.Relics[current];
            RelicDefinition relic = view.Relic;
            UiKit.SetIcon(icon, UiTheme.Get(relic.Icon + "_96"), UiLayout.Relics.Icon);
            icon.color = view.Unlocked ? Color.white : UiTheme.LockedIcon;
            nameText.Text = relic.Name;
            nameText.color = view.Unlocked ? Palette.Gold : UiTheme.Dim;
            state.Text = !view.Unlocked ? "Locked" : view.Equipped ? "Equipped" : "Unlocked";
            state.color = view.Equipped ? Palette.BrightTeal : view.Unlocked ? Palette.Cream : UiTheme.Dim;
            gain.Text = "+ " + relic.Gain;
            cost.Text = "- " + relic.Cost;
            goal.Text = relic.Condition;
            int done = view.Unlocked ? relic.Target : Mathf.Min(view.Progress, relic.Target);
            bar.Set((float)done / relic.Target, true);
            count.Text = done + " / " + relic.Target;

            prompts.Clear();
            if (!readOnly && view.Unlocked) prompts.Add(PromptAction.Confirm, view.Equipped ? "Take off" : "Equip");
            prompts.Add(PromptAction.Terms, "Explain", NextTerm);
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); Close(); }

        /// <summary>One relic in the list: icon, name and whether it is locked, unlocked or equipped.</summary>
        private sealed class RelicRow : UiControl
        {
            private Image body, icon, padlock;
            private PixelText label, side;
            private UiRect size;
            private bool unearned;

            public void Build(UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "row_idle", new UiRect(0, 0, r.W, r.H));
                icon = UiKit.Icon(transform, Relics.All[0].Icon + "_15", new UiRect(12, 0, UiLayout.Relics.RowIcon, r.H));
                label = UiKit.Label(transform, "", new UiRect(36, 0, 150, r.H), Palette.Cream);
                side = UiKit.Label(transform, "", new UiRect(0, 0, r.W - 14, r.H), UiTheme.Dim, TextAlign.End);
                padlock = UiKit.Icon(transform, "lock_steel", new UiRect(r.W - 88, 0, 14, r.H));
                Refresh();
            }

            public void Show(RelicView view, bool readOnly)
            {
                unearned = !view.Unlocked;
                icon.sprite = UiTheme.Get(view.Relic.Icon + "_15");
                icon.color = unearned ? UiTheme.LockedIcon : Color.white;
                padlock.enabled = unearned;
                label.Text = view.Relic.Name;
                side.Text = unearned ? Mathf.Min(view.Progress, view.Relic.Target) + " / " + view.Relic.Target : view.Equipped ? "Equipped" : "";
                side.color = view.Equipped ? Palette.Gold : UiTheme.Dim;
                UiKit.SetIcon(padlock, padlock.sprite, new UiRect(size.W - 14 - UiTheme.Body.Measure(side.Text) - 20, 0, 14, size.H));
                padlock.enabled = unearned;
                Locked = unearned || readOnly;
            }

            protected override void Refresh()
            {
                if (padlock == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "row_focus" : "row_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? 11 : 0), size.H + (Focused ? 3 : 0)));
                label.color = unearned ? UiTheme.Dim : Palette.Cream;
            }
        }
    }
}

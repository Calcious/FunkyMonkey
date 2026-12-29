using System.Collections.Generic;
using UnityEngine;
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
        private readonly List<Image> sockets = new List<Image>();
        private PixelText readOnlyText, slotsTitle, nameText, state, gain, cost, goal, count;
        private Image icon;
        private UiBar bar;
        private UiPrompts prompts;
        private int current;
        private bool readOnly;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => rows[current];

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
            for (int i = 0; i < Relics.All.Length; i++) rows.Add(BuildRow(i));
            UiKit.LinkColumn(rows);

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
            gain = UiKit.Label(about, "", UiLayout.Relics.Gain, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            cost = UiKit.Label(about, "", UiLayout.Relics.Cost, Palette.Ember, TextAlign.Start, TextAlign.Start, wrap: true);
            UiKit.Label(about, "How to unlock", UiLayout.Relics.GoalTitle, Palette.Gold);
            goal = UiKit.Label(about, "", UiLayout.Relics.Goal, Palette.Cream);
            bar = UiBar.Create(about, UiLayout.Relics.Bar, "bar_frame", Palette.Gold);
            count = UiKit.Label(about, "", UiLayout.Relics.Count, Palette.Cream, TextAlign.End);
            prompts = UiKit.Prompts(Frame);
        }

        private UiControl BuildRow(int index)
        {
            UiRect r = UiLayout.Relics.Row.Row(index, UiLayout.Relics.RowStep);
            var row = UiKit.Group(Frame, "Relic " + index, r).gameObject.AddComponent<RelicRow>();
            row.Build(r);
            row.FocusGained += () => { current = index; Describe(); };
            row.Submitted += () => Toggle(index);
            return row;
        }

        protected override void OnOpened()
        {
            readOnlyText.enabled = readOnly;
            Refresh();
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
            for (int i = 0; i < rows.Count; i++) ((RelicRow)rows[i]).Show(relics[i], readOnly);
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
                body = UiKit.Img(transform, "cell_idle", new UiRect(0, 0, r.W, r.H));
                icon = UiKit.Icon(transform, Relics.All[0].Icon + "_20", new UiRect(10, 0, UiLayout.Relics.RowIcon, r.H));
                label = UiKit.Label(transform, "", new UiRect(40, 0, 150, r.H), Palette.Cream);
                side = UiKit.Label(transform, "", new UiRect(0, 0, r.W - 14, r.H), UiTheme.Dim, TextAlign.End);
                padlock = UiKit.Icon(transform, "lock_steel", new UiRect(r.W - 88, 0, 14, r.H));
                Refresh();
            }

            public void Show(RelicView view, bool readOnly)
            {
                unearned = !view.Unlocked;
                icon.sprite = UiTheme.Get(view.Relic.Icon + "_20");
                icon.color = unearned ? UiTheme.LockedIcon : Color.white;
                padlock.enabled = unearned;
                label.Text = view.Relic.Name;
                side.Text = unearned ? Mathf.Min(view.Progress, view.Relic.Target) + " / " + view.Relic.Target : view.Equipped ? "Equipped" : "";
                side.color = view.Equipped ? Palette.Gold : UiTheme.Dim;
                Locked = unearned || readOnly;
            }

            protected override void Refresh()
            {
                if (padlock == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "cell_focus" : "cell_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? 11 : 0), size.H + (Focused ? 3 : 0)));
                label.color = unearned ? UiTheme.Dim : Palette.Cream;
            }
        }
    }
}

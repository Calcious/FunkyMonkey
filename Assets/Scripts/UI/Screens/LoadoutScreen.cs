using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Combo and Move Tech editing by selection: pick a slot, then pick a move. Outside the Shrine it only shows them.
    /// Moves a boss has yet to teach follow the owned ones, greyed out: they can be read but never equipped.
    /// </summary>
    public sealed class LoadoutScreen : UiScreen
    {
        private const int TechRow = LoadoutList.TechSlot;
        private readonly List<UiControl> slots = new List<UiControl>();
        private readonly List<MoveRow> rows = new List<MoveRow>();
        private readonly ListWindow window = new ListWindow(UiLayout.Loadout.ListRows);
        private LoadoutList list;
        private PixelText listTitle, infoName, infoText, readOnlyText;
        private UiScrollbar scrollbar;
        private UiPrompts prompts;
        private int current;
        private bool readOnly, choosing;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => slots[current];

        /// <param name="viewOnly">True outside the Shrine.</param>
        public void Show(bool viewOnly)
        {
            readOnly = viewOnly;
            current = 0;
            choosing = false;
            Open();
        }

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            UiKit.Heading(Frame, "Stylish Slashing");
            readOnlyText = UiKit.Label(Frame, "View only. Change moves at the Shrine.", new UiRect(360, 18, 264, 16), Palette.Gold, TextAlign.End);
            for (int i = 0; i <= TechRow; i++) slots.Add(BuildSlot(i));
            UiKit.LinkColumn(slots);

            UiRect panel = UiLayout.Loadout.ListPanel, info = UiLayout.Loadout.Info;
            UiKit.Img(Frame, "panel_teal", panel);
            listTitle = UiKit.Label(Frame, "", new UiRect(panel.X + 14, panel.Y + 8, 280, 14), Palette.Gold);
            for (int i = 0; i < UiLayout.Loadout.ListRows; i++) rows.Add(BuildRow(i));
            scrollbar = UiScrollbar.Create(Frame, UiLayout.Loadout.Bar);
            UiKit.Panel(Frame, info);
            infoName = UiKit.Label(Frame, "", new UiRect(info.X + 16, info.Y + 12, 276, 20), Palette.Gold, big: true);
            infoText = UiKit.Label(Frame, "", new UiRect(info.X + 16, info.Y + 40, 276, 40), Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            prompts = UiKit.Prompts(Frame);
        }

        private UiControl BuildSlot(int index)
        {
            UiRect r = UiLayout.Loadout.Slots.Row(index, UiLayout.Loadout.SlotStep);
            if (index == TechRow) r = new UiRect(r.X, r.Y + 8, r.W, r.H);
            var slot = UiKit.Group(Frame, "Slot " + index, r).gameObject.AddComponent<SlotRow>();
            slot.Build(index == TechRow ? "Move Tech" : ((ComboSlot)index).ToString(), r, index == TechRow);
            slot.FocusGained += () => { choosing = false; SelectSlot(index); SetPrompts(-1); };
            slot.Submitted += EnterList;
            return slot;
        }

        private MoveRow BuildRow(int index)
        {
            UiRect r = UiLayout.Loadout.List.Row(index, UiLayout.Loadout.ListStep);
            var row = UiKit.Group(Frame, "Move " + index, r).gameObject.AddComponent<MoveRow>();
            row.Build(r);
            row.FocusGained += () => { choosing = true; ShowEntry(window.At(index)); };
            row.Submitted += () => Choose(index);
            row.MoveOverride = direction => PushList(index, direction);
            return row;
        }

        protected override void OnOpened()
        {
            list = new LoadoutList(UiServices.Loadout);
            readOnlyText.enabled = readOnly;
            RefreshSlots();
            SelectSlot(0);
            SetPrompts(-1);
        }

        private static MoveView Find(IReadOnlyList<MoveView> all, string id)
        {
            foreach (MoveView m in all) if (m.Id == id) return m;
            return null;
        }

        private void RefreshSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                MoveView m = Find(i == TechRow ? UiServices.Loadout.OwnedTechs : UiServices.Loadout.OwnedMoves, list.EquippedId(i));
                ((SlotRow)slots[i]).SetMove(m != null ? m.Name : "Empty");
            }
        }

        private void SelectSlot(int index)
        {
            current = index;
            listTitle.Text = index == TechRow ? "Move Techs" : "Moves for " + (ComboSlot)index;
            list.Fill(index);
            window.Reset(list.Count);
            RefreshList();
            ShowInfo(list.EquippedIndex);
        }

        private void RefreshList()
        {
            int equipped = list.EquippedIndex, shown = Mathf.Min(rows.Count, list.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                int entry = window.At(i);
                rows[i].gameObject.SetActive(entry >= 0);
                if (entry < 0) continue;
                rows[i].Show(list[entry], entry == equipped);
                rows[i].Locked = readOnly || !list.CanEquip(entry);
                rows[i].Link(rows[Mathf.Max(0, i - 1)], rows[Mathf.Min(shown - 1, i + 1)], slots[current], null);
            }
            scrollbar.Set(window.Offset, window.Rows, window.Count);
            foreach (UiControl s in slots)
            {
                Navigation n = s.navigation;
                n.selectOnRight = shown > 0 ? rows[0] : null;
                s.navigation = n;
            }
        }

        private void EnterList()
        {
            if (list.Count == 0) return;
            int row = window.Reveal(Mathf.Max(0, list.EquippedIndex));
            RefreshList();
            Focus(rows[row]);
        }

        private void Choose(int row)
        {
            if (readOnly || !list.TryEquip(window.At(row))) return;
            RefreshSlots();
            Focus(slots[current]); // focusing the slot redraws the list
        }

        /// <summary>At the first or last row the list moves under the focus instead.</summary>
        private bool PushList(int row, MoveDirection direction)
        {
            int by = direction == MoveDirection.Up && row == 0 ? -1 : direction == MoveDirection.Down && row == rows.Count - 1 ? 1 : 0;
            return by != 0 && ScrollList(by);
        }

        private bool ScrollList(int by)
        {
            if (!window.Scroll(by)) return false;
            RefreshList();
            int focused = rows.FindIndex(r => r.Focused);
            if (focused >= 0) ShowEntry(window.At(focused));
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

        private void ShowEntry(int entry) { ShowInfo(entry); SetPrompts(entry); }

        private void ShowInfo(int entry)
        {
            bool any = entry >= 0;
            LockedView locked = any ? list[entry].Locked : null;
            MoveView move = any ? list[entry].Move : null;
            infoName.Text = locked != null ? locked.Name : move != null ? move.Name : "Empty";
            infoName.color = locked != null ? UiTheme.Dim : Palette.Gold;
            infoText.Text = locked != null ? locked.Hint : move != null ? move.Description : "";
        }

        /// <param name="entry">Focused list entry, or -1 while a slot has the focus.</param>
        private void SetPrompts(int entry)
        {
            prompts.Clear();
            if (entry < 0) prompts.Add(PromptAction.Confirm, readOnly ? "Look" : "Change");
            else if (!readOnly && list.CanEquip(entry)) prompts.Add(PromptAction.Confirm, "Equip");
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (choosing) Focus(slots[current]); else Close();
        }

        /// <summary>One entry. Unlearned ones carry a padlock, the teacher's emblem and both names.</summary>
        private sealed class MoveRow : UiControl
        {
            private const int Grow = 10;
            private static readonly Color LockedArt = new Color(.55f, .62f, .64f, 1f);
            private Image body, padlock, teacher;
            private PixelText label, side;
            private UiRect size;
            private bool unlearned;

            public void Build(UiRect r)
            {
                size = r;
                AddHitArea();
                body = UiKit.Img(transform, "btn_idle", new UiRect(0, 0, r.W, r.H));
                padlock = UiKit.Icon(transform, "lock_steel", new UiRect(14, 0, 14, r.H));
                teacher = UiKit.Icon(transform, "icon_shrine_20", new UiRect(32, 0, 20, r.H), LockedArt);
                label = UiKit.Label(transform, "", new UiRect(18, 0, r.W - 30, r.H), Palette.Cream);
                side = UiKit.Label(transform, "", new UiRect(0, 0, r.W - 14, r.H), UiTheme.Dim, TextAlign.End);
                Refresh();
            }

            public void Show(LoadoutList.Entry entry, bool equipped)
            {
                unlearned = entry.Locked != null;
                padlock.enabled = teacher.enabled = unlearned;
                BossCard card = unlearned ? BossCatalog.Find(entry.Locked.BossId) : null;
                if (unlearned) teacher.sprite = UiTheme.Get((card ?? BossCatalog.Shrine).Icon + "_20");
                label.Text = !unlearned ? entry.Move.Name : card != null ? card.ShortName : "Boss";
                side.Text = unlearned ? entry.Locked.Name : equipped ? "Equipped" : "";
                side.color = equipped ? Palette.Gold : UiTheme.Dim;
                Refresh();
            }

            protected override void Refresh()
            {
                if (side == null) return;
                bool off = unlearned || Locked;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? off ? "btn_press" : "btn_focus" : unlearned ? "btn_off" : "btn_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? Grow : 0), size.H));
                UiKit.Place(label, new UiRect(unlearned ? 58 : Focused ? 24 : 18, 0, size.W - 30, size.H));
                label.color = off ? UiTheme.Dim : Palette.Cream;
            }
        }

        private sealed class SlotRow : UiControl
        {
            private Image body, tab;
            private PixelText move;
            private UiRect size;
            private bool tech;

            public void Build(string slotName, UiRect r, bool isTech)
            {
                size = r;
                tech = isTech;
                AddHitArea();
                body = UiKit.Img(transform, "cell_idle", new UiRect(0, 0, r.W, r.H));
                tab = UiKit.Img(transform, "tab_white", new UiRect(10, 7, 78, 16));
                UiKit.Label(transform, slotName, new UiRect(10, 7, 78, 16), Palette.Cream, TextAlign.Center);
                move = UiKit.Label(transform, "", new UiRect(100, 0, 170, r.H), Palette.Cream);
                Refresh();
            }

            public void SetMove(string text) => move.Text = text;

            protected override void Refresh()
            {
                if (body == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "cell_focus" : "cell_idle"));
                UiKit.Place(body, new UiRect(0, 0, size.W + (Focused ? 11 : 0), size.H + (Focused ? 3 : 0)));
                tab.color = Focused ? Palette.Magenta : tech ? Palette.BrightTeal : Palette.DeepTeal;
            }
        }
    }
}

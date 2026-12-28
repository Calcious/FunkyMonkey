using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// Combo and Move Tech editing by selection: pick a slot, then pick a move. Outside the Shrine it only shows them.
    /// </summary>
    public sealed class LoadoutScreen : UiScreen
    {
        private const int TechRow = 5;
        private readonly List<UiControl> slots = new List<UiControl>();
        private readonly List<UiButton> choices = new List<UiButton>();
        private PixelText listTitle, infoName, infoText, readOnlyText;
        private UiPrompts prompts;
        private int current, scroll, focusedFrame;
        private bool readOnly, choosing;

        protected override int Order => 50;
        protected override UiControl DefaultFocus => slots[current];

        /// <param name="viewOnly">True outside the Shrine.</param>
        public void Show(bool viewOnly)
        {
            readOnly = viewOnly;
            current = 0;
            scroll = 0;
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

            UiRect list = UiLayout.Loadout.ListPanel, info = UiLayout.Loadout.Info;
            UiKit.Img(Frame, "panel_teal", list);
            listTitle = UiKit.Label(Frame, "", new UiRect(list.X + 14, list.Y + 8, 280, 14), Palette.Gold);
            for (int i = 0; i < UiLayout.Loadout.ListRows; i++)
            {
                int row = i;
                UiButton b = UiKit.Button(Frame, "", UiLayout.Loadout.List.Row(i, UiLayout.Loadout.ListStep), () => Choose(row));
                b.FocusGained += () => { choosing = true; focusedFrame = Time.frameCount; ShowInfo(Entry(row)); SetPrompts(); };
                choices.Add(b);
            }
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
            slot.FocusGained += () => { choosing = false; SelectSlot(index); SetPrompts(); };
            slot.Submitted += () => EnterList();
            return slot;
        }

        protected override void OnOpened()
        {
            readOnlyText.enabled = readOnly;
            foreach (UiControl s in slots) s.Locked = readOnly;
            RefreshSlots();
            SelectSlot(0);
            SetPrompts();
        }

        private IReadOnlyList<MoveView> Entries => current == TechRow ? UiServices.Loadout.OwnedTechs : UiServices.Loadout.OwnedMoves;
        private MoveView Entry(int row) => scroll + row < Entries.Count ? Entries[scroll + row] : null;
        private string EquippedId(int slot) => slot == TechRow ? UiServices.Loadout.EquippedTech : UiServices.Loadout.MoveIn((ComboSlot)slot);

        private static MoveView Find(IReadOnlyList<MoveView> all, string id)
        {
            foreach (MoveView m in all) if (m.Id == id) return m;
            return null;
        }

        private void RefreshSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                MoveView m = Find(i == TechRow ? UiServices.Loadout.OwnedTechs : UiServices.Loadout.OwnedMoves, EquippedId(i));
                ((SlotRow)slots[i]).SetMove(m != null ? m.Name : "Empty");
            }
        }

        private void SelectSlot(int index)
        {
            if (current != index) scroll = 0;
            current = index;
            listTitle.Text = index == TechRow ? "Move Techs" : "Moves for " + (ComboSlot)index;
            RefreshList();
            ShowInfo(Find(Entries, EquippedId(index)));
        }

        private void RefreshList()
        {
            string equipped = EquippedId(current);
            for (int i = 0; i < choices.Count; i++)
            {
                MoveView m = Entry(i);
                choices[i].gameObject.SetActive(m != null);
                if (m == null) continue;
                choices[i].Text = m.Id == equipped ? m.Name + "  (equipped)" : m.Name;
                choices[i].Locked = readOnly || (current != TechRow && !UiServices.Loadout.CanAssign((ComboSlot)current, m.Id));
            }
            var shown = choices.FindAll(c => c.gameObject.activeSelf);
            for (int i = 0; i < shown.Count; i++)
                shown[i].Link(shown[Mathf.Max(0, i - 1)], shown[Mathf.Min(shown.Count - 1, i + 1)], slots[current], null);
            foreach (UiControl s in slots)
            {
                Navigation n = s.navigation;
                n.selectOnRight = readOnly || shown.Count == 0 ? null : shown[0];
                s.navigation = n;
            }
        }

        private void EnterList()
        {
            string equipped = EquippedId(current);
            for (int i = 0; i < Entries.Count; i++)
                if (Entries[i].Id == equipped) { scroll = Mathf.Clamp(i - UiLayout.Loadout.ListRows + 1, 0, Mathf.Max(0, Entries.Count - UiLayout.Loadout.ListRows)); RefreshList(); Focus(choices[i - scroll]); return; }
            if (Entries.Count > 0) Focus(choices[0]);
        }

        private void Choose(int row)
        {
            MoveView m = Entry(row);
            if (m == null || readOnly) return;
            if (current == TechRow) UiServices.Loadout.EquipTech(m.Id);
            else UiServices.Loadout.Assign((ComboSlot)current, m.Id);
            RefreshSlots();
            RefreshList();
            Focus(slots[current]);
        }

        // Lists longer than the panel scroll when the focus pushes past an end.
        protected override void Update()
        {
            base.Update();
            if (!IsTop || !choosing || Entries.Count <= UiLayout.Loadout.ListRows) return;
            UnityEngine.InputSystem.Mouse mouse = UnityEngine.InputSystem.Mouse.current;
            float wheel = mouse != null ? mouse.scroll.ReadValue().y : 0f;
            int step = wheel > 0f ? -1 : wheel < 0f ? 1 : 0;
            if (step == 0) step = PushedPastEnd();
            int next = Mathf.Clamp(scroll + step, 0, Entries.Count - UiLayout.Loadout.ListRows);
            if (next == scroll) return;
            scroll = next;
            RefreshList();
            for (int i = 0; i < choices.Count; i++) if (choices[i].Focused) ShowInfo(Entry(i));
        }

        private int PushedPastEnd()
        {
            if (focusedFrame == Time.frameCount) return 0; // this press moved the focus here
            var keys = UnityEngine.InputSystem.Keyboard.current;
            var pad = UnityEngine.InputSystem.Gamepad.current;
            bool up = (keys != null && (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame)) || (pad != null && (pad.dpad.up.wasPressedThisFrame || pad.leftStick.up.wasPressedThisFrame));
            bool down = (keys != null && (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame)) || (pad != null && (pad.dpad.down.wasPressedThisFrame || pad.leftStick.down.wasPressedThisFrame));
            if (up && choices[0].Focused) return -1;
            return down && choices[choices.Count - 1].Focused ? 1 : 0;
        }

        private void ShowInfo(MoveView m)
        {
            infoName.Text = m != null ? m.Name : "Empty";
            infoText.Text = m != null ? m.Description : "";
        }

        private void SetPrompts()
        {
            if (prompts == null) return;
            prompts.Clear();
            if (!readOnly) prompts.Add(PromptAction.Confirm, choosing ? "Equip" : "Change");
            prompts.Add(PromptAction.Back, "Back", OnBack);
        }

        protected override void OnBack()
        {
            UiSignals.PlaySound(UiSignals.SoundBack);
            if (choosing) Focus(slots[current]); else Close();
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

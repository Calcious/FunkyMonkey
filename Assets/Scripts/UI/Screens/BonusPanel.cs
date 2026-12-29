using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The build bonuses in the loadout: one entry per owner with moves in the combo. Always visible.
    /// While a move is being looked at, it shows the result of equipping it and lights up what changes.
    /// </summary>
    public sealed class BonusPanel
    {
        private sealed class Row
        {
            public RectTransform Root;
            public Image Emblem;
            public PixelText Count, First, Second;
        }

        private readonly PixelText title;
        private readonly List<Row> rows = new List<Row>();

        public BonusPanel(Transform parent)
        {
            UiKit.Img(parent, "panel_teal", UiLayout.Loadout.Bonus);
            RectTransform root = UiKit.Group(parent, "Bonuses", UiLayout.Loadout.Bonus);
            title = UiKit.Label(root, "", UiLayout.Loadout.BonusTitle, Palette.Gold);
            for (int i = 0; i < UiLayout.Loadout.BonusRows; i++)
            {
                var row = new Row { Root = UiKit.Group(root, "Bonus " + i, new UiRect(0, 0, UiLayout.Loadout.Bonus.W, UiLayout.Loadout.RoomyStep)) };
                row.Emblem = UiKit.Icon(row.Root, MoveBrand.Funky.Emblem, UiLayout.Loadout.BonusEmblem);
                row.Count = UiKit.Label(row.Root, "", UiLayout.Loadout.BonusCount, Palette.Cream);
                row.First = UiKit.Label(row.Root, "", UiLayout.Loadout.BonusFirst, Palette.Cream);
                row.Second = UiKit.Label(row.Root, "", UiLayout.Loadout.BonusSecond, Palette.Cream);
                rows.Add(row);
            }
        }

        public void Show(IReadOnlyList<string> equipped, IReadOnlyList<string> preview)
        {
            title.Text = preview != null ? "If you equip this move" : "Build bonuses";
            title.color = preview != null ? Palette.Cream : Palette.Gold;
            List<BonusLine> lines = BonusText.Lines(equipped, preview);
            bool roomy = lines.Count <= UiLayout.Loadout.RoomyRows;
            for (int i = 0; i < rows.Count; i++)
            {
                Row row = rows[i];
                row.Root.gameObject.SetActive(i < lines.Count);
                if (i >= lines.Count) continue;
                BonusLine line = lines[i];
                int step = roomy ? UiLayout.Loadout.RoomyStep : UiLayout.Loadout.TightStep;
                UiKit.Place(row.Root, new UiRect(0, UiLayout.Loadout.BonusTop + i * step, UiLayout.Loadout.Bonus.W, step));
                Color brand = UiTheme.Rgb(line.Brand.TextColor);
                Color words = line.Changed ? Palette.Gold : line.Moves == 0 ? UiTheme.Dim : Palette.Cream;
                row.Emblem.enabled = row.Second.enabled = roomy;
                row.Emblem.sprite = UiTheme.Emblem(line.Brand);
                row.Count.Text = roomy ? "x" + line.Moves : line.Brand.Name + " x" + line.Moves;
                row.Count.color = brand;
                row.First.Text = roomy ? line.First : line.Short;
                row.Second.Text = line.Second;
                row.First.color = words;
                row.Second.color = line.Second.Contains("%") ? words : UiTheme.Dim;
                UiKit.Place(row.Count, roomy ? UiLayout.Loadout.BonusCount : UiLayout.Loadout.TightName);
                UiKit.Place(row.First, roomy ? UiLayout.Loadout.BonusFirst : UiLayout.Loadout.TightText);
            }
        }
    }
}

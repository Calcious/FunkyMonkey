using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The build bonuses in the loadout: a pie of whose moves fill the combo, and one entry per owner. Always visible.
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

        private readonly PixelText title, config, configText;
        private readonly UiPie pie;
        private readonly List<Row> rows = new List<Row>();

        public BonusPanel(Transform parent)
        {
            UiKit.Img(parent, "panel_teal", UiLayout.Loadout.Bonus);
            RectTransform root = UiKit.Group(parent, "Bonuses", UiLayout.Loadout.Bonus);
            title = UiKit.Label(root, "", UiLayout.Loadout.BonusTitle, Palette.Gold);
            config = UiTerms.On(UiKit.Label(root, "", UiLayout.Loadout.BonusTitle, Palette.Gold, TextAlign.End));
            configText = UiTerms.On(UiKit.Label(root, "", UiLayout.Loadout.ConfigText, Palette.Cream));
            pie = UiPie.Create(root, UiLayout.Loadout.BonusPie);
            for (int i = 0; i < UiLayout.Loadout.BonusRows; i++)
            {
                var row = new Row { Root = UiKit.Group(root, "Bonus " + i, new UiRect(0, 0, UiLayout.Loadout.Bonus.W, UiLayout.Loadout.RoomyStep)) };
                row.Emblem = UiKit.Icon(row.Root, MoveBrand.Funky.Emblem, UiLayout.Loadout.BonusEmblem);
                row.Count = UiKit.Label(row.Root, "", UiLayout.Loadout.BonusCount, Palette.Cream);
                row.First = UiTerms.On(UiKit.Label(row.Root, "", UiLayout.Loadout.BonusFirst, Palette.Cream));
                row.Second = UiTerms.On(UiKit.Label(row.Root, "", UiLayout.Loadout.BonusSecond, Palette.Cream));
                rows.Add(row);
            }
        }

        /// <param name="looked">The move that would come in with the preview. Null for a whole set.</param>
        public void Show(IReadOnlyList<string> equipped, IReadOnlyList<string> preview, string looked, bool criticalsOff)
        {
            List<BuildSlice> slices = BonusText.Slices(preview ?? equipped, preview != null ? looked : null, out int lit);
            pie.Show(slices.ConvertAll(s => s.Brand.Color).ToArray(), lit);
            title.Text = preview == null ? "Build bonuses" : looked == null ? "If you equip this set" : "If you equip this move";
            title.color = preview != null ? Palette.Cream : Palette.Gold;
            BuildConfig set = BuildConfigs.Of(preview ?? equipped);
            bool turned = preview != null && set != BuildConfigs.Of(equipped), none = set == BuildConfig.None;
            config.Text = BuildConfigs.Name(set);
            config.color = turned ? Palette.Magenta : none ? UiTheme.Dim : Palette.Gold;
            configText.Text = BonusText.Config(set);
            configText.color = none ? UiTheme.Dim : turned ? Palette.Gold : Palette.Cream;
            List<BonusLine> lines = BonusText.Lines(equipped, preview, criticalsOff, UiServices.Relics.BonusCap);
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
                row.Count.Text = "x" + line.Moves;
                row.Count.color = brand;
                row.First.Text = roomy ? line.First : line.Short;
                row.Second.Text = line.Second;
                row.First.color = roomy || line.Changed ? words : brand; // without room for an emblem, the color says whose it is
                row.Second.color = line.Second.Contains("%") ? words : UiTheme.Dim;
                UiKit.Place(row.Count, roomy ? UiLayout.Loadout.BonusCount : UiLayout.Loadout.TightName);
                UiKit.Place(row.First, roomy ? UiLayout.Loadout.BonusFirst : UiLayout.Loadout.TightText);
            }
        }
    }
}

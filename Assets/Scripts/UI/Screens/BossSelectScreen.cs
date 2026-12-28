using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FunkyMonkey.UI
{
    /// <summary>
    /// The 3x3 duel board with the Shrine in the centre. Add to an empty object in the LevelSelect scene.
    /// From the Venture gate it offers new duels; from the Shrine jukebox it offers rematches with beaten bosses.
    /// </summary>
    public sealed class BossSelectScreen : UiScreen
    {
        private enum Status { Shrine, Ready, Cleared, Rematch, NotBeaten, NotReady }

        private readonly List<UiControl> cells = new List<UiControl>();
        private UiControl first;
        private Image picture, slash, statusBar;
        private PixelText nameText, genreText, blurbText, meetLabel, meetText, duelLabel, duelText, bestLabel, bestText, statusText;
        private bool leaving, rematches;

        protected override int Order => 10;
        protected override UiControl DefaultFocus => first;

        private void Start() => Open();

        protected override void Build()
        {
            UiKit.Backdrop(Root);
            Frame.SetAsLastSibling();
            rematches = UiServices.Progress.ShowRematches;
            UiKit.Heading(Frame, rematches ? "Boss Select" : "Choose your duel");
            BuildDetails();
            for (int i = 0; i < 9; i++) cells.Add(BuildCell(i));
            UiKit.LinkGrid(cells, 3);
            first = cells.Find(c => !c.Locked && c != cells[4]) ?? cells[4];
            UiKit.Prompts(Frame).Add(PromptAction.Navigate, "Choose").Add(PromptAction.Confirm, "Go").Add(PromptAction.Back, "Shrine", BackToShrine);
        }

        private Status StatusOf(BossCard card)
        {
            if (card == BossCatalog.Shrine) return Status.Shrine;
            IProgressView p = UiServices.Progress;
            if (rematches) return p.IsCleared(card.Id) && p.IsAvailable(card.Id) ? Status.Rematch : Status.NotBeaten;
            if (p.IsCleared(card.Id)) return Status.Cleared;
            return p.IsAvailable(card.Id) ? Status.Ready : Status.NotReady;
        }

        private UiControl BuildCell(int index)
        {
            BossCard card = BossCatalog.Cell(index);
            Status status = StatusOf(card);
            UiRect r = UiLayout.Select.Cell;
            r = new UiRect(r.X + index % 3 * UiLayout.Select.StepX, r.Y + index / 3 * UiLayout.Select.StepY, r.W, r.H);
            var cell = UiKit.Group(Frame, card.Name, r).gameObject.AddComponent<BossCell>();
            string locked = status == Status.NotReady ? "Not ready yet" : status == Status.NotBeaten ? "Not beaten yet" : null;
            cell.Build(card, r, locked, status == Status.Cleared || status == Status.Rematch);
            cell.Locked = locked != null || status == Status.Cleared;
            cell.FocusGained += () => ShowDetails(card, status);
            cell.Submitted += () => Choose(card);
            return cell;
        }

        private void BuildDetails()
        {
            UiRect d = UiLayout.Select.Details;
            UiKit.Panel(Frame, d);
            picture = UiKit.Icon(Frame, "icon_shrine_96", UiLayout.Select.BigIcon);
            slash = UiKit.Icon(Frame, "slash_big", UiLayout.Select.BigIcon);
            nameText = UiKit.Label(Frame, "", UiLayout.Select.BigName, Palette.Gold, TextAlign.Start, TextAlign.Start, true, true);
            genreText = UiKit.Label(Frame, "", UiLayout.Select.Genre, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            blurbText = UiKit.Label(Frame, "", UiLayout.Select.Blurb, Palette.Cream, TextAlign.Start, TextAlign.Start, wrap: true);
            meetLabel = UiKit.Label(Frame, "Meet at", UiLayout.Select.Place, UiTheme.Dim);
            meetText = UiKit.Label(Frame, "", UiLayout.Select.PlaceName, Palette.Cream);
            duelLabel = UiKit.Label(Frame, "Duel at", UiLayout.Select.Place.Row(1, 16), UiTheme.Dim);
            duelText = UiKit.Label(Frame, "", UiLayout.Select.PlaceName.Row(1, 16), Palette.Cream);
            bestLabel = UiKit.Label(Frame, "Best run", UiLayout.Select.Place.Row(2, 16), UiTheme.Dim);
            bestText = UiKit.Label(Frame, "", UiLayout.Select.PlaceName.Row(2, 16), Palette.Gold);
            statusBar = UiKit.Img(Frame, "tab_white", UiLayout.Select.State);
            statusText = UiKit.Label(Frame, "", UiLayout.Select.State, Palette.Ink, TextAlign.Center);
        }

        private void ShowDetails(BossCard card, Status status)
        {
            bool shrine = status == Status.Shrine, open = status != Status.NotReady && status != Status.NotBeaten;
            Color color = UiTheme.Rgb(card.Color);
            UiKit.SetIcon(picture, UiTheme.Portrait(card.Id, 96), UiLayout.Select.BigIcon);
            picture.color = open ? Color.white : UiTheme.LockedIcon;
            slash.enabled = status == Status.Cleared || status == Status.Rematch;
            nameText.Text = card.Name;
            nameText.color = open ? color : UiTheme.Dim;
            genreText.Text = card.Genre;
            blurbText.Text = card.Blurb;
            meetText.Text = card.LeisureArea;
            duelText.Text = card.Arena;
            meetLabel.enabled = meetText.enabled = duelLabel.enabled = duelText.enabled = !shrine;
            DuelRecord record = shrine ? null : UiServices.Progress.Record(card.Id);
            bestLabel.enabled = bestText.enabled = record != null && record.HasWin;
            if (bestText.enabled) bestText.Text = record.best.grade + " rank  -  " + DuelGrading.Clock(record.best.stats.seconds);
            statusBar.sprite = UiTheme.Get(open ? "tab_white" : "tab_off");
            statusBar.color = open ? color : Color.white;
            statusText.color = open ? Palette.Ink : UiTheme.Dim;
            statusText.Shadow = !open;
            statusText.Text = shrine ? "Return to the Shrine" : status == Status.Ready ? "Ready to duel" : status == Status.Cleared ? "Defeated"
                : status == Status.Rematch ? "Ready for a rematch" : status == Status.NotBeaten ? "Beat them in a duel first" : "Not ready yet";
        }

        private void Choose(BossCard card)
        {
            if (card == BossCatalog.Shrine) BackToShrine();
            else if (!leaving) { leaving = true; UiServices.Navigation.StartBoss(card.Id); }
        }

        private void BackToShrine()
        {
            if (leaving) return;
            leaving = true;
            UiServices.Navigation.GoToShrine();
        }

        protected override void OnBack() { UiSignals.PlaySound(UiSignals.SoundBack); BackToShrine(); }

        private sealed class BossCell : UiControl
        {
            private Image body;
            private UiRect size;
            private bool dark;

            public void Build(BossCard card, UiRect r, string locked, bool cleared)
            {
                bool notReady = locked != null;
                size = r;
                dark = notReady;
                AddHitArea();
                body = UiKit.Img(transform, "cell_idle", new UiRect(0, 0, r.W, r.H));
                UiKit.Icon(transform, UiTheme.Portrait(card.Id, 48), UiLayout.Select.Icon, notReady ? UiTheme.LockedIcon : Color.white);
                UiKit.Label(transform, card.ShortName, UiLayout.Select.Name, notReady ? UiTheme.Dim : Palette.Cream, TextAlign.Center);
                if (notReady)
                {
                    UiKit.Img(transform, "lock", new UiRect(r.W / 2 + 14, 40, 14, 13));
                    UiKit.Label(transform, locked, UiLayout.Select.Status, UiTheme.Dim, TextAlign.Center);
                }
                else if (cleared) UiKit.Label(transform, UiServices.Progress.Record(card.Id) is { HasWin: true } record ? record.best.grade + " rank" : "Defeated", UiLayout.Select.Status, Palette.Gold, TextAlign.Center);
                else UiKit.Img(transform, "white", new UiRect(20, 75, 60, 2), UiTheme.Rgb(card.Color));
                if (cleared) UiKit.Icon(transform, "slash", new UiRect(6, 1, 88, 58));
                Refresh();
            }

            protected override void Refresh()
            {
                if (body == null) return;
                UiKit.SetSprite(body, UiTheme.Get(Focused ? "cell_focus" : dark ? "cell_off" : "cell_idle"));
                UiKit.Place(body, Focused ? new UiRect(-2, -2, size.W + 6, size.H + 6) : new UiRect(0, 0, size.W, size.H));
            }
        }
    }
}

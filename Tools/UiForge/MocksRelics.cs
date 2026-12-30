using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout.Relics;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

static partial class Mocks
{
    static readonly Rgba Locked = Rgba.Hex("4A5A62");

    static void RelicChecks()
    {
        void Fits(PixelFont f, string s, UiRect r, bool wrap)
        {
            int widest = (wrap ? s.Split(' ') : [s]).Max(f.Measure);
            if (widest > r.W || f.MeasureHeight(s, wrap ? r.W : 0) > r.H) Bad($"Text does not fit {r.W}x{r.H}: {s}");
        }
        foreach (var r in Relics.All)
        {
            Fits(display, r.Name, L.Name, true); Fits(body, "+ " + r.Gain, L.Gain, true); Fits(body, "- " + r.Cost, L.Cost, true); Fits(body, r.Condition, L.Goal, false);
            Fits(body, r.Target + " / " + r.Target, L.Count, false); Fits(body, r.Name, UiLayout.RelicNote.Name, false);
        }
    }

    /// <param name="progress">One count per relic.</param>
    static void RelicRoom(int focus, int[] progress, int[] worn, string name)
    {
        Begin(true); Heading("Relics"); var window = new ListWindow(L.Rows); window.Reset(Relics.All.Length); window.Reveal(focus); ScrollMark(L.ListBar, window.Offset, window.Rows, window.Count);
        for (int row = 0; row < L.Rows; row++)
        {
            int i = window.At(row); var d = Relics.All[i]; var r = L.Row.Row(row, L.RowStep); bool open = progress[i] >= d.Target, on = i == focus;
            Img(on ? "row_focus" : "row_idle", on ? new(r.X, r.Y, r.W + 11, r.H + 3) : r); Icon(d.Icon + "_15", new(r.X + 12, r.Y, L.RowIcon, r.H), open ? null : Locked); Text(d.Name, new(r.X + 36, r.Y, 150, r.H), open ? Cream : Dim);
            Text(!open ? progress[i] + " / " + d.Target : worn.Contains(i) ? "Equipped" : "", new(r.X, r.Y, r.W - 14, r.H), worn.Contains(i) ? Gold : Dim, A.End); if (!open) Icon("lock_steel", new(r.X + r.W - 14 - body.Measure(progress[i] + " / " + d.Target) - 24, r.Y, 14, r.H));
        }
        Text($"Equipped {worn.Length} of {Relics.Slots}", L.SlotsTitle, Gold);
        for (int i = 0; i < Relics.Slots; i++) { var s = L.Slot.Column(i, L.SlotStep); Img("cell_idle", s); if (i < worn.Length) Icon(Relics.All[worn[i]].Icon + "_48", s); }
        var p = L.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); var rel = Relics.All[focus]; bool got = progress[focus] >= rel.Target; int done = Math.Min(progress[focus], rel.Target);
        Icon(rel.Icon + "_96", Off(L.Icon, p), got ? null : Locked); Text(rel.Name, Off(L.Name, p), got ? Gold : Dim, big: true, wrap: true); Text(!got ? "Locked" : worn.Contains(focus) ? "Equipped" : "Unlocked", Off(L.State, p), worn.Contains(focus) ? BrightTeal : got ? Cream : Dim);
        Lit("+ " + rel.Gain, Off(L.Gain, p), Cream, A.Start, A.Start, wrap: true); Lit("- " + rel.Cost, Off(L.Cost, p), Rgba.Hex("FF7A1A"), A.Start, A.Start, wrap: true); Text("How to unlock", Off(L.GoalTitle, p), Gold); Lit(rel.Condition, Off(L.Goal, p), Cream);
        var b = Off(L.Bar, p); Img("bar_frame", b); int w = Math.Max(10, (b.W - 6) * done / rel.Target); Img("bar_fill", new(b.X + 3, b.Y + 3, w, 10), Gold); Text(done + " / " + rel.Target, Off(L.Count, p), Cream, A.End);
        Prompts(got ? [("Enter", "Equip"), ("Esc", "Back")] : [("Esc", "Back")]); Save(name);
    }
}

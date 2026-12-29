using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

/// <summary>The jukebox, the closet, and everything that says whose move is whose.</summary>
static partial class Mocks
{
    const string RewardLine = "Metal Goat has been outplayed.\nLearned five remixed moves and Iron Guard. Equip them at the Shrine.";
    static string pictures;
    static readonly string[] Mixed = [MoveIds.QuickDraw, MoveIds.IronCleaveRemix, MoveIds.BananaBoogie, MoveIds.SteelTempestRemix, MoveIds.ApocalypseRemix];

    static Rgba Hex(int k) => new((byte)(k >> 16), (byte)(k >> 8), (byte)k);

    static void Combo(string[] moves, int now) => Combo(moves.Select(MoveBrand.Of).ToArray(), now);
    static void Combo(MoveBrand[] brands, int now)
    {
        string[] names = Enum.GetNames<ComboSlot>();
        for (int i = 0; i < 5; i++)
        {
            var b = brands[i]; var r = L.Hud.Combo.Column(i, L.Hud.ComboStep); if (i == now) r = new(r.X, r.Y - L.Hud.ComboLift, r.W, r.H);
            Img(i <= now ? "tab_white" : "tab_brand", r, i < now ? Rgba.Lerp(Hex(b.Color), Ink, .6) : Hex(b.Color)); Icon(b.Emblem, Off(L.Hud.ComboEmblem, r)); bool dark = i == now && b.DarkText; Text(names[i], Off(L.Hud.ComboName, r), dark ? Ink : Cream, A.Center, shadow: !dark);
        }
    }

    static void Tech(MoveBrand b, string icon)
    {
        var p = L.Hud.TechPlate; var hint = ControlsGuide.Hint(PromptAction.Dash, hudKind); Img("plate_brand", new(p.X, p.Y, L.Hud.TechKey.X + PieceWidth(hint, hudKind) + 10 - p.X, p.H), Hex(b.Color));
        Icon(b.Emblem, L.Hud.TechEmblem); Icon(icon, L.Hud.Tech); var t = L.Hud.TechBar; Img("track", new(t.X - 1, t.Y - 1, t.W + 2, 8)); Img("track_fill", new(t.X + 1, t.Y + 1, t.W - 2, 4), Hex(b.TextColor)); Piece(hint, hudKind, L.Hud.TechKey.X, L.Hud.TechKey.Y);
    }

    static void Flasks(int left, float charge, bool available, int lift = 0)
    {
        for (int i = 0; i < 3; i++)
        {
            var r = L.Hud.Flask.Column(i, L.Hud.FlaskStep); if (i == left - 1) r = new(r.X, r.Y - lift, r.W, r.H); if (lift > 0 && i == left - 1) Icon("flask_burst", r);
            bool earn = available && i == left; Icon(i < left ? "flask_full" : earn ? "flask_earn" : "flask_empty", r); if (!earn) continue;
            var s = Sprites.All["flask_gold"].Px; int rows = L.Hud.FlaskRows(charge), y0 = r.Y + (r.H - s.Height) / 2; for (int y = s.Height - rows; y < s.Height; y++) for (int x = 0; x < s.Width; x++) c.Set(r.X + x, y0 + y, s.Get(x, y));
        }
    }

    /// <summary>Flask states side by side: earning at three levels, the moment it is won, and none left to earn.</summary>
    static void HudFlask()
    {
        c = new PixelCanvas(130, 170); c.Fill(Midnight); var sheet = c; int row = 0;
        foreach (var (left, charge, on, lift) in new[] { (0, 0f, true, 0), (0, .4f, true, 0), (0, .9f, true, 0), (1, 0f, false, 5), (0, 0f, false, 0) }) { c = new PixelCanvas(130, 60); Flasks(left, charge, on, lift); sheet.Blit(c, -30, row * 32 - 16); row++; }
        sheet.Upscale(5).SavePng(Path.Combine(outDir, "hud_flasks.png"));
    }

    /// <summary>What a combo looks like when every slot comes from someone else, waiting and in use.</summary>
    static void HudEight()
    {
        c = new PixelCanvas(640, 100); c.Fill(Rgba.Hex("241C22")); var page = c; var all = BossCatalog.Bosses.Select(b => MoveBrand.OfBoss(b.Id)).ToArray();
        foreach (var (y, set, now) in new[] { (-315, new[] { all[1], all[2], all[3], all[4], all[5] }, -1), (-285, new[] { all[6], all[7], MoveBrand.Funky, all[0], all[1] }, 2), (-255, new[] { all[2], all[3], all[4], all[5], all[6] }, 4) }) { c = new PixelCanvas(640, 360); Combo(set, now); page.Blit(c, 0, y); }
        page.Upscale(2).SavePng(Path.Combine(outDir, "hud_brands.png"));
    }

    static void LoadoutSlots(int focus)
    {
        string[] n = [.. Enum.GetNames<ComboSlot>(), "Move Tech"], mv = ["Quick Draw", "Iron Cleave Remix", "Banana Boogie", "Steel Tempest Remix", "Apocalypse Remix", "Iron Guard"], ids = [.. Mixed, MoveTechIds.IronGuard];
        for (int i = 0; i < 6; i++)
        {
            var r = L.Loadout.Slots.Row(i, L.Loadout.SlotStep); if (i == 5) r = new(r.X, r.Y + L.Loadout.TechGap, r.W, r.H); var b = MoveBrand.Of(ids[i]); bool f = i == focus;
            Img(f ? "cell_focus" : "cell_idle", f ? new(r.X, r.Y, r.W + 11, r.H + 3) : r); Img("tab_white", new(r.X + 10, r.Y + 5, 78, 16), f ? Magenta : i == 5 ? BrightTeal : DeepTeal); Text(n[i], new(r.X + 10, r.Y + 5, 78, 16), Cream, A.Center);
            Icon(b.Emblem, new(r.X + 96, r.Y, 20, r.H)); c.Rect(r.X + 123, r.Y + r.H - 7, body.Measure(mv[i]), 2, Hex(b.Color)); Text(mv[i], new(r.X + 123, r.Y - 1, 150, 26), f ? Cream : Hex(b.TextColor));
        }
    }

    static void Pie(UiRect r, int[] colors, int lit)
    {
        for (int y = 0; y < r.H; y++) for (int x = 0; x < r.W; x++) { int k = BonusPie.ColorAt(x, y, r.W, colors, lit); if (k >= 0) c.Set(r.X + x, r.Y + y, Hex(k)); }
    }

    static void Bonuses(IReadOnlyList<string> now, IReadOnlyList<string> then)
    {
        var p = L.Loadout.Bonus; Img("panel_teal", p); Text(then != null ? "If you equip this move" : "Build bonuses", Off(L.Loadout.BonusTitle, p), then != null ? Cream : Gold); int i = 0; string fresh = then?.FirstOrDefault(m => !now.Contains(m));
        var slices = BonusText.Slices(then ?? now, fresh, out int lit); Pie(Off(L.Loadout.BonusPie, p), [.. slices.Select(s => s.Brand.Color)], lit);
        foreach (var line in BonusText.Lines(now, then))
        {
            var at = new UiRect(p.X, p.Y + L.Loadout.BonusTop + i++ * L.Loadout.RoomyStep, 0, 0); var words = line.Changed ? Gold : line.Moves == 0 ? Dim : Cream;
            Icon(line.Brand.Emblem, Off(L.Loadout.BonusEmblem, at)); Text("x" + line.Moves, Off(L.Loadout.BonusCount, at), Hex(line.Brand.TextColor)); Text(line.First, Off(L.Loadout.BonusFirst, at), words); Text(line.Second, Off(L.Loadout.BonusSecond, at), line.Second.Contains("%") ? words : Dim);
        }
    }

    static void LoadoutRow(int row, string id, string name, bool focus, bool equipped)
    {
        var r = L.Loadout.List.Row(row, L.Loadout.ListStep); var b = MoveBrand.Of(id); Img(focus ? "btn_focus" : "btn_idle", focus ? new(r.X, r.Y, r.W + 10, r.H) : r); Img("edge_brand", new(r.X, r.Y, 11, r.H), Hex(b.Color)); int x = focus ? 22 : 14;
        Icon(b.Emblem, new(r.X + x, r.Y + 1, 20, 20)); Text(name, new(r.X + x + 26, r.Y, r.W - 30, r.H), Cream); Text(equipped ? "Equipped" : b.Name, new(r.X, r.Y, r.W - 14, r.H), focus ? Cream : equipped ? Gold : Hex(b.TextColor), A.End);
    }

    static void Portrait(string file, UiRect r, Rgba? tint = null)
    {
        var p = PngReader.Load(Path.Combine(pictures, "Portraits", file + ".png")); for (int y = 0; y < 96; y++) for (int x = 0; x < 96; x++) c.Set(r.X + x, r.Y + y, Mul(p.Get(x, y), tint ?? White));
    }

    static void Grade(string s, UiRect box, int scale, Rgba col)
    {
        var keep = c; c = new PixelCanvas(box.W / scale, box.H / scale); Text(s, new(0, 0, c.Width, c.Height), col, A.Center, big: true); var big = c.Upscale(scale); c = keep; c.Blit(big, box.X + (box.W - big.Width) / 2, box.Y + (box.H - big.Height) / 2);
    }

    static void Picture(string file) { c = new PixelCanvas(640, 360); c.Blit(PngReader.Load(Path.Combine(pictures, "UI/Resources/UI", file + ".png")), -160, -90); }

    static void Turntable(UiRect r, UiRect arm, string emblem, Rgba col, double degrees)
    {
        Img("vinyl", r, col); var s = Sprites.All[emblem].Px; int size = s.Width; double m = size / 2.0, a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a); var l = Off(L.Rematch.Label, r);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { double dx = x + .5 - m, dy = y + .5 - m; if (dx * dx + dy * dy <= m * m) c.Set(l.X + x, l.Y + y, s.Get((int)Math.Floor(dx * cos + dy * sin + m), (int)Math.Floor(-dx * sin + dy * cos + m))); }
        Icon("spindle", l); Img("arm_up", arm);
    }

    static void JukeboxBase()
    {
        Picture("bg_jukebox"); for (int i = 0; i < 14; i++) Img("bubble", L.Rematch.Bubble(i, 40)); Text("Boss Select", L.Rematch.Sign, Gold, A.Center, big: true);
    }

    static void Rematch(int count, int index, string name)
    {
        string[] files = ["metal_goat", "electro_flamingo", "bass_peacock", "mc_bamboo", "kurt_crowbain", "synth_hawk", "emo_owl", "punk_rat"];
        JukeboxBase(); var b = BossCatalog.Bosses[index]; Rgba col = Hex(b.Color); Turntable(L.Rematch.Record, L.Rematch.Arm, b.Icon + "_48", col, 30);
        var s = L.Rematch.Sleeve; Img("sleeve_art", s, col); Portrait(files[index], Off(L.Rematch.Portrait, s)); var tag = Off(L.Rematch.SleeveName, s); Img("white", tag, Ink); Text(b.ShortName, tag, Cream, A.Center); Img("sleeve_frame", s);
        Text(b.Name, L.Rematch.Name, Hex(MoveBrand.OfBoss(b.Id).TextColor), A.Start, A.End, true, true); Text(b.Genre, L.Rematch.Genre, Cream);
        var k = L.Rematch.Card; Img("title_strip", k); string g = count == 1 ? "S" : count == 4 ? "B" : "A"; Rgba gc = g == "S" ? Gold : g == "A" ? Magenta : BrightTeal; Img("stamp", L.Rematch.Stamp, gc); Grade(g, L.Rematch.Stamp, 2, gc);
        void T(string t, UiRect r, Rgba kk) => Text(t, Off(r, k), kk, shadow: false); var h = L.Rematch.CardHead; T("Best run", new(L.Rematch.BestLabel.X, h.Y, 120, h.H), Cream); T("All fights", new(L.Rematch.AllLabel.X, h.Y, 120, h.H), Cream);
        string[] rows = ["Time", "4:23", "Fastest win", "4:02", "Hits taken", "12", "Won", "14", "Flasks", "3", "Lost", "27"];
        for (int i = 0; i < 3; i++) { int st = L.Rematch.RowStep; T(rows[i * 4], L.Rematch.BestLabel.Row(i, st), Plum); T(rows[i * 4 + 1], L.Rematch.BestValue.Row(i, st), Ink); T(rows[i * 4 + 2], L.Rematch.AllLabel.Row(i, st), Plum); T(rows[i * 4 + 3], L.Rematch.AllValue.Row(i, st), Ink); }
        Button("Rematch", L.Rematch.Play, 1); Text(count == 1 ? "1 record so far" : $"Record {index + 1} of {count}", L.Rematch.Caption, Dim);
        var shelf = L.Rematch.Shelf(count);
        for (int i = 0; i < count; i++) { var r = L.Rematch.RackSleeve(i, count); bool on = i == index; if (on) r = new(r.X, r.Y - L.Rematch.RackLift, r.W, r.H); var o = BossCatalog.Bosses[i]; c.Rect(r.X + 2, r.Y + 2, r.W - 4, r.H - 4, Rgba.Lerp(Hex(o.Color), Ink, .45)); Icon(o.Icon + "_32", r); Img(on ? "sleeve_gold" : "sleeve_frame", r); if (on) Icon("arrow_down", new(r.X, r.Y - 10, r.W, 7)); }
        Img("shelf", shelf); if (count > 1) { Icon("arrow_left", new(shelf.X - 34, L.Rematch.RackY, 28, 48)); Icon("arrow_right", new(shelf.Right + 6, L.Rematch.RackY, 28, 48)); }
        footer = L.Rematch.Hints; if (count > 1) Prompts(("WASD", "Browse"), ("Enter", "Rematch"), ("Esc", "Back")); else Prompts(("Enter", "Rematch"), ("Esc", "Back")); Save(name); footer = L.Footer;
    }

    static void RematchEmpty()
    {
        JukeboxBase(); Turntable(L.Rematch.EmptyRecord, L.Rematch.EmptyArm, "brand_funky_48", Magenta, 0); Text("No records yet", L.Rematch.EmptyTitle, Gold, big: true);
        Text("Beat a boss on a Venture first. Their record lands right here, ready for a rematch whenever you like.", L.Rematch.EmptyText, Cream, A.Start, A.Start, wrap: true); Button("Back", L.Rematch.EmptyBack, 1); footer = L.Rematch.Hints; Prompts(("Enter", "Select"), ("Esc", "Back")); Save("rematch_empty"); footer = L.Footer;
    }

    static void ClosetRoom(int count, int index, string name)
    {
        Picture("bg_closet"); Text("Closet", L.Closet.Sign, Gold, A.Center, big: true);
        string set = index == 1 && File.Exists(Path.Combine(pictures, "Characters/funky_saturday/funky_saturday_idle.png")) ? "funky_saturday" : "funky";
        var strip = PngReader.Load(Path.Combine(pictures, "Characters", set, set + "_idle.png")); var frame = new PixelCanvas(192, strip.Height); frame.Blit(strip, 0, 0); c.Blit(frame.Upscale(2), L.Closet.FootX - 192, L.Closet.FootY - (strip.Height - 8) * 2);
        string[] art = ["robe_classic", "robe_saturday_night", "robe_plain", "robe_plain"];
        for (int i = 0; i < count; i++) { var r = L.Closet.Hanger(i, count); bool on = i == index; if (on) r = new(r.X, r.Y + L.Closet.HangerDrop, r.W, r.H); if (on) Img("hanger_glow", new(r.X - 4, r.Y + 6, r.W + 8, r.H - 2)); Icon(art[i], r, on ? null : Rgba.Hex("9E8F8F")); if (i == 0) Icon("check", new(r.X + r.W - 14, r.Y + r.H - 14, 11, 9)); }
        var rail = L.Closet.Rail(count); Icon("arrow_left", new(rail.X - 34, rail.Y, 28, rail.H)); Icon("arrow_right", new(rail.Right + 6, rail.Y, 28, rail.H));
        Text(index == 1 ? "Saturday Night" : "Classic Funk", L.Closet.Name, Gold, big: true); Text(index == 1 ? "Wide lapels, wider flares. Ivory and gold, ready for the dance floor." : "Teal, maroon and a straw hat. The look that started it all.", L.Closet.Blurb, Cream, A.Start, A.Start, wrap: true);
        Text($"{index + 1} of {count}", L.Closet.Count, Dim); if (index == 0) { var w = L.Closet.Worn; Img("tag_gold", w); Icon("check", new(w.X + 10, w.Y, 11, w.H)); Text("Worn", new(w.X + 26, w.Y, w.W - 32, w.H), Ink, shadow: false); Img("btn_press", new(L.Closet.Wear.X, L.Closet.Wear.Y, L.Closet.Wear.W + 10, 22)); Text("Wearing it", new(L.Closet.Wear.X + 24, L.Closet.Wear.Y, 150, 22), Dim); } else Button("Wear it", L.Closet.Wear, 1);
        Prompts(("WASD", "Browse"), ("Enter", "Wear"), ("Esc", "Back")); Save(name);
    }
}

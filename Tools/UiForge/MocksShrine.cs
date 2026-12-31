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
    static readonly string RewardLine = Reward(BossIds.SynthHawk, "Phase Shift");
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
        string[] n = [.. Enum.GetNames<ComboSlot>(), "Move Tech", "Remix", "Off-hand"], mv = ["Quick Draw", "Iron Cleave Remix", "Banana Boogie", "Steel Tempest Remix", "Apocalypse Remix", "Iron Guard", "Midnight Convertible", "Mirror Ball"], ids = [.. Mixed, MoveTechIds.IronGuard, RemixAttacks.MidnightConvertible, OffHands.MirrorBall];
        for (int i = 0; i < 8; i++)
        {
            var r = L.Loadout.Slot(i); var b = MoveBrand.Of(ids[i]); bool f = i == focus;
            Img(f ? "row_focus" : "row_idle", f ? new(r.X, r.Y, r.W + 11, r.H + 3) : r); Img("tab_white", new(r.X + 10, r.Y + 1, 78, 15), f ? Magenta : i == 5 ? BrightTeal : i == 6 ? Hex(0x9A2C6E) : i == 7 ? Hex(0x8A5A1E) : DeepTeal); Text(n[i], new(r.X + 10, r.Y, 78, 16), Cream, A.Center);
            Icon(b.Emblem, new(r.X + 97, r.Y, 15, r.H)); c.Rect(r.X + 119, r.Y + r.H - 5, body.Measure(mv[i]), 1, Hex(b.Color)); Text(mv[i], new(r.X + 119, r.Y - 1, 150, r.H), f ? Cream : Hex(b.TextColor));
        }
    }

    /// <summary>The panel about one entry. Works for a move, a Remix Attack and a lesson still to be learned.</summary>
    static void InfoBox(string id, string name, string text, BossCard locked = null)
    {
        var f = L.Loadout.Info; Img("panel_gold", new(f.X, f.Y, f.W + 3, f.H + 3)); void T(string s, UiRect r, Rgba k, bool big = false, bool wrap = false) => Text(s, Off(r, f), k, A.Start, wrap ? A.Start : A.Center, big, wrap);
        if (locked != null) { T(MoveBrand.Headline(name), L.Loadout.InfoName, Dim, true); T("Not learned yet", L.Loadout.InfoOwner, Dim); T("Beat " + locked.Name + " to learn it.", L.Loadout.InfoText, Cream, wrap: true); T(BonusText.PerMove(locked.Id), L.Loadout.InfoBonus, Dim); return; }
        var b = MoveBrand.Of(id); var remix = RemixAttacks.Find(id); var trait = MoveTraits.Of(id); var hand = OffHands.Find(id); string icon = remix?.Icon ?? hand?.Icon;
        if (icon != null) { Icon(icon, Off(L.Loadout.RemixIcon, f)); T(name, L.Loadout.RemixName, Cream); T(b.Origin, L.Loadout.RemixOwner, Hex(b.TextColor)); }
        else { T(MoveBrand.Headline(name), L.Loadout.InfoName, Hex(b.TextColor), display.Measure(MoveBrand.Headline(name)) <= L.Loadout.InfoName.W); T(b.Origin, L.Loadout.InfoOwner, Hex(b.TextColor)); }
        void T2(string s, UiRect r, Rgba k, bool wrap = false) => Lit(s, Off(r, f), k, A.Start, wrap ? A.Start : A.Center, wrap);
        T2(BonusText.Fit(text, body, L.Loadout.InfoText.W, L.Loadout.TextLines), L.Loadout.InfoText, Dim, wrap: true);
        T2(remix != null ? "Extra" : hand != null ? "Charges" : trait.Name, L.Loadout.TraitName, Gold); T2(remix != null ? remix.Extra : hand != null ? BonusText.Throws(hand) : trait.Text, L.Loadout.TraitText, Cream, wrap: true); T2(remix != null ? "Ready when the Remix Meter is full" : hand != null ? "Throw it any time, even in the middle of a combo" : BonusText.PerMove(b.BossId), L.Loadout.InfoBonus, icon != null ? Dim : Hex(b.TextColor));
    }

    static void LoadoutButtons(bool viewOnly)
    {
        if (viewOnly) Text("View only. Change moves at the Shrine.", L.Loadout.ReadOnly, Gold, A.End, A.Center, wrap: true); else IconButton("dice_0", "Shuffle", L.Loadout.Dice);
        Button("Saved", L.Loadout.Saves); if (!viewOnly) { var m = L.Loadout.Mode; Img("btn_idle", m); Img("tab_white", Off(L.Loadout.ModeSuggested, m), BrightTeal); Text("Random", Off(L.Loadout.ModeRandom, m), Dim, A.Center); Text("Suggested", Off(L.Loadout.ModeSuggested, m), Cream, A.Center); }
    }
    static void IconButton(string icon, string text, UiRect r) { Img("btn_idle", r); Icon(icon, new(r.X + 11, r.Y, 20, r.H)); Text(text, new(r.X + 35, r.Y, r.W - 40, r.H), Cream); }

    /// <summary>The list and panel for every kind of entry, so the longest texts can be looked at.</summary>
    static void LoadoutOf(string file, string title, string[] ids, string[] names, string[] texts, int slot, int focus, Action last = null)
    {
        Begin(true); Heading("Stylish Slashing"); LoadoutButtons(false); LoadoutSlots(slot); SetRow(8, -1, -1); var l = L.Loadout.ListPanel; Img("panel_teal", l); Text(title, new(l.X + 14, l.Y + 7, 280, 14), Gold);
        int from = Math.Max(0, focus - L.Loadout.ListRows + 1); for (int i = 0; i < Math.Min(ids.Length, L.Loadout.ListRows); i++) LoadoutRow(i, ids[from + i], names[from + i], from + i == focus, from + i == 0); ScrollMark(L.Loadout.Bar, from, 4, 9);
        InfoBox(ids[focus], names[focus], texts[focus]); string[] then = null; if (slot < 5) { then = [.. Mixed]; then[slot] = ids[focus]; } Bonuses(Mixed, then); Prompts(("Enter", "Equip"), ("T", "Explain"), ("R", "Shuffle"), ("F", "Saved combos"), ("Esc", "Back")); last?.Invoke(); Save(file);
    }

    /// <summary>One moment of every painted scene as RemixCinema lays it out, without the camera move. Nothing when the pictures are not there.</summary>
    static void Cinema()
    {
        foreach (var a in RemixAttacks.All)
        {
            string folder = Path.Combine(pictures, "Remix", a.Art); if (!File.Exists(Path.Combine(folder, "back.png"))) continue;
            foreach (int frame in new[] { 1, 5 })
            {
                PixelCanvas Part(string n) => PngReader.Load(Path.Combine(folder, n + ".png")); PixelCanvas Cut(PixelCanvas s, int i, int w, int h) { var p = new PixelCanvas(w, h); p.Blit(s, -i * w, 0); return p; }
                int bar = L.Cinema.BarHeight(640, 360); var f = L.Cinema.Funky; c = new PixelCanvas(640, 360); c.Fill(Rgba.Hex("000000")); c.Blit(Part("back"), 0, bar); c.Blit(Cut(Part("funky"), frame, f.W, f.H), f.X, bar + f.Y); c.Blit(Part("front"), 0, bar); if (frame == 5) c.Blit(Cut(Part("burst"), 2, 640, 272), 0, bar);
                int y = 360 - L.Cinema.TitleY(bar) - L.Cinema.TitleH; Img("banner_ink", new(L.Cinema.TitleX, y, display.Measure(a.Name) + 40, L.Cinema.TitleH)); Text(a.Name, new(L.Cinema.TitleX + 18, y, 600, L.Cinema.TitleH), Hex(MoveBrand.Of(a.Id).TextColor), big: true); Save("cinema_" + a.Art + (frame == 5 ? "_blow" : ""));
            }
        }
    }

    static void SavedCombos()
    {
        Begin(true); Heading("Saved combos"); string[][] sets = [Mixed, MoveIds.Starting, MoveIds.PunkRat, [MoveIds.BassDropRemix, MoveIds.Rake, MoveIds.WubWubWaltzRemix, MoveIds.MeltdownRemix, MoveIds.FinalVerseRemix], [MoveIds.QuickDraw, MoveIds.GnawRemix, MoveIds.WubWubWaltzRemix, MoveIds.PrismSpiralRemix, MoveIds.ApocalypseRemix]]; const int focus = 3;
        for (int i = 0; i < 10; i++)
        {
            var r = L.Saves.Row.Row(i, L.Saves.RowStep); bool on = i == focus; Img(on ? "row_focus" : "row_idle", on ? new(r.X, r.Y, r.W + 9, r.H + 2) : r); Text((i + 1).ToString(), Off(L.Saves.Number, r), Gold, A.End); if (i >= sets.Length) { Text("Empty", new(r.X + L.Saves.Emblem.X, r.Y, 90, r.H), Dim); continue; }
            for (int k = 0; k < 5; k++) Icon(MoveBrand.Of(sets[i][k]).Emblem, Off(L.Saves.Emblem.Column(k, L.Saves.EmblemStep), r)); Text(BuildConfigs.Name(BuildConfigs.Of(sets[i])), Off(L.Saves.Set, r), on ? Cream : Dim); Icon("tech_dodge", Off(L.Saves.Tech, r)); Icon(i % 2 == 0 ? "remix_goat_16" : "remix_dub_16", Off(L.Saves.Remix, r)); if (i != 1) Icon(OffHands.All[i + 1].Icon + "_16", Off(L.Saves.Hand, r)); if (i == 4) Text("!", Off(L.Saves.Mark, r), Rgba.Hex("FF7A1A"), A.Center);
        }
        var p = L.Saves.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); Text("Combo 4", Off(L.Saves.Name, p), Gold, big: true); var set = BuildConfigs.Of(sets[focus]); Lit(BuildConfigs.Name(set), Off(L.Saves.SetName, p), Gold); Lit(BonusText.Config(set), Off(L.Saves.SetText, p), Dim);
        string[] n = [.. Enum.GetNames<ComboSlot>(), "Move Tech", "Remix", "Off-hand", "Katana"], names = ["Bass Drop Remix", "Rake", "Wub Wub Waltz Remix", "No longer known", "Final Verse Remix", "Dodge", "Guest List", "Mirror Ball", "Thousand Eyes"], ids = [.. sets[focus], MoveTechIds.Dodge, RemixAttacks.GuestList, OffHands.MirrorBall, KatanaIds.Dub];
        for (int i = 0; i < 9; i++) { var b = i == 8 ? MoveBrand.OfBoss(Katanas.BossOf(ids[i])) : MoveBrand.Of(ids[i]); Text(n[i], Off(L.Saves.Step.Row(i, L.Saves.StepStep), p), Dim); if (i != 3) Icon(b.Emblem, Off(L.Saves.StepEmblem.Row(i, L.Saves.StepStep), p)); Text(names[i], Off(L.Saves.StepName.Row(i, L.Saves.StepStep), p), i == 3 ? Rgba.Hex("FF7A1A") : Hex(b.TextColor)); }
        Text("That step keeps what you have now.", Off(L.Saves.Note, p), Rgba.Hex("FF7A1A"), A.Start, A.Start, wrap: true); Button("Load", Off(L.Saves.Load, p), 1); Button("Save here", Off(L.Saves.Save, p)); Button("Delete", Off(L.Saves.Delete, p)); Prompts(("Enter", "Load"), ("Esc", "Back")); Save("saved_combos");
    }

    static void Pie(UiRect r, int[] colors, int lit)
    {
        for (int y = 0; y < r.H; y++) for (int x = 0; x < r.W; x++) { int k = BonusPie.ColorAt(x, y, r.W, colors, lit); if (k >= 0) c.Set(r.X + x, r.Y + y, Hex(k)); }
    }

    static void Bonuses(IReadOnlyList<string> now, IReadOnlyList<string> then, bool whole = false)
    {
        var p = L.Loadout.Bonus; Img("panel_teal", p); Text(then != null ? whole ? "If you equip this set" : "If you equip this move" : "Build bonuses", Off(L.Loadout.BonusTitle, p), then != null ? Cream : Gold); var set = BuildConfigs.Of(then ?? now); bool swap = then != null && set != BuildConfigs.Of(now); Lit(BuildConfigs.Name(set), Off(L.Loadout.BonusTitle, p), swap ? Magenta : set == BuildConfig.None ? Dim : Gold, A.End); Lit(BonusText.Config(set), Off(L.Loadout.ConfigText, p), set == BuildConfig.None ? Dim : swap ? Gold : Cream); int i = 0; string fresh = then?.FirstOrDefault(m => !now.Contains(m));
        var slices = BonusText.Slices(then ?? now, fresh, out int lit); Pie(Off(L.Loadout.BonusPie, p), [.. slices.Select(s => s.Brand.Color)], lit); Worn(now, then);
        var lines = BonusText.Lines(now, then); if (lines.Count > L.Loadout.RoomyRows) { foreach (var line in lines) { var at = new UiRect(p.X, p.Y + L.Loadout.BonusTop + i++ * L.Loadout.TightStep, 0, 0); Text("x" + line.Moves, Off(L.Loadout.TightName, at), Hex(line.Brand.TextColor)); Lit(line.Short, Off(L.Loadout.TightText, at), line.Changed ? Gold : Hex(line.Brand.TextColor)); } return; }
        foreach (var line in lines)
        {
            var at = new UiRect(p.X, p.Y + L.Loadout.BonusTop + i++ * L.Loadout.RoomyStep, 0, 0); var words = line.Changed ? Gold : line.Moves == 0 ? Dim : Cream;
            Icon(line.Brand.Emblem, Off(L.Loadout.BonusEmblem, at)); Text("x" + line.Moves, Off(L.Loadout.BonusCount, at), Hex(line.Brand.TextColor)); Lit(line.First, Off(L.Loadout.BonusFirst, at), words); Lit(line.Second, Off(L.Loadout.BonusSecond, at), line.Second.Contains("%") ? words : Dim);
        }
    }

    static string wornKatana = KatanaIds.Funky, wornOutfit = OutfitIds.Classic;
    static void Worn(IReadOnlyList<string> now, IReadOnlyList<string> then)
    {
        var before = new BuildTotals(now, wornKatana, wornOutfit); var after = new BuildTotals(then ?? now, wornKatana, wornOutfit); int i = 0;
        foreach (var line in BonusText.Gear(wornKatana, wornOutfit, after, before, false, body, L.Loadout.Gear.W)) { var r = Off(L.Loadout.Gear.Row(i++, L.Loadout.GearStep), L.Loadout.Bonus); int x = body.Measure(line.Label) + BonusText.GearGap; Text(line.Label, r, Hex(line.Brand.TextColor)); Lit(line.Words, new(r.X + x, r.Y, r.W - x, r.H), Cream); Text(line.Total, r, line.Changed ? Gold : Cream, A.End); }
    }

    static void LoadoutRow(int row, string id, string name, bool focus, bool equipped)
    {
        var r = L.Loadout.List.Row(row, L.Loadout.ListStep); var b = MoveBrand.Of(id); Img(focus ? "btn_focus" : "btn_idle", focus ? new(r.X, r.Y, r.W + 10, r.H) : r); Img("edge_brand", new(r.X, r.Y, 11, r.H), Hex(b.Color)); int x = focus ? 22 : 14;
        Icon(b.Emblem, new(r.X + x + 1, r.Y, 15, r.H)); Text(name, new(r.X + x + 21, r.Y, r.W - 30, r.H), Cream); Text(equipped ? "Equipped" : b.Name, new(r.X, r.Y, r.W - 14, r.H), focus ? Cream : equipped ? Gold : Hex(b.TextColor), A.End);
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
        Img("vinyl", r, col); var s = Sprites.All[emblem].Px; int size = s.Width; double m = size / 2.0, a = degrees * Math.PI / 180, cos = Math.Cos(a), sin = Math.Sin(a); var l = Off(L.Jukebox.Label, r);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { double dx = x + .5 - m, dy = y + .5 - m; if (dx * dx + dy * dy <= m * m) c.Set(l.X + x, l.Y + y, s.Get((int)Math.Floor(dx * cos + dy * sin + m), (int)Math.Floor(-dx * sin + dy * cos + m))); }
        Icon("spindle", l); Img("arm_up", arm);
    }

    static readonly string[] PortraitFiles = ["metal_goat", "electro_flamingo", "bass_peacock", "mc_bamboo", "kurt_crowbain", "synth_hawk", "emo_owl", "punk_rat"];

    static void JukeboxBase()
    {
        Picture("bg_jukebox"); for (int i = 0; i < 14; i++) Img("bubble", L.Jukebox.Bubble(i, 40)); Text("Jukebox", L.Jukebox.Sign, Gold, A.Center, big: true);
    }

    static void JukeboxRoom(int count, int index, string name, int playing = -1)
    {
        JukeboxBase(); var b = BossCatalog.Bosses[index]; Rgba col = Hex(b.Color); Turntable(L.Jukebox.Record, L.Jukebox.Arm, b.Icon + "_48", col, 30);
        var s = L.Jukebox.Sleeve; Img("sleeve_art", s, col); Portrait(PortraitFiles[index], Off(L.Jukebox.Portrait, s)); var tag = Off(L.Jukebox.SleeveName, s); Img("white", tag, Ink); Text(b.ShortName, tag, Cream, A.Center); Img("sleeve_frame", s);
        Text(b.Name, L.Jukebox.Name, Hex(MoveBrand.OfBoss(b.Id).TextColor), A.Start, A.End, true, true); Text(b.Genre, L.Jukebox.Genre, Cream);
        var songs = TrackCatalog.Of(b.Id); int row = 0; foreach (var t in songs) { var r = L.Jukebox.TrackRow(row, songs.Length + 1); bool on = row == 1; if (on) Img("strip_ink", r); if (row == playing) Icon("arrow_right", new(r.X + 8, r.Y, 7, r.H)); Text(t.Name, new(r.X + 24, r.Y, r.W - 24, r.H), row == playing ? Gold : Cream); row++; }
        if (L.Jukebox.TrackRow(songs.Length, songs.Length + 1).Bottom > L.Jukebox.Tracks.Bottom) Bad("The songs run into the rack: " + b.Name); Text("Back to the Shrine music", new(L.Jukebox.TrackRow(row, songs.Length + 1).X + 24, L.Jukebox.TrackRow(row, songs.Length + 1).Y, 200, L.Jukebox.TrackStep(songs.Length + 1)), Dim); if (playing >= 0) Text("Playing: " + songs.ElementAt(playing).Name, L.Jukebox.Playing, Gold);
        Text(count == 1 ? "1 record so far" : $"Record {index + 1} of {count}", L.Jukebox.Caption, Dim); var shelf = L.Jukebox.Shelf(count);
        for (int i = 0; i < count; i++) { var r = L.Jukebox.RackSleeve(i, count); bool on = i == index; if (on) r = new(r.X, r.Y - L.Jukebox.RackLift, r.W, r.H); var o = BossCatalog.Bosses[i]; c.Rect(r.X + 2, r.Y + 2, r.W - 4, r.H - 4, Rgba.Lerp(Hex(o.Color), Ink, .45)); Icon(o.Icon + "_32", r); Img(on ? "sleeve_gold" : "sleeve_frame", r); }
        Img("shelf", shelf); if (count > 1) { Icon("arrow_left", new(shelf.X - 34, L.Jukebox.RackY, 28, 48)); Icon("arrow_right", new(shelf.Right + 6, L.Jukebox.RackY, 28, 48)); }
        footer = L.Jukebox.Hints; if (count > 1) Prompts(("WASD", "Browse"), ("Enter", "Play"), ("Esc", "Back")); else Prompts(("Enter", "Play"), ("Esc", "Back")); Save(name); footer = L.Footer;
    }

    static void JukeboxEmpty()
    {
        JukeboxBase(); Turntable(L.Jukebox.EmptyRecord, L.Jukebox.EmptyArm, "brand_funky_48", Magenta, 0); Text("No records yet", L.Jukebox.EmptyTitle, Gold, big: true);
        Text(EmptyJukebox, L.Jukebox.EmptyText, Cream, A.Start, A.Start, wrap: true); Button("Back", L.Jukebox.EmptyBack, 1); footer = L.Jukebox.Hints; Prompts(("Enter", "Select"), ("Esc", "Back")); Save("jukebox_empty"); footer = L.Footer;
    }

    const string EmptyJukebox = "Beat a boss on a Venture first. Their record lands right here, with every song of the fight on it.", EmptyArcade = "Beat a boss on a Venture first. After that they wait right here for a rematch, whenever you like.", OldWin = "Beaten before records were kept. A rematch sets your first grade and best time.";

    /// <param name="focus">0 to 3 for a step of practice, 4 for the intros, 5 for the big button.</param>
    static void Cabinet(int count, int index, int heat, int focus, string name, bool noRecord = false, bool skip = false)
    {
        Picture("bg_arcade"); Text("Rematch", L.Arcade.Sign, Gold, A.Center, big: true); var b = BossCatalog.Bosses[index]; var p = L.Arcade.Portrait; Fire(Off(L.Arcade.Fire, p), heat, 0); Portrait(PortraitFiles[index], new(p.X + 6, p.Y + 6, 96, 96)); Fire(Off(L.Arcade.Fire, p), Math.Min(heat, 1), 4); Img("arcade_frame", p);
        Text(b.Name, L.Arcade.Name, Hex(MoveBrand.OfBoss(b.Id).TextColor), big: true); Text(b.Genre, L.Arcade.Genre, Cream);
        if (noRecord) Text(OldWin, L.Arcade.Note, Cream, A.Start, A.Start, wrap: true);
        else
        {
            Grade("A", L.Arcade.Grade, 2, Magenta); Text("Best run", L.Arcade.Best, Gold); Text("All fights", L.Arcade.All, Gold); string[] rows = ["Time", "4:23", "Fastest", "4:02", "Hits taken", "12", "Won", "14", "Flasks", "3", "Lost", "27"]; int st = L.Arcade.LineStep; Rgba aqua = Rgba.Hex("4FE8E0");
            for (int i = 0; i < 3; i++) { Text(rows[i * 4], L.Arcade.Best.Row(i + 1, st), aqua); Text(rows[i * 4 + 1], L.Arcade.BestValue.Row(i + 1, st), Cream); Text(rows[i * 4 + 2], L.Arcade.All.Row(i + 1, st), aqua); Text(rows[i * 4 + 3], L.Arcade.AllValue.Row(i + 1, st), Cream); }
        }
        for (int i = 0; i < count; i++) { var r = L.Arcade.Rival(i, count); bool on = i == index; if (on) r = new(r.X, r.Y - L.Arcade.RackLift, r.W, r.H); var o = BossCatalog.Bosses[i]; c.Rect(r.X + 2, r.Y + 2, r.W - 4, r.H - 4, Rgba.Lerp(Hex(o.Color), Ink, .55)); Icon(o.Icon + "_32", r); if (on) Img("arcade_pick", r, Gold); else { var s = Sprites.All["arcade_pick"].Px; for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) if (s.Get(x, y).A > 0) c.Set(r.X + x, r.Y + y, Mul(s.Get(x, y), Rgba.Hex("4FE8E0")).WithAlpha(90)); } }
        if (count > 1) { var a = L.Arcade.Rival(0, count); var z = L.Arcade.Rival(count - 1, count); Icon("arrow_left", new(a.X - 34, a.Y, 28, a.H)); Icon("arrow_right", new(z.Right + 6, a.Y, 28, a.H)); }
        Text("How much have they practiced?", L.Arcade.HeatTitle, Gold);
        for (int i = 0; i < RematchHeat.Count; i++) { var r = L.Arcade.Heat.Column(i, L.Arcade.HeatStep); Img(i == heat ? i == focus ? "heat_on_focus" : "heat_on" : i == focus ? "heat_focus" : "heat_idle", r); Text(RematchHeat.Names[i], Off(L.Arcade.HeatName, r), i == heat ? Gold : Cream); for (int k = 0; k < i; k++) Icon("spark", Off(L.Arcade.Spark.Column(k, -8), r)); }
        Button("Boss intros: " + (skip ? "Skip" : "Play"), L.Arcade.Intros, focus == 4 ? 1 : 0); var go = L.Arcade.Start; Img(focus == 5 ? "arcade_start_on" : "arcade_start", go); Text("Fight", new(go.X, go.Y, go.W, go.H - 8), Cream, A.Center, big: true);
        if (count > 1) Prompts(("WASD", "Browse"), ("Enter", "Select"), ("Esc", "Back")); else Prompts(("Enter", "Select"), ("Esc", "Back")); Save(name);
    }

    static void CabinetEmpty()
    {
        Picture("bg_arcade"); Text("Rematch", L.Arcade.Sign, Gold, A.Center, big: true); Text("Nobody to play yet", L.Arcade.EmptyTitle, Gold, A.Center, big: true); Text(EmptyArcade, L.Arcade.EmptyText, Cream, A.Center, A.Start, wrap: true); Img("arcade_start", L.Arcade.Start, Rgba.Hex("666673")); Button("Back", L.Arcade.EmptyBack, 1); Prompts(("Esc", "Back")); Save("arcade_empty");
    }

    static void ClosetRoom(int all, int index, string name)
    {
        var window = new ListWindow(L.Closet.Hangers); window.Reset(all); window.Reveal(index); int count = Math.Min(all, window.Rows);
        Picture("bg_closet"); Text("Closet", L.Closet.Sign, Gold, A.Center, big: true);
        string set = index == 1 && File.Exists(Path.Combine(pictures, "Characters/funky_saturday/funky_saturday_idle.png")) ? "funky_saturday" : "funky";
        var strip = PngReader.Load(Path.Combine(pictures, "Characters", set, set + "_idle.png")); var frame = new PixelCanvas(192, strip.Height); frame.Blit(strip, 0, 0); c.Blit(frame.Upscale(2), L.Closet.FootX - 192, L.Closet.FootY - (strip.Height - 8) * 2);
        string[] art = ["robe_classic", "robe_saturday_night", "robe_tour_shirt", "robe_neon_rider", "robe_flannel_drifter", "robe_main_stage", "robe_golden_era", "robe_riot_gear", "robe_nocturne", "robe_headliner"];
        for (int i = 0; i < count; i++) { var r = L.Closet.Hanger(i, count); int o = window.At(i); bool on = o == index; if (on) r = new(r.X, r.Y + L.Closet.HangerDrop, r.W, r.H); if (on) Img("hanger_glow", new(r.X - 4, r.Y + 6, r.W + 8, r.H - 2)); Icon(art[o], r, on ? null : Rgba.Hex("9E8F8F")); if (o == 0) Icon("check", new(r.X + r.W - 14, r.Y + r.H - 14, 11, 9)); }
        var rail = L.Closet.Rail(count); Icon("arrow_left", new(rail.X - 34, rail.Y, 28, rail.H)); Icon("arrow_right", new(rail.Right + 6, rail.Y, 28, rail.H));
        Text(index == 9 ? "Headliner" : index == 1 ? "Saturday Night" : "Classic Funk", L.Closet.Name, Gold, big: true); Text(index == 9 ? HeadlinerText : index == 1 ? "Wide lapels, wider flares. Ivory and gold, ready for the dance floor." : "Teal, maroon and a straw hat. The look that started it all.", L.Closet.Blurb, Cream, A.Start, A.Start, wrap: true);
        Text($"{index + 1} of {all}", L.Closet.Count, Dim); if (index == 0) { var w = L.Closet.Worn; Img("tag_gold", w); Icon("check", new(w.X + 10, w.Y, 11, w.H)); Text("Worn", new(w.X + 26, w.Y, w.W - 32, w.H), Ink, shadow: false); Img("btn_press", new(L.Closet.Wear.X, L.Closet.Wear.Y, L.Closet.Wear.W + 10, 22)); Text("Wearing it", new(L.Closet.Wear.X + 24, L.Closet.Wear.Y, 150, 22), Dim); } else Button("Wear it", L.Closet.Wear, 1);
        Prompts(("WASD", "Browse"), ("Enter", "Wear"), ("Esc", "Back")); Save(name);
    }
}

using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

/// <summary>Still pictures of each screen, built from the shipped atlases and the game's own layout and text code.</summary>
static partial class Mocks
{
    static PixelFont body, display; static PixelCanvas bodyPx, displayPx, art, burst, c; static string outDir;
    static readonly Rgba White = new(255, 255, 255), Dim = Rgba.Hex("8FA09A");

    public static void Build(string root, string dir, string preview)
    {
        outDir = preview;
        body = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_body_map.txt"))); display = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_display_map.txt")));
        bodyPx = PngReader.Load(Path.Combine(dir, "font_body.png")); displayPx = PngReader.Load(Path.Combine(dir, "font_display.png")); burst = PngReader.Load(Path.Combine(dir, "bg_sunburst.png"));
        art = PngReader.Load(Path.Combine(root, "Assets/Sprites/UI/MainMenuBackground.png"));
        pictures = Path.Combine(root, "Assets/Art");
        // The real descriptions, read from the source because the move library needs Unity.
        moveTexts = [.. new[] { "RemixMoves", "StartingMoves" }.SelectMany(f => System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(Path.Combine(root, "Assets/Scripts/Player", f + ".cs")), @"Describe\(m, ""[^""]+"", ""([^""]+)""").Select(m => m.Groups[1].Value))];
        Check(); HandChecks(); HandIcons(); HudHands(); Burning(); RelicChecks(); RelicRoom(0, [100, 4, 63, 30, 25, 80, 41, 3, 25, 2, 900], [0, 3, 4], "relics"); int[] far = [100, 10, 63, 30, 9, 150, 41, 10, 60, 10, 12480]; RelicRoom(10, far, [0, 1], "relics_siphon"); RelicRoom(3, far, [0, 1], "relics_refill"); RelicRoom(4, far, [0, 1], "relics_locked"); RelicRoom(5, far, [0, 1], "relics_air"); RelicRoom(7, far, [7, 1], "relics_remix"); RelicRoom(8, far, [7, 8, 9], "relics_risk"); RelicRoom(9, far, [7, 1], "relics_steady"); Title(); Story(); Select(0); Select(1); Hud(); Dialogue(); Result(true); Result(false); Pause(); Options(); Loadout(); SavedCombos(); Cinema(); RemixHud(); NewIcons(); Credits(); Area(); Emblems(); LoadoutLocked(); Controls(false); Controls(true); Notes(File.ReadAllText(Path.Combine(root, "Assets/Resources/PatchNotes.txt")), 0, 0, "patch_notes"); Notes(File.ReadAllText(Path.Combine(root, "Assets/Resources/PatchNotes.txt")), 0, 9999, "patch_notes_end"); Notes(ManyVersions(), 3, 40, "patch_notes_many"); Notes("", -1, 0, "patch_notes_missing"); Callouts(); Untouchable();
        JukeboxRoom(1, 0, "jukebox_one"); JukeboxRoom(8, 1, "jukebox", 2); JukeboxRoom(8, 6, "jukebox_owl", 3); JukeboxEmpty(); Cabinet(8, 1, 2, 5, "arcade"); Cabinet(8, 6, 0, 3, "arcade_calm"); Cabinet(8, 0, 3, 4, "arcade_hot", skip: true); Cabinet(1, 0, 1, 1, "arcade_one", true); CabinetEmpty(); ClosetRoom(2, 1, "closet"); ClosetRoom(10, 9, "closet_ten");
        TermChecks(); GlossaryRoom("Combo", "glossary"); GlossaryRoom("Solo", "glossary_step"); GlossaryRoom("Showtime", "glossary_bonus"); Numbers(); TermCards();
        LoadoutSet("loadout_set", 1, true, Mixed, "Spotlight Step, Flash Dance, Glitter Burst, Star Spin, Supernova Finale."); LoadoutSet("loadout_set_locked", 6, false, Mixed, ""); HudFlask(); HudEight();
        PngReader.Load(Path.Combine(dir, "ui_atlas.png")).Upscale(2).SavePng(Path.Combine(outDir, "atlas.png"));
        if (misfits.Count > 0) throw new InvalidOperationException(string.Join("\n", misfits.Distinct()));
    }

    static readonly List<string> misfits = [];
    static void Bad(string what) => misfits.Add(what);

    /// <summary>Fails the build when catalog text no longer fits its place.</summary>
    static void Check()
    {
        void Fits(PixelFont f, string s, UiRect r, bool wrap)
        {
            int widest = (wrap ? s.Split(' ') : [s]).Max(f.Measure);
            if (widest > r.W || f.MeasureHeight(s, wrap ? r.W : 0) > r.H) Bad($"[{f.Measure(s)}] Text does not fit {r.W}x{r.H}: {s}");
        }
        for (int i = 0; i < 9; i++)
        {
            var b = BossCatalog.Cell(i);
            Fits(body, b.ShortName, L.Select.Name, false); Fits(display, b.Name, L.Select.BigName, true); Fits(body, b.Genre, L.Select.Genre, true); Fits(body, b.Blurb, L.Select.Blurb, true);
            Fits(body, b.LeisureArea, L.Select.PlaceName, false); Fits(body, b.Arena, L.Select.PlaceName, false); Fits(body, b.Name, L.Hud.BossName, false);
        }
        foreach (string s in Enum.GetNames<ComboSlot>()) Fits(body, s, L.Hud.ComboName, false);
        foreach (var b in BossCatalog.Bosses)
        {
            Fits(display, b.Name, L.Jukebox.Name, true); Fits(body, b.Genre, L.Jukebox.Genre, false); Fits(body, b.ShortName, L.Jukebox.SleeveName, false); Fits(display, b.Name, L.Arcade.Name, false); Fits(body, b.Genre, L.Arcade.Genre, false);
            Fits(body, "All five " + MoveBrand.OfBoss(b.Id).Name + " moves", L.Loadout.InfoName, false);
            foreach (string place in new[] { b.LeisureArea, b.Arena, "Funky Shrine" }) if (L.Overlay.Location.X + 9 + body.Measure(place) > L.Hud.Combo.X - 2) Bad("Place name runs into the combo: " + place);
        }
        Fits(body, EmptyJukebox, L.Jukebox.EmptyText, true); Fits(display, "No records yet", L.Jukebox.EmptyTitle, false); Fits(body, EmptyArcade, L.Arcade.EmptyText, true); Fits(display, "Nobody to play yet", L.Arcade.EmptyTitle, false); Fits(body, OldWin, L.Arcade.Note, true);
        foreach (var b in BossCatalog.Bosses) foreach (var t in TrackCatalog.Of(b.Id)) { Fits(body, t.Name, new(0, 0, L.Jukebox.Tracks.W - 24, 16), false); Fits(body, "Playing: " + t.Name, L.Jukebox.Playing, false); }
        foreach (string s in new[] { "Hits taken", "Flasks", "Time" }) Fits(body, s, new(0, 0, L.Arcade.BestValue.X - L.Arcade.Best.X - 6, 12), false); foreach (string s in new[] { "Fastest", "Won", "Lost" }) Fits(body, s, new(0, 0, L.Arcade.AllValue.X - L.Arcade.All.X - 6, 12), false); Fits(body, "59:59", L.Arcade.BestValue, false); Fits(body, "Boss intros: Play", new(0, 0, L.Arcade.Intros.W - 30, 12), false);
        Fits(body, BuildConfigs.Reward(BuildConfig.SoloAct) + ". Everything besides the five moves stays as it is.", L.Loadout.TraitText, true); Fits(body, HeadlinerText, L.Closet.Blurb, true);
        foreach (string s in new[] { "Classic Funk", "Saturday Night", "Headliner" }) Fits(display, s, L.Closet.Name, false);
        foreach (string s in new[] { "Teal, maroon and a straw hat. The look that started it all.", "Wide lapels, wider flares. Ivory and gold, ready for the dance floor." }) Fits(body, s, L.Closet.Blurb, true);
        foreach (string s in new[] { "Perfect dodges", "Flasks regained", "Phase reached" }) Fits(body, s, L.Result.Stat, false);
        foreach (string s in new[] { "Horn Rush Remix", "Iron Cleave Remix", "Forge Hammer Remix", "Steel Tempest Remix", "Apocalypse Remix", "Iron Guard", "Funky Cyclone", "Unknown remix", "Spotlight Step" }) Fits(display, MoveBrand.Headline(s), L.Loadout.InfoName, false);
        foreach (var t in MoveTraits.All) { Fits(body, t.Name, L.Loadout.TraitName, false); Fits(body, t.Text, L.Loadout.TraitText, true); }
        foreach (var a in RemixAttacks.All) { Fits(body, a.Name, L.Loadout.RemixName, false); Fits(body, a.Name, new(0, 0, 155, 16), false); Fits(body, a.Extra, L.Loadout.TraitText, true); Fits(body, BonusText.Fit(a.Text, body, L.Loadout.InfoText.W, L.Loadout.TextLines), L.Loadout.InfoText, true); }
        foreach (string s in moveTexts) { string cut = BonusText.Fit(s, body, L.Loadout.InfoText.W, L.Loadout.TextLines); Fits(body, cut, L.Loadout.InfoText, true); if (cut != s) Console.WriteLine("Shortened in the loadout: " + s + " -> " + cut); }
        foreach (var set in Enum.GetValues<BuildConfig>()) { Fits(body, BonusText.Config(set), L.Loadout.ConfigText, false); Fits(body, BonusText.Config(set), L.Saves.SetText, false); Fits(body, BuildConfigs.Name(set), L.Saves.Set, false); if (body.Measure("If you equip this move  " + BuildConfigs.Name(set)) > L.Loadout.BonusTitle.W) Bad("No room for " + set); }
        Fits(body, "View only. Change moves at the Shrine.", L.Loadout.ReadOnly, true); Fits(body, "Loading keeps your current move for that step.", L.Saves.Note, true); Fits(body, "Move Tech", L.Saves.Step, false); foreach (string s in OptionNotes) Fits(body, s, L.Options.Note, false); Fits(body, "Off balance!", L.Hud.BalanceWord, false);
        foreach (var line in BonusText.Lines([.. MoveIds.Starting, .. BossCatalog.Bosses.SelectMany(b => MoveIds.SetOf(b.Id))])) { Fits(body, line.First, L.Loadout.BonusFirst, false); Fits(body, line.Second, L.Loadout.BonusSecond, false); }
        // One line each is only used from four owners up, so nobody has more than two moves then.
        foreach (var line in BonusText.Lines([.. MoveIds.Starting[..2], .. BossCatalog.Bosses.SelectMany(b => MoveIds.SetOf(b.Id)[..2])])) Fits(body, line.Short, L.Loadout.TightText, false);
        foreach (var b in BossCatalog.Bosses) { Fits(body, BonusText.PerMove(b.Id), L.Loadout.InfoBonus, false); }
        Fits(body, RewardLine, L.Result.Line, true); Fits(body, "12:34   15 hits   3 flasks   1 regained   22 perfect dodges", L.Records.Best, false);
        Fits(body, "Staggered", L.Hud.StaggerWord, false); Fits(body, "+25% damage", L.Hud.ShowtimeText, false); Fits(display, "Staggered!", new(0, 0, 220, 28), false); Fits(body, "UNTOUCHABLE", new(0, 0, L.Hud.Untouchable.W - 40, 16), false);
        foreach (var row in ControlsGuide.Rows)
        {
            Fits(body, row.Name, L.Controls.Name, false);
            foreach (var (pieces, kind, r) in new[] { (row.Keyboard, InputKind.KeyboardMouse, L.Controls.Keyboard), (row.Gamepad, InputKind.Xbox, L.Controls.Gamepad), (row.Gamepad, InputKind.PlayStation, L.Controls.Gamepad) })
                if (pieces.Sum(p => PieceWidth(p, kind) + L.Controls.Gap) - L.Controls.Gap > r.W) Bad("Controls row too wide: " + row.Name);
        }
    }

    static void Begin(bool backdrop) { c = new PixelCanvas(640, 360); c.Fill(Ink); if (backdrop) c.Blit(burst, -160, -90); }
    static void Save(string name) => c.Upscale(2).SavePng(Path.Combine(outDir, name + ".png"));
    static UiRect Off(UiRect r, UiRect by) => new(r.X + by.X, r.Y + by.Y, r.W, r.H);
    static Rgba Mul(Rgba a, Rgba t) => new((byte)(a.R * t.R / 255), (byte)(a.G * t.G / 255), (byte)(a.B * t.B / 255), (byte)(a.A * t.A / 255));

    static void Img(string name, UiRect r, Rgba? tint = null)
    {
        var s = Sprites.All[name]; Rgba t = tint ?? White; int W = s.Px.Width, H = s.Px.Height;
        int Map(int v, int size, int src, int lo, int hi) => v < lo ? v : v >= size - hi ? src - (size - v) : lo + (v - lo) * (src - lo - hi) / Math.Max(1, size - lo - hi);
        for (int y = 0; y < r.H; y++) for (int x = 0; x < r.W; x++) c.Set(r.X + x, r.Y + y, Mul(s.Px.Get(Map(x, r.W, W, s.L, s.R), Map(y, r.H, H, s.T, s.B)), t));
    }
    static void Icon(string name, UiRect r, Rgba? tint = null) { var p = Sprites.All[name].Px; Img(name, new(r.X + (r.W - p.Width) / 2, r.Y + (r.H - p.Height) / 2, p.Width, p.Height), tint); }

    static void Text(string s, UiRect r, Rgba col, A h = A.Start, A v = A.Center, bool big = false, bool wrap = false, bool shadow = true)
    {
        var f = big ? display : body; var px = big ? displayPx : bodyPx;
        foreach (int d in !shadow ? new[] { 0 } : big ? [2, 1, 0] : [1, 0]) foreach (var g in f.Layout(s, r.W, r.H, h, v, wrap))
            for (int y = 0; y < g.Glyph.H; y++) for (int x = 0; x < g.Glyph.W; x++) { var p = px.Get(g.Glyph.X + x, g.Glyph.Y + y); if (p.A > 0) c.Set(r.X + g.X + x + d, r.Y + g.Y + y + d, d > 0 ? Ink : Mul(p, col)); }
    }
    static void Button(string s, UiRect r, int state = 0, bool center = false)
    {
        if (state == 1) r = new(r.X, r.Y, r.W + 10, r.H);
        Img(state == 1 ? "btn_focus" : state == 2 ? "btn_off" : "btn_idle", r); Text(s, new(r.X + (state == 1 ? 24 : 18), r.Y, r.W - 30, r.H), state == 2 ? Dim : Cream, center ? A.Center : A.Start);
    }
    static void Heading(string s) { Img("banner_ink", new(L.Heading.X, L.Heading.Y, display.Measure(s) + 40, 28)); Text(s, new(L.Heading.X + 18, L.Heading.Y, 600, 28), Gold, big: true); }
    static UiRect footer = L.Footer;
    static void Prompts(params (string key, string text)[] p)
    {
        int x = footer.Right;
        foreach (var (k, t) in p.Reverse()) { int w = body.Measure(t); x -= w; Text(t, new(x, footer.Y, w, 16), Cream); int kw = Math.Max(16, body.Measure(k) + 10); x -= kw + 4; Key(k, x, footer.Y); x -= 12; }
    }
    static void Key(string k, int x, int y) { int w = Math.Max(16, body.Measure(k) + 10); Img("key", new(x, y, w, 16)); foreach (var g in body.Layout(k, w, 13, A.Center, A.Center, false)) for (int j = 0; j < g.Glyph.H; j++) for (int i = 0; i < g.Glyph.W; i++) if (bodyPx.Get(g.Glyph.X + i, g.Glyph.Y + j).A > 0) c.Set(x + g.X + i, y + g.Y + j, Ink); }
    static void Picture(double sx, double sy, double sw, UiRect r) => c.Blit(PngReader.Sample(art, sx, sy, sw, sw * r.H / r.W, r.W, r.H), r.X, r.Y);
    static void Shade(byte a) => c.Rect(0, 0, 640, 360, Ink.WithAlpha(a));

    static void Title()
    {
        Begin(false); Picture(0, 0, 1024, L.Full);
        for (int x = 0; x < 640; x += 8) Img("shade_down", new(x, 200, 8, 160));
        string[] items = ["New Game", "Continue", "Records", "Options", "Controls", "Patch Notes", "Credits", "Quit"];
        c.Rect(0, 332, 640, 28, Ink.WithAlpha(219)); c.Rect(0, 331, 640, 1, Gold); int words = items.Sum(t => body.Measure(t) + L.Title.TabPadding), at = 320 - (words + 8 * (items.Length - 1)) / 2;
        for (int i = 0; i < items.Length; i++) { int w = body.Measure(items[i]) + L.Title.TabPadding; if (i == 1) Img("btn_focus", new(at, 334, w, 24)); Text(items[i], new(at, 332, w, 28), Cream, A.Center); if (i == 5) Text("New", new(at, 320, w, 12), Gold, A.Center); at += w + 8; }
        Img("banner_sub", L.Title.Subtitle); Text("Stylish Samurai", L.Title.Subtitle, Gold, A.Center, big: true); Prompts(("Enter", "Select")); Save("title");
    }
    static void Story()
    {
        Begin(false); var r = L.Story.Picture; Img("portrait_frame", new(r.X - 6, r.Y - 6, r.W + 12, r.H + 12)); Picture(300, 250, 560, r);
        Text("Armed with his blade and unmatched style...\n\nThe journey begins.", L.Story.Text, Cream, A.Center, A.Start, wrap: true);
        for (int i = 0; i < 3; i++) Icon(i == 1 ? "dot_on" : "dot_off", L.Story.Dots.Column(i, 18)); Prompts(("Enter", "Next"), ("Esc", "Skip")); Save("story");
    }
    static void Select(int focusCell)
    {
        Begin(true); Heading("Choose your duel");
        for (int i = 0; i < 9; i++)
        {
            var b = BossCatalog.Cell(i); var r = new UiRect(L.Select.Cell.X + i % 3 * L.Select.StepX, L.Select.Cell.Y + i / 3 * L.Select.StepY, L.Select.Cell.W, L.Select.Cell.H);
            bool open = i is 0 or 4 or 1, focus = i == focusCell; Img(focus ? "cell_focus" : open ? "cell_idle" : "cell_off", focus ? new(r.X - 2, r.Y - 2, r.W + 6, r.H + 6) : r);
            Icon(b.Icon + "_48", Off(L.Select.Icon, r), open ? null : Rgba.Hex("4A5A62"));
            if (!open) Icon("lock", new(r.X + r.W / 2 + 14, r.Y + 40, 14, 13));
            Text(b.ShortName, Off(L.Select.Name, r), open ? Cream : Dim, A.Center); if (open) c.Rect(r.X + 20, r.Y + 75, 60, 2, Rgba.Hex(b.Color.ToString("X6")));
            else Text("Not ready yet", Off(L.Select.Status, r), Rgba.Hex("6E8088"), A.Center);
            if (i == 1) Icon("slash", Off(new(6, 1, 88, 58), r));
        }
        var d = L.Select.Details; var m = BossCatalog.Bosses[focusCell]; Rgba col = Rgba.Hex(m.Color.ToString("X6")); Img("panel_gold", new(d.X, d.Y, d.W + 3, d.H + 3)); Icon(m.Icon + "_96", L.Select.BigIcon); if (focusCell == 1) Icon("slash_big", L.Select.BigIcon);
        Text(m.Name, L.Select.BigName, col, A.Start, A.Start, true, true); Text(m.Genre, L.Select.Genre, Cream, A.Start, A.Start, wrap: true);
        Text(m.Blurb, L.Select.Blurb, Cream, A.Start, A.Start, wrap: true); Text("Meet at", L.Select.Place, Dim); Text(m.LeisureArea, L.Select.PlaceName, Cream); Text("Duel at", L.Select.Place.Row(1, 16), Dim); Text(m.Arena, L.Select.PlaceName.Row(1, 16), Cream);
        Img("tab_white", L.Select.State, col); Text(focusCell == 0 ? "Ready to duel" : "Defeated", L.Select.State, Ink, A.Center, shadow: false); Prompts(("WASD", "Choose"), ("Enter", "Go"), ("Esc", "Shrine")); Save(focusCell == 0 ? "select" : "select_cleared");
    }
    static void Bar(UiRect r, double chip, double now, Rgba col, string frame) { Img(frame, r); int w = r.W - 6; Img("bar_fill", new(r.X + 3, r.Y + 3, (int)(w * chip), 10), Cream); Img("bar_fill", new(r.X + 3, r.Y + 3, (int)(w * now), 10), col); }
    static void HudParts(string hand = OffHands.Kunai, int left = 2, float next = .5f, int shake = 0, int lift = 0)
    {
        Bar(L.Hud.Health, .78, .62, BrightTeal, "bar_frame"); Icon("icon_funky_32", L.Hud.Badge); Flasks(2, 0, false);
        Piece(ControlsGuide.Hint(PromptAction.Heal, hudKind), hudKind, L.Hud.FlaskKey.X, L.Hud.FlaskKey.Y); Tech(MoveBrand.Of(MoveTechIds.IronGuard), "tech_guard"); Hand(hand, left, next, shake, lift);
        Combo(Mixed, 1);
        Bar(L.Hud.BossHealth, .9, .8, Rgba.Hex("FF7A1A"), "bar_frame_boss"); Text("Stagger", L.Hud.StaggerWord, Cream); var st = L.Hud.Stagger; Img("track", new(st.X - 1, st.Y - 1, st.W + 2, st.H + 2)); Img("track_fill", new(st.X + 1, st.Y + 1, 118, st.H - 2), Gold);
        Meter(.55, false); for (int i = 0; i < 5; i++) Icon(i < 3 ? "act_on" : "act_off", Off(L.Hud.Showtime.Column(i, L.Hud.ShowtimeStep), new(0, L.Hud.ShowtimeDrop, 0, 0)), i < 3 ? Rgba.Hex("4FE8E0") : null); Text("+15% damage", Off(L.Hud.ShowtimeText, new(0, L.Hud.ShowtimeDrop, 0, 0)), Rgba.Hex("4FE8E0"));
        Text("Metal Goat", L.Hud.BossName, Cream); for (int i = 0; i < 3; i++) Icon(i < 1 ? "act_on" : "act_off", L.Hud.Act.Column(i, L.Hud.ActStep), i < 1 ? Gold : null);
    }
    static void Field() { Begin(true); c.Rect(0, 280, 640, 80, Rgba.Hex("241C22")); c.Rect(0, 280, 640, 2, Ember); }
    static void Hud() { Field(); HudParts(); var r = L.Overlay.Prompt; Img("strip_ink", new(252, 240, 136, 22)); Key("E", 268, 243); Text("Open the gate", new(290, 240, 90, 22), Cream); r = L.Overlay.Toast; Img("strip_ink", r); Icon("check", new(r.X + 12, r.Y, 11, 22)); Text("Game saved", new(r.X + 30, r.Y, 90, 22), Cream); Save("hud"); }
    static void Dialogue()
    {
        Field(); HudParts(); var d = L.Dialogue.Panel; Img("panel_gold", new(d.X, d.Y, d.W + 3, d.H + 3)); Img("portrait_frame", L.Dialogue.Portrait); Icon("icon_metal_48", L.Dialogue.Portrait); Img("tag_gold", L.Dialogue.Name); Text("Metal Goat", new(L.Dialogue.Name.X + 14, L.Dialogue.Name.Y, 160, 20), Ink, shadow: false);
        Text("You walked all this way to stand in front of my amps? Then I hope your ears are ready, little monkey.", L.Dialogue.Text, Cream, A.Start, A.Start, wrap: true); Img("arrow_down", new(L.Dialogue.Next.X, L.Dialogue.Next.Y, 12, 7)); Icon("mouse_left", L.Dialogue.NextButton); Save("dialogue");
    }
    static void Result(bool won)
    {
        Field(); Shade(170); Img(won ? "banner_big" : "banner_dark", L.Result.Banner); Text(won ? "Victory" : "Defeated", L.Result.Banner, won ? Cream : Dim, A.Center, big: true); Img("panel_teal", L.Result.Panel); Portrait(won ? "metal_goat" : "funky", L.Result.Portrait, won ? null : Rgba.Hex("99A6B3")); if (won) Icon("slash_big", L.Result.Portrait);
        string[] names = ["Time", "Hits taken", "Perfect dodges", "Flasks used", "Flasks regained", won ? "Score" : "Phase reached"], values = ["4:23", "2", "12", "3", "1", won ? "94 of 100" : "3"];
        for (int i = 0; i < 6; i++) { Text(names[i], L.Result.Stat.Row(i, L.Result.StatStep), Dim); Text(values[i], L.Result.StatValue.Row(i, L.Result.StatStep), Cream); }
        if (won) { Grade("S", L.Result.Grade, 3, Gold); Text("New best run!", L.Result.GradeNote, Gold, A.Center); }
        Text(won ? RewardLine : "Shake it off. Another round?", L.Result.Line, Cream, A.Center, A.Start, wrap: true); if (won) Button("Return to Shrine", L.Result.Button, 1, true); else { Button("Retry", L.Result.FirstOfTwo, 1, true); Button("Return to Shrine", L.Result.FirstOfTwo.Row(1, L.Result.ButtonStep), 0, true); } Prompts(("Enter", "Select")); Save(won ? "victory" : "defeat");
    }
    static void Pause()
    {
        Field(); HudParts(); Shade(150); var p = L.Pause.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); Text("Paused", new(p.X, p.Y + 14, p.W, 24), Gold, A.Center, big: true);
        string[] s = ["Resume", "View Loadout", "View Relics", "Glossary", "Options", "Controls", "Return to Shrine", "Quit to Title"]; for (int i = 0; i < s.Length; i++) Button(s[i], L.Pause.Items.Row(i, L.Pause.Step), i == 0 ? 1 : 0); Prompts(("Enter", "Select"), ("Esc", "Resume")); Save("pause");
    }
    static void Options()
    {
        Begin(true); Heading("Options"); var p = L.Options.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); string[] s = ["Master volume", "Music volume", "Effects volume", "Screen shake", "Reduced flashing", "Fullscreen", "Combo name pop-ups", "Damage numbers", "Remix cinematics", "Hold to attack"]; double[] v = [.8, .7, 1, .5];
        for (int i = 0; i < s.Length; i++)
        {
            var r = L.Options.Rows.Row(i, L.Options.Step); if (i == 7) Img("strip_ink", new(r.X, r.Y + 1, r.W, 22), White); if (i == 7) Img("arrow_right", new(r.X + 10, r.Y + 6, 7, 11)); Text(s[i], new(r.X + 24, r.Y, 150, 24), i == 7 ? Gold : Cream);
            if (i < 4) { Img("track", new(r.X + 170, r.Y + 8, 140, 8)); Img("track_fill", new(r.X + 172, r.Y + 10, (int)(136 * v[i]), 4), BrightTeal); Img("knob", new(r.X + 164 + (int)(136 * v[i]), r.Y + 4, 12, 16)); Text((int)(v[i] * 100) + "%", new(r.X + 318, r.Y, 44, 24), Cream, A.End); }
            else { Img(i == 4 ? "toggle_off" : "toggle_on", new(r.X + 170, r.Y + 4, 36, 16)); Text(i == 4 ? "Off" : "On", new(r.X + 214, r.Y, 40, 24), Cream); }
        }
        Text(OptionNotes[2], L.Options.Note, Dim); Button("Controls", L.Options.Controls, 0, true); Button("Back", L.Options.Back, 0, true); Prompts(("WASD", "Adjust"), ("Esc", "Back")); Save("options");
    }
    static void Loadout()
    {
        string Told(string start) => moveTexts.First(t => t.StartsWith(start));
        LoadoutOf("loadout", "Moves for Chorus", [MoveIds.BananaBoogie, MoveIds.ForgeHammerRemix, MoveIds.BrokenChordRemix, MoveIds.WubWubWaltzRemix, MoveIds.DumpsterDiveRemix], ["Banana Boogie", "Forge Hammer Remix", "Broken Chord Remix", "Wub Wub Waltz Remix", "Dumpster Dive Remix"], ["", Told("Leap up and slam"), Told("Windmill your arm"), "", ""], 2, 2);
        LoadoutOf("loadout_remix", "Remix Attacks", [.. RemixAttacks.All.Select(a => a.Id)], [.. RemixAttacks.All.Select(a => a.Name)], [.. RemixAttacks.All.Select(a => a.Text)], 6, 1);
        LoadoutOf("loadout_hand", "Things to throw", [.. OffHands.All.Select(h => h.Id)], [.. OffHands.All.Select(h => h.Name)], [.. OffHands.All.Select(h => h.Text)], 7, 4);
        LoadoutOf("loadout_long", "Moves for Closer", [MoveIds.Execution, MoveIds.AnarchyRemix, MoveIds.LastEncoreRemix, MoveIds.FinalTransmissionRemix], ["Execution", "Anarchy Remix", "Last Encore Remix", "Final Transmission Remix"], ["", Told("Stick a lit"), Told("Leap up and smash"), Told("Spring back")], 4, 3);
    }
    static InputKind hudKind = InputKind.KeyboardMouse;
    static int PieceWidth(ControlPiece p, InputKind k) => p.Word != null ? body.Measure(p.Word) : p.Key != null ? Math.Max(16, body.Measure(p.Key) + 10) : Sprites.All[p.Sprite(k)].Px.Width;
    static int Piece(ControlPiece p, InputKind k, int x, int y)
    {
        int w = PieceWidth(p, k); if (p.Word != null) Text(p.Word, new(x, y, w, 16), Dim); else if (p.Key != null) Key(p.Key, x, y); else Img(p.Sprite(k), new(x, y, w, 16)); return w;
    }
    static void ScrollMark(UiRect r, int offset, int visible, int total) { if (total <= visible) return; int h = Math.Max(12, r.H * visible / total); c.Rect(r.X, r.Y, r.W, r.H, DeepTeal); c.Rect(r.X, r.Y + (r.H - h) * offset / (total - visible), r.W, h, Gold); }

    static void LoadoutLocked()
    {
        Begin(true); Heading("Stylish Slashing"); LoadoutButtons(true); string[] mv = ["Quick Draw", "Rake", "Banana Boogie", "Funky Cyclone", "Execution", "Dodge"];
        LoadoutSlots(0); SetRow(1, -1, -1);
        var l = L.Loadout.ListPanel; Img("panel_teal", l); Text("Moves for Opener", new(l.X + 14, l.Y + 7, 280, 14), Gold); var window = new ListWindow(L.Loadout.ListRows); window.Reset(13); window.Scroll(3); int focus = 2;
        for (int i = 0; i < window.Rows; i++)
        {
            var r = L.Loadout.List.Row(i, L.Loadout.ListStep); int e = window.At(i); if (e < 5) { Button(mv[e], r); if (e == 0) Text("Equipped", new(r.X, r.Y, r.W - 14, r.H), Gold, A.End); continue; }
            var b = BossCatalog.Bosses[e - 5]; Img(i == focus ? "btn_press" : "btn_off", i == focus ? new(r.X, r.Y, r.W + 10, r.H) : r); Icon("lock_steel", new(r.X + 14, r.Y, 14, r.H)); Icon(b.Icon + "_15", new(r.X + 33, r.Y, 15, r.H), Rgba.Hex("8C9EA3")); Text(b.ShortName, new(r.X + 53, r.Y, 150, r.H), Dim); Text("Unknown remix", new(r.X, r.Y, r.W - 14, r.H), Dim, A.End);
        }
        ScrollMark(L.Loadout.Bar, window.Offset, window.Rows, window.Count); InfoBox(null, "Unknown remix", "", BossCatalog.Bosses[2]); Bonuses(Mixed, null); Prompts(("F", "Saved combos"), ("Esc", "Back")); Save("loadout_locked");
    }

    static void Controls(bool ps)
    {
        Begin(true); Heading("Controls"); var p = L.Controls.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); Text("Keyboard and mouse", new(L.Controls.Keyboard.X, L.Controls.HeaderY, 214, 16), Gold); Text("Gamepad", new(L.Controls.Gamepad.X, L.Controls.HeaderY, 186, 16), Gold);
        for (int i = 0; i < ControlsGuide.Rows.Length; i++)
        {
            var row = ControlsGuide.Rows[i]; if (i > 0) c.Rect(L.Controls.Name.X, L.Controls.Name.Y + i * L.Controls.Step - L.Controls.LineUp - 1, p.W - 36, 1, Midnight); Text(row.Name, L.Controls.Name.Row(i, L.Controls.Step), Cream);
            foreach (var (pieces, kind, start) in new[] { (row.Keyboard, InputKind.KeyboardMouse, L.Controls.Keyboard), (row.Gamepad, ps ? InputKind.PlayStation : InputKind.Xbox, L.Controls.Gamepad) }) { int x = start.X; foreach (var piece in pieces) x += Piece(piece, kind, x, start.Y + i * L.Controls.Step) + L.Controls.Gap; }
        }
        Button("Glossary", L.Controls.Glossary, 0, true); Button("Back", L.Controls.Back, 1, true); Prompts(("Esc", "Back")); Save(ps ? "controls_ps" : "controls");
    }

    static string ManyVersions() => string.Join("\n", Enumerable.Range(0, 20).Select(i => $"# {2.0 - i * .1:0.0} | Update number {20 - i} | {i + 1} December 2026\n> A short summary.\n## Fights\n" + string.Concat(Enumerable.Repeat("- A sample bullet that is long enough to wrap onto a second row of the notes panel, to prove that wrapping works.\n", 9))));

    static void Notes(string file, int focus, int scroll, string name)
    {
        var versions = PatchNotesParser.Parse(file); if (focus >= 0 && versions.Count == 0) Bad("Patch notes did not parse");
        Begin(true); Heading("Patch Notes"); var window = new ListWindow(L.Patch.ListRows); window.Reset(versions.Count);
        for (int i = 0; i < window.Rows && window.At(i) >= 0; i++) { var v = versions[window.At(i)]; string t = v.Number + "  " + v.Date; Button(v.Date != "" && body.Measure(t) <= L.Patch.List.W - 30 ? t : v.Number, L.Patch.List.Row(i, L.Patch.ListStep), i == focus ? 1 : 0); }
        ScrollMark(L.Patch.ListBar, window.Offset, window.Rows, window.Count); Img("panel_teal", L.Patch.Panel);
        var view = L.Patch.View; var screen = c; int tall = 0;
        for (int pass = 0; pass < 2; pass++) // first measure, then draw into a tall page and cut the visible part out
        {
            c = new PixelCanvas(640, 4000); int y = 0;
            void Write(string s, Rgba col, int indent, int gap, bool big = false) { int w = view.W - indent - 2, h = (big ? display : body).MeasureHeight(s, w); Text(s, new(indent, y, w, h + 2), col, A.Start, A.Start, big, true); y += h + 2 + gap; }
            if (focus < 0) Write("No patch notes here right now.\nThe game itself is ready to play!", Cream, 0, 0);
            else
            {
                var v = versions[focus]; Write(v.Title, Gold, 0, 8, true); if (v.Date != "") Write("Version " + v.Number + "  -  " + v.Date, Dim, 0, 8); if (v.Summary != "") Write(v.Summary, Cream, 0, 4);
                foreach (var s in v.Sections) { y += 10; if (s.Title != "") Write(s.Title, Gold, 0, 6); foreach (string b in s.Bullets) { c.Rect(2, y + 3, 3, 3, Magenta); Write(b, Cream, L.Patch.BulletIndent, 7); } }
            }
            tall = y; scroll = Math.Clamp(scroll, 0, Math.Max(0, tall - view.H));
        }
        for (int y = 0; y < view.H; y++) for (int x = 0; x < view.W; x++) { var k = c.Get(x, y + scroll); if (k.A > 0) screen.Set(view.X + x, view.Y + y, k); }
        c = screen; ScrollMark(L.Patch.Bar, scroll, view.H, tall); Prompts(("WASD", "Browse"), ("Enter", "Read"), ("Esc", "Back")); Save(name);
    }

    static void Callouts()
    {
        hudKind = InputKind.Xbox; Field(); HudParts(); hudKind = InputKind.KeyboardMouse; string[] words = ["opener", "groove", "chorus", "solo", "closer"], names = ["Quick Draw", "Rake", "Banana Boogie", "Funky Cyclone", "Execution"];
        int[] cx = [70, 200, 350, 510, 320], top = [180, 180, 178, 174, 84];
        names[1] = "Iron Cleave Remix"; names[3] = "Steel Tempest Remix"; names[4] = "Apocalypse Remix";
        for (int i = 0; i < 5; i++)
        {
            var s = Sprites.All["call_" + words[i]].Px; Img("call_" + words[i], new(cx[i] - s.Width / 2, top[i], s.Width, s.Height)); var b = MoveBrand.Of(Mixed[i]);
            int row = L.Callout.NameHeight, w = body.Measure(names[i]) + 2, x = cx[i] - (row + L.Callout.EmblemGap + w) / 2; Icon(b.Emblem, new(x, top[i] + s.Height, row, row)); Text(names[i], new(x + row + L.Callout.EmblemGap, top[i] + s.Height, w, row), Hex(b.TextColor));
        }
        var rs = Sprites.All["call_refrain"].Px; Img("call_refrain", new(150 - rs.Width / 2, 110, rs.Width, rs.Height)); Flow(320, 236, 12, 4); Text("Encore", new(386, 128, 90, 16), Gold); Icon("discord", L.Hud.Discord); Icon("tech_ring_8", new(420, 230, 15, 15), Hex(0xFF7A1A));
        Save("callouts");
    }

    static void Untouchable()
    {
        Field(); HudParts(); var b = L.Hud.BossHealth; Bar(b, .8, .8, Rgba.Hex("8E96A8"), "bar_frame_boss"); Img("chain_left", new(b.X, b.Y, b.W / 2, b.H)); Img("chain_right", new(b.X + b.W / 2, b.Y, b.W / 2, b.H)); Icon("lock_steel", new(b.X, b.Y + 1, b.W, b.H)); var u = L.Hud.Untouchable; Img("tab_steel", u); Icon("lock_steel", new(u.X + 12, u.Y, 14, u.H)); Text("UNTOUCHABLE", new(u.X + 30, u.Y, u.W - 40, u.H), Ink, shadow: false); Save("untouchable");
    }

    static string[] moveTexts;
    const string HeadlinerText = "White tails with gold star buttons, feathered shoulders and star-shaped shades. The plume has its own dressing room.";
    static readonly string[] OptionNotes = ["Fewer bright flashes and less shaking", "The words that pop up around the fight", "Off: Remix Attacks strike at once, just as hard", "Hold the button to run your whole combo"];

    static void Meter(double share, bool full, string icon = "remix_goat")
    {
        var r = L.Hud.RemixBar; if (full) Img("remix_glow", new(r.X - 3, r.Y - 3, r.W + 6, r.H + 6), Magenta); Icon(icon, L.Hud.RemixIcon, full ? null : Rgba.Hex("6E7E86")); Img("remix_frame", r); int w = (int)((r.W - 4) * share); if (w > 8) Img("remix_fill", new(r.X + 2, r.Y + 2, w, 8), full ? Gold : Magenta);
        if (full) Piece(ControlsGuide.Hint(PromptAction.Remix, hudKind), hudKind, L.Hud.RemixKey.X, L.Hud.RemixKey.Y);
    }
    static void Balance(int lit) { Text("Balance", L.Hud.BalanceWord, Cream); for (int i = 0; i < L.Hud.BalancePips; i++) Icon(i < lit ? "balance_on" : "balance_off", L.Hud.BalancePip.Column(i, L.Hud.BalanceStep), i < lit ? lit > 5 ? Danger : Orange : null); }
    /// <param name="x">Middle.</param>
    static void Flow(int x, int y, int volume, int tempo)
    {
        int a = body.Measure(volume.ToString()), b = body.Measure(tempo.ToString()), icon = L.Callout.FlowIcon + L.Callout.FlowGap, w = icon * 2 + a + b + L.Callout.FlowBetween; x -= w / 2;
        Img("flow_volume", new(x, y + 1, 11, 11)); Text(volume.ToString(), new(x + icon, y, a, 13), Gold); x += icon + a + L.Callout.FlowBetween; Img("flow_tempo", new(x, y + 1, 11, 11)); Text(tempo.ToString(), new(x + icon, y, b, 13), Rgba.Hex("4FE8E0"));
    }

    /// <summary>The meter filling and full, his balance going, and a boss who cannot be staggered yet.</summary>
    static void RemixHud()
    {
        foreach (bool full in new[] { false, true })
        {
            Field(); hudKind = full ? InputKind.PlayStation : InputKind.KeyboardMouse; HudParts(); if (full) { c.Rect(0, 43, 200, 34, Rgba.Hex("12302F")); Meter(1, true, "remix_hawk"); } Balance(full ? 7 : 3); hudKind = InputKind.KeyboardMouse;
            var st = L.Hud.Stagger; Img("track", new(st.X - 1, st.Y - 1, st.W + 2, st.H + 2)); Img("track_fill", new(st.X + 1, st.Y + 1, 100, st.H - 2), Hex(0x8E96A8)); Icon("discord", L.Hud.Discord); Flow(320, 200, 7, 3); Save(full ? "hud_remix_full" : "hud_remix");
        }
    }

    /// <summary>Everything new in the atlas, large enough to judge.</summary>
    static void NewIcons()
    {
        c = new PixelCanvas(320, 176); c.Fill(Midnight); int x = 4; foreach (string n in Icons.RemixArt.Keys) { Img(n, new(x, 4, 32, 32)); Img(n + "_16", new(x + 8, 40, 16, 16)); x += 38; } x = 4; foreach (string n in Icons.RelicArt.Keys.Skip(7)) { Img(n + "_48", new(x, 60, 48, 48)); Img(n + "_15", new(x + 50, 60, 15, 15)); x += 70; }
        x = 288; Img("dice_0", new(x, 60, 20, 20)); x = 200; Img("ps_r1", new(178, 84, 22, 16)); Img("tech_spotlight", new(288, 112, 16, 16)); x = 200; foreach (var (n, w, i) in new[] { ("pad_lt", 22, 0), ("ps_l2", 22, 1), ("pad_lb", 22, 2), ("pad_rb", 22, 3) }) Img(n, new(x + i * 26, 84, w, 16));
        x = 4; for (int i = 0; i <= 12; i++) { Img("tech_ring_" + i, new(x, 114, 15, 15)); x += 17; } Img("tech_ring_pop", new(x, 110, 25, 25), Gold); x = 4; foreach (string n in Icons.All.Keys.Append("brand_funky")) { Img(n + "_15", new(x, 136, 15, 15)); x += 18; } x = 4; foreach (string n in Icons.RelicArt.Keys) { Img(n + "_15", new(x, 156, 15, 15)); x += 18; } Img("flow_volume", new(x, 156, 11, 11)); Img("flow_tempo", new(x + 16, 156, 11, 11)); Img("discord", new(x + 34, 154, 18, 18)); Img("balance_on", new(x + 56, 156, 9, 8), Orange);
        c.Upscale(5).SavePng(Path.Combine(outDir, "remix_icons.png"));
    }

    static void Emblems()
    {
        c = new PixelCanvas(240, 104); c.Fill(Midnight); int x = 4; foreach (int s in new[] { 96, 48, 32, 15 }) { Img("icon_funky_" + s, new(x, 4, s, s)); x += s + 6; } c.Upscale(5).SavePng(Path.Combine(outDir, "emblem.png"));
    }
    static void Credits() { Begin(true); Text("Funky Monkey", new(0, 60, 640, 24), Magenta, A.Center, big: true); Text("Stylish Samurai", new(0, 88, 640, 24), Gold, A.Center, big: true); Text("Created and developed by", new(0, 140, 640, 12), Dim, A.Center); Text("Ausgrave Royalty", new(0, 158, 640, 24), Cream, A.Center, big: true); Prompts(("Esc", "Skip")); Save("credits"); }
    static void Area() { Field(); Img("banner_area", new(-20, L.Overlay.AreaBand.Y, display.Measure("Infernal Green Room") + 74, 48)); Text("Infernal Green Room", new(24, 100, 300, 24), Gold, big: true); Text("Home of Metal Goat", new(24, 126, 300, 12), Cream); Save("area"); }
}

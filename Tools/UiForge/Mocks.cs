using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

/// <summary>Still pictures of each screen, built from the shipped atlases and the game's own layout and text code.</summary>
static class Mocks
{
    static PixelFont body, display; static PixelCanvas bodyPx, displayPx, art, burst, c; static string outDir;
    static readonly Rgba White = new(255, 255, 255), Dim = Rgba.Hex("8FA09A");

    public static void Build(string root, string dir, string preview)
    {
        outDir = preview;
        body = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_body_map.txt"))); display = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_display_map.txt")));
        bodyPx = PngReader.Load(Path.Combine(dir, "font_body.png")); displayPx = PngReader.Load(Path.Combine(dir, "font_display.png")); burst = PngReader.Load(Path.Combine(dir, "bg_sunburst.png"));
        art = PngReader.Load(Path.Combine(root, "Assets/Sprites/UI/MainMenuBackground.png"));
        Check(); Title(); Story(); Select(0); Select(1); Hud(); Dialogue(); Result(true); Result(false); Pause(); Options(); Loadout(); Credits(); Area();
        PngReader.Load(Path.Combine(dir, "ui_atlas.png")).Upscale(2).SavePng(Path.Combine(outDir, "atlas.png"));
    }

    /// <summary>Fails the build when catalog text no longer fits its place.</summary>
    static void Check()
    {
        void Fits(PixelFont f, string s, UiRect r, bool wrap)
        {
            int widest = (wrap ? s.Split(' ') : [s]).Max(f.Measure);
            if (widest > r.W || f.MeasureHeight(s, wrap ? r.W : 0) > r.H) throw new InvalidOperationException($"Text does not fit {r.W}x{r.H}: {s}");
        }
        for (int i = 0; i < 9; i++)
        {
            var b = BossCatalog.Cell(i);
            Fits(body, b.ShortName, L.Select.Name, false); Fits(display, b.Name, L.Select.BigName, true); Fits(body, b.Genre, L.Select.Genre, true); Fits(body, b.Blurb, L.Select.Blurb, true);
            Fits(body, b.LeisureArea, L.Select.PlaceName, false); Fits(body, b.Arena, L.Select.PlaceName, false); Fits(body, b.Name, L.Hud.BossName, false);
        }
        foreach (string s in Enum.GetNames<ComboSlot>()) Fits(body, s, L.Hud.Combo, false);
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
    static void Prompts(params (string key, string text)[] p)
    {
        int x = L.Footer.Right;
        foreach (var (k, t) in p.Reverse()) { int w = body.Measure(t); x -= w; Text(t, new(x, L.Footer.Y, w, 16), Cream); int kw = Math.Max(16, body.Measure(k) + 10); x -= kw + 4; Key(k, x, L.Footer.Y); x -= 12; }
    }
    static void Key(string k, int x, int y) { int w = Math.Max(16, body.Measure(k) + 10); Img("key", new(x, y, w, 16)); foreach (var g in body.Layout(k, w, 13, A.Center, A.Center, false)) for (int j = 0; j < g.Glyph.H; j++) for (int i = 0; i < g.Glyph.W; i++) if (bodyPx.Get(g.Glyph.X + i, g.Glyph.Y + j).A > 0) c.Set(x + g.X + i, y + g.Y + j, Ink); }
    static void Picture(double sx, double sy, double sw, UiRect r) => c.Blit(PngReader.Sample(art, sx, sy, sw, sw * r.H / r.W, r.W, r.H), r.X, r.Y);
    static void Shade(byte a) => c.Rect(0, 0, 640, 360, Ink.WithAlpha(a));

    static void Title()
    {
        Begin(false); Picture(0, 0, 1024, L.Full);
        for (int x = 0; x < 640; x += 8) Img("shade_down", new(x, 200, 8, 160));
        string[] items = ["New Game", "Continue", "Options", "Credits", "Quit"];
        for (int i = 0; i < 5; i++) Button(items[i], new(L.Title.Items.X, L.Title.ItemsBottom - (5 - i) * L.Title.Step + 4, L.Title.Items.W, 22), i == 1 ? 1 : 0);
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
    static void HudParts()
    {
        Bar(L.Hud.Health, .78, .62, BrightTeal, "bar_frame"); Icon("icon_funky_32", L.Hud.Badge); for (int i = 0; i < 3; i++) Icon(i < 2 ? "flask_full" : "flask_empty", L.Hud.Flask.Column(i, L.Hud.FlaskStep));
        Icon("tech_dodge", L.Hud.Tech); Img("track", new(L.Hud.TechBar.X - 1, L.Hud.TechBar.Y - 1, 62, 8)); Img("track_fill", new(L.Hud.TechBar.X + 1, L.Hud.TechBar.Y + 1, 40, 4), BrightTeal);
        string[] n = Enum.GetNames<ComboSlot>(); for (int i = 0; i < 5; i++) { var r = L.Hud.Combo.Column(i, L.Hud.ComboStep); Img(i < 3 ? "tab_white" : "tab_off", i == 2 ? new(r.X, r.Y - 3, r.W, r.H) : r, i < 3 ? i == 2 ? Magenta : Rgba.Hex("8E2A5E") : null); Text(n[i], i == 2 ? new(r.X, r.Y - 3, r.W, r.H) : r, i < 3 ? Cream : Dim, A.Center); }
        Bar(L.Hud.BossHealth, .9, .8, Rgba.Hex("FF7A1A"), "bar_frame_boss"); Text("Metal Goat", L.Hud.BossName, Cream); for (int i = 0; i < 3; i++) Icon(i < 1 ? "act_on" : "act_off", L.Hud.Act.Column(i, L.Hud.ActStep), i < 1 ? Gold : null);
    }
    static void Field() { Begin(true); c.Rect(0, 280, 640, 80, Rgba.Hex("241C22")); c.Rect(0, 280, 640, 2, Ember); }
    static void Hud() { Field(); HudParts(); var r = L.Overlay.Prompt; Img("strip_ink", new(252, 240, 136, 22)); Key("E", 268, 243); Text("Open the gate", new(290, 240, 90, 22), Cream); r = L.Overlay.Toast; Img("strip_ink", r); Icon("check", new(r.X + 12, r.Y, 11, 22)); Text("Game saved", new(r.X + 30, r.Y, 90, 22), Cream); Save("hud"); }
    static void Dialogue()
    {
        Field(); HudParts(); var d = L.Dialogue.Panel; Img("panel_gold", new(d.X, d.Y, d.W + 3, d.H + 3)); Img("portrait_frame", L.Dialogue.Portrait); Icon("icon_metal_48", L.Dialogue.Portrait); Img("tag_gold", L.Dialogue.Name); Text("Metal Goat", new(L.Dialogue.Name.X + 14, L.Dialogue.Name.Y, 160, 20), Ink, shadow: false);
        Text("You walked all this way to stand in front of my amps? Then I hope your ears are ready, little monkey.", L.Dialogue.Text, Cream, A.Start, A.Start, wrap: true); Img("arrow_down", new(L.Dialogue.Next.X, L.Dialogue.Next.Y, 12, 7)); Save("dialogue");
    }
    static void Result(bool won)
    {
        Field(); Shade(170); Img(won ? "banner_big" : "banner_dark", L.Result.Banner); Text(won ? "Victory" : "Defeated", L.Result.Banner, won ? Cream : Dim, A.Center, big: true); Icon(won ? "icon_metal_96" : "icon_funky_96", L.Result.Portrait); if (won) Icon("slash_big", L.Result.Portrait);
        Text(won ? "Metal Goat has been outplayed.\nFirst clear recorded." : "Back to the Shrine. Tune up and try again.", L.Result.Line, Cream, A.Center, A.Start, wrap: true); Button("Return to Shrine", L.Result.Button, 1, true); Save(won ? "victory" : "defeat");
    }
    static void Pause()
    {
        Field(); HudParts(); Shade(150); var p = L.Pause.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); Text("Paused", new(p.X, p.Y + 14, p.W, 24), Gold, A.Center, big: true);
        string[] s = ["Resume", "View Loadout", "Options", "Return to Shrine", "Quit to Title"]; for (int i = 0; i < 5; i++) Button(s[i], L.Pause.Items.Row(i, L.Pause.Step), i == 0 ? 1 : 0); Prompts(("Enter", "Select"), ("Esc", "Resume")); Save("pause");
    }
    static void Options()
    {
        Begin(true); Heading("Options"); var p = L.Options.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); string[] s = ["Master volume", "Music volume", "Effects volume", "Screen shake", "Reduced flashing", "Fullscreen"]; double[] v = [.8, .7, 1, .5];
        for (int i = 0; i < 6; i++)
        {
            var r = L.Options.Rows.Row(i, L.Options.Step); if (i == 1) Img("strip_ink", new(r.X, r.Y + 1, r.W, 22), White); if (i == 1) Img("arrow_right", new(r.X + 10, r.Y + 6, 7, 11)); Text(s[i], new(r.X + 24, r.Y, 150, 24), i == 1 ? Gold : Cream);
            if (i < 4) { Img("track", new(r.X + 170, r.Y + 8, 140, 8)); Img("track_fill", new(r.X + 172, r.Y + 10, (int)(136 * v[i]), 4), i == 1 ? Magenta : BrightTeal); Img("knob", new(r.X + 164 + (int)(136 * v[i]), r.Y + 4, 12, 16)); Text((int)(v[i] * 100) + "%", new(r.X + 318, r.Y, 44, 24), Cream, A.End); }
            else { Img(i == 4 ? "toggle_off" : "toggle_on", new(r.X + 170, r.Y + 4, 36, 16)); Text(i == 4 ? "Off" : "On", new(r.X + 214, r.Y, 40, 24), Cream); }
        }
        Button("Back", L.Options.Back, 0, true); Prompts(("WASD", "Adjust"), ("Esc", "Back")); Save("options");
    }
    static void Loadout()
    {
        Begin(true); Heading("Stylish slashing"); string[] n = [.. Enum.GetNames<ComboSlot>(), "Move Tech"], mv = ["Quick Draw", "Rake", "Banana Boogie", "Funky Cyclone", "Execution", "Dodge"];
        for (int i = 0; i < 6; i++) { var r = L.Loadout.Slots.Row(i, L.Loadout.SlotStep); if (i == 5) r = new(r.X, r.Y + 8, r.W, r.H); Img(i == 2 ? "cell_focus" : "cell_idle", i == 2 ? new(r.X, r.Y, r.W + 11, r.H + 3) : r); Img("tab_white", new(r.X + 10, r.Y + 7, 78, 16), i == 5 ? BrightTeal : i == 2 ? Magenta : DeepTeal); Text(n[i], new(r.X + 10, r.Y + 7, 78, 16), Cream, A.Center); Text(mv[i], new(r.X + 100, r.Y, 170, 30), Cream); }
        var l = L.Loadout.ListPanel; Img("panel_teal", l); Text("Moves for Chorus", new(l.X + 14, l.Y + 8, 280, 14), Gold); for (int i = 0; i < 5; i++) Button(mv[i], L.Loadout.List.Row(i, L.Loadout.ListStep), i == 1 ? 1 : 0);
        var f = L.Loadout.Info; Img("panel_gold", new(f.X, f.Y, f.W + 3, f.H + 3)); Text("Rake", new(f.X + 16, f.Y + 12, 276, 20), Gold, big: true); Text("Two angled cuts. Quick follow-up that keeps the pressure on.", new(f.X + 16, f.Y + 40, 276, 36), Cream, A.Start, A.Start, wrap: true); Prompts(("Enter", "Assign"), ("Esc", "Back")); Save("loadout");
    }
    static void Credits() { Begin(true); Text("Funky Monkey", new(0, 60, 640, 24), Magenta, A.Center, big: true); Text("Stylish Samurai", new(0, 88, 640, 24), Gold, A.Center, big: true); Text("Created and developed by", new(0, 140, 640, 12), Dim, A.Center); Text("Ausgrave Royalty", new(0, 158, 640, 24), Cream, A.Center, big: true); Prompts(("Esc", "Skip")); Save("credits"); }
    static void Area() { Field(); Img("banner_area", new(-20, L.Overlay.AreaBand.Y, display.Measure("Infernal Green Room") + 74, 48)); Text("Infernal Green Room", new(24, 100, 300, 24), Gold, big: true); Text("Home of Metal Goat", new(24, 126, 300, 12), Cream); Save("area"); }
}

using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

/// <summary>The off-hand and the bosses that burn.</summary>
static partial class Mocks
{
    const string Rumor = "Word is spreading. They've been practicing.";

    /// <summary>What a first win says, as GameServices.RewardText words it.</summary>
    static string Reward(string boss, string tech) => BossCatalog.Find(boss).Name + " has been outplayed.\nLearned five remixed moves, " + tech + ", the Remix Attack " + RemixAttacks.OfBoss(boss).Name + " and a new throw, " + OffHands.OfBoss(boss).Name + ".";

    static void HandChecks()
    {
        void Fits(PixelFont f, string s, UiRect r, bool wrap)
        {
            int widest = (wrap ? s.Split(' ') : [s]).Max(f.Measure);
            if (widest > r.W || f.MeasureHeight(s, wrap ? r.W : 0) > r.H) throw new InvalidOperationException($"[{f.Measure(s)}] Text does not fit {r.W}x{r.H}: {s}");
        }
        foreach (var h in OffHands.All)
        {
            Fits(body, h.Name, L.Loadout.RemixName, false); Fits(body, BonusText.Throws(h), L.Loadout.TraitText, true); string cut = BonusText.Fit(h.Text, body, L.Loadout.InfoText.W, L.Loadout.TextLines); if (cut != h.Text) Console.WriteLine("Shortened in the loadout: " + h.Text + " -> " + cut);
            foreach (var kind in Enum.GetValues<InputKind>())
            {
                int tech = L.Hud.TechKey.X + PieceWidth(ControlsGuide.Hint(PromptAction.Dash, kind), kind) + 10; var plate = L.Hud.HandPlateFor(tech, h.Charges, PieceWidth(ControlsGuide.Hint(PromptAction.OffHand, kind), kind));
                if (plate.Right > L.Hud.Discord.X) throw new InvalidOperationException($"The off-hand runs into the boss at {plate.Right}: {h.Name}, {kind}");
            }
        }
        Fits(body, "Throw it any time, even in the middle of a combo", L.Loadout.InfoBonus, false); Fits(body, "Off-hand", L.Saves.Step, false); Fits(body, Rumor, L.Select.Rumor, false);
        foreach (var (boss, tech) in new[] { (BossIds.MetalGoat, "Iron Guard"), (BossIds.SynthHawk, "Phase Shift"), (BossIds.KurtCrowbain, "Shoulder Rush"), (BossIds.BassPeacock, "Bass Drop"), (BossIds.McBamboo, "Parry"), (BossIds.PunkRat, "Scurry") }) Fits(body, Reward(boss, tech), L.Result.Line, true);
    }

    static void Hand(string id, int left, float progress, int shake = 0, int lift = 0)
    {
        var h = OffHands.Find(id); var b = MoveBrand.Of(id); var key = ControlsGuide.Hint(PromptAction.OffHand, hudKind); int tech = L.Hud.TechKey.X + PieceWidth(ControlsGuide.Hint(PromptAction.Dash, hudKind), hudKind) + 10;
        var p = L.Hud.HandPlateFor(tech, h.Charges, PieceWidth(key, hudKind)); p = new(p.X + shake, p.Y, p.W, p.H); Img("plate_brand", p, Hex(b.Color)); Icon(h.Icon + "_16", Off(L.Hud.HandIcon, p), left > 0 ? null : Rgba.Hex("4A5A62"));
        for (int i = 0; i < h.Charges; i++) { bool pop = lift > 0 && i == left - 1; var r = Off(L.Hud.HandCharge.Column(i, L.Hud.HandStep), p); if (pop) r = new(r.X, r.Y - lift, r.W, r.H); Icon(i < left ? "hand_on" : "hand_off", r, i < left ? pop ? White : Hex(b.TextColor) : null); if (pop) Icon("tech_ring_pop", r, Hex(b.TextColor)); }
        int rows = left < h.Charges ? L.Hud.HandFill(progress) : 0;
        if (rows > 0) { var r = Off(L.Hud.HandCharge.Column(left, L.Hud.HandStep), p); var s = Sprites.All["hand_fill"].Px; var col = Rgba.Lerp(Hex(b.Color), Ink, .5); for (int y = s.Height - rows - 1; y < s.Height; y++) for (int x = 0; x < s.Width; x++) c.Set(r.X + x, r.Y + y, Mul(s.Get(x, y), col)); }
        var at = new UiRect(p.X + L.Hud.HandKeyX(h.Charges), p.Y + 2, 0, 0); Piece(key, hudKind, at.X, at.Y);
    }

    /// <summary>The corner of the HUD in every state: full, spent, on the way back, refused and just won back.</summary>
    static void HudHands()
    {
        (string id, int left, float next, int shake, int lift, InputKind kind)[] states = [(OffHands.Kunai, 3, 0, 0, 0, InputKind.KeyboardMouse), (OffHands.Kunai, 1, .5f, 0, 0, InputKind.KeyboardMouse), (OffHands.Cowbell, 0, 0, 2, 0, InputKind.Xbox), (OffHands.LaserDisc, 1, .67f, 0, 0, InputKind.PlayStation), (OffHands.GuitarPick, 2, 0, 0, 4, InputKind.Xbox), (OffHands.MirrorBall, 0, .8f, 0, 0, InputKind.KeyboardMouse), (OffHands.Dubplate, 1, 0, 0, 0, InputKind.PlayStation), (OffHands.CherryBomb, 1, .25f, 0, 0, InputKind.KeyboardMouse)];
        var sheet = new PixelCanvas(400, states.Length * 80); int row = 0;
        foreach (var s in states) { hudKind = s.kind; Field(); HudParts(s.id, s.left, s.next, s.shake, s.lift); Balance(3); var part = c; sheet.Blit(part, 0, row++ * 80 - 2); for (int y = 80 * row; y < sheet.Height; y++) for (int x = 0; x < 400; x++) sheet.Erase(x, y); }
        hudKind = InputKind.KeyboardMouse; sheet.Upscale(3).SavePng(Path.Combine(outDir, "hud_hands.png"));
    }

    static void HandIcons()
    {
        c = new PixelCanvas(Icons.HandArt.Count * 38 + 40, 100); c.Fill(Midnight); int x = 4; foreach (string n in Icons.HandArt.Keys) { Img(n, new(x, 4, 32, 32)); Img(n + "_16", new(x + 8, 42, 16, 16)); x += 38; }
        x = 4; foreach (string n in new[] { "mouse_left", "mouse_right", "pad_lt", "pad_rt", "ps_l2", "ps_r2", "hand_off", "hand_on", "hand_fill" }) { var s = Sprites.All[n].Px; Img(n, new(x, 70, s.Width, s.Height)); x += 28; }
        c.Upscale(5).SavePng(Path.Combine(outDir, "hand_icons.png"));
        c = new PixelCanvas(L.Flames.Frames * 98 + 4, 180); c.Fill(Rgba.Hex("102628")); int y = 2; for (int level = 1; level <= L.Flames.Levels; level++) { for (int f = 0; f < L.Flames.Frames; f++) Img($"flame_{level}_{f}", new(4 + f * 98, y, L.Flames.Width, L.Flames.Height(level))); y += L.Flames.Height(level) + 4; }
        c.Upscale(3).SavePng(Path.Combine(outDir, "flames.png"));
    }

    /// <summary>The duel board late in the game, with the portraits the game uses. Heat walks through every level.</summary>
    static void Burning()
    {
        string[] files = ["metal_goat", "electro_flamingo", "bass_peacock", "mc_bamboo", null, "kurt_crowbain", "synth_hawk", "emo_owl", "punk_rat"]; int[] heat = [1, 0, 2, 3, 0, 1, 3, 0, 2], cleared = [0, 3, 6]; const int focus = 2;
        Begin(true); Heading("Choose your duel"); Text(Rumor, L.Select.Rumor, Gold, A.End);
        for (int i = 0; i < 9; i++)
        {
            var b = BossCatalog.Cell(i); var r = new UiRect(L.Select.Cell.X + i % 3 * L.Select.StepX, L.Select.Cell.Y + i / 3 * L.Select.StepY, L.Select.Cell.W, L.Select.Cell.H); bool open = i is not (1 or 7), won = cleared.Contains(i);
            Img(i == focus ? "cell_focus" : open ? "cell_idle" : "cell_off", i == focus ? new(r.X - 2, r.Y - 2, r.W + 6, r.H + 6) : r); Fire(Off(L.Select.Fire, r), heat[i], i);
            if (files[i] == null) Icon(b.Icon + "_48", Off(L.Select.Icon, r)); else Small(files[i], Off(L.Select.Icon, r), open ? null : Rgba.Hex("4A5A62")); if (!open) Icon("lock", new(r.X + r.W / 2 + 14, r.Y + 40, 14, 13));
            Words(b.ShortName, Off(L.Select.Name, r), open ? Cream : Dim, heat[i] > 0); if (!open) Text("Not ready yet", Off(L.Select.Status, r), Dim, A.Center); else if (won) Words("A rank", Off(L.Select.Status, r), Gold, heat[i] > 0); else c.Rect(r.X + 20, r.Y + 75, 60, 2, Hex(b.Color)); if (won) Icon("slash", Off(new(6, 1, 88, 58), r));
        }
        var d = L.Select.Details; var m = BossCatalog.Cell(focus); Img("panel_gold", new(d.X, d.Y, d.W + 3, d.H + 3)); Portrait("bass_peacock", L.Select.BigIcon); Text(m.Name, L.Select.BigName, Hex(m.Color), A.Start, A.Start, true, true); Text(m.Genre, L.Select.Genre, Cream, A.Start, A.Start, wrap: true); Text(m.Blurb, L.Select.Blurb, Cream, A.Start, A.Start, wrap: true);
        Text("Meet at", L.Select.Place, Dim); Text(m.LeisureArea, L.Select.PlaceName, Cream); Text("Duel at", L.Select.Place.Row(1, 16), Dim); Text(m.Arena, L.Select.PlaceName.Row(1, 16), Cream); Img("tab_white", L.Select.State, Hex(m.Color)); Text("Ready to duel", L.Select.State, Ink, A.Center, shadow: false); Prompts(("WASD", "Choose"), ("Enter", "Go"), ("Esc", "Shrine")); Save("select_burning");
    }

    static void Words(string s, UiRect r, Rgba col, bool onFire) { int w = body.Measure(s) + L.Select.WordsPad * 2; if (onFire) c.Rect(r.X + (r.W - w) / 2, r.Y - 1, w, r.H + 3, Ink.WithAlpha(219)); Text(s, r, col, A.Center); }
    static void Fire(UiRect box, int level, int offset) { if (level > 0) Img($"flame_{level}_{offset % L.Flames.Frames}", new(box.X, box.Bottom - L.Flames.Height(level), L.Flames.Width, L.Flames.Height(level))); }
    static void Small(string file, UiRect r, Rgba? tint) { var p = PngReader.Load(Path.Combine(pictures, "Portraits", file + ".png")); for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) c.Set(r.X + x, r.Y + y, Mul(p.Get(x * 2, y * 2), tint ?? White)); }
}

using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using static ForgeCore.CorePalette;
using L = FunkyMonkey.UI.UiLayout;
using A = FunkyMonkey.UI.TextAlign;

namespace UiForge;

/// <summary>Glossary terms in texts, their cards, the Glossary itself, and the damage numbers.</summary>
static partial class Mocks
{
    static readonly Rgba AquaWord = Rgba.Hex("4FE8E0");

    /// <summary>A text with its terms lit up, as PixelText and UiTerms do it.</summary>
    static List<TermBox> Lit(string s, UiRect r, Rgba col, A h = A.Start, A v = A.Center, bool wrap = false, Term without = null)
    {
        s = PixelFont.Normalize(s); Text(s, r, col, h, v, wrap: wrap); var parts = Glossary.Parse(s, without).Where(p => p.Term != null).ToList();
        foreach (var g in body.Layout(s, r.W, r.H, h, v, wrap)) if (parts.Any(p => g.SourceIndex >= p.Start && g.SourceIndex < p.End)) for (int y = 0; y < g.Glyph.H; y++) for (int x = 0; x < g.Glyph.W; x++) { var p = bodyPx.Get(g.Glyph.X + x, g.Glyph.Y + y); if (p.A > 0) c.Set(r.X + g.X + x, r.Y + g.Y + y, Mul(p, AquaWord)); }
        var boxes = TermLayout.Boxes(body, s, r.W, r.H, h, v, wrap, without); foreach (var b in boxes) c.Rect(r.X + b.Box.X, r.Y + b.Box.Bottom + 1, b.Box.W, 1, AquaWord.WithAlpha(166)); return boxes;
    }

    static void Card(UiRect word, Term t)
    {
        var p = TermLayout.Card(word, L.TermCard.Width, TermLayout.CardHeight(body, t)); Img("panel_card", new(p.X, p.Y, p.W + 3, p.H + 3)); Text(t.Name, Off(L.TermCard.Name, p), Gold); var r = Off(L.TermCard.Text, p); Text(t.Text, new(r.X, r.Y, r.W, 120), Cream, A.Start, A.Start, wrap: true);
    }

    static void TermChecks()
    {
        foreach (var t in Glossary.All)
        {
            int h = body.MeasureHeight(t.Text, L.Glossary.Text.W), room = GlossaryPages.StepOf(t) >= 0 ? L.Glossary.Step.Y - 6 - L.Glossary.Text.Y : L.Glossary.Text.H; if (h > room) Bad("Too long for the Glossary: " + t.Text);
            if (display.Measure(t.Name) > (GlossaryPages.Picture(t) != null ? L.Glossary.Picture.X - L.Glossary.Name.X - 6 : L.Glossary.Name.W)) Bad("Term name too long: " + t.Name); if (body.Measure(t.Name) > L.TermCard.Name.W) Bad("Term name too long for its card: " + t.Name);
            // Wherever the word stands, its card is whole on the screen and leaves the word readable.
            int ch = TermLayout.CardHeight(body, t); for (int y = 4; y < 348; y += 8) for (int x = 4; x < 580; x += 24) { var word = new UiRect(x, y, 56, 8); var k = TermLayout.Card(word, L.TermCard.Width, ch); if (k.X < 0 || k.Y < 0 || k.Right > 640 || k.Bottom > 360 || k.X < word.Right && word.X < k.Right && k.Y < word.Bottom && word.Y < k.Bottom) Bad($"The card of {t.Name} is badly placed for a word at {x},{y}"); }
        }
        foreach (string n in RematchHeat.Names) if (body.Measure(n) > L.Arcade.HeatName.W - 0 || L.Arcade.HeatName.X + body.Measure(n) > L.Arcade.Spark.X - 8 * (Array.IndexOf(RematchHeat.Names, n) - 1)) Bad("Step name runs into its sparks: " + n);
    }

    static void GlossaryRoom(string term, string name)
    {
        Begin(true); Heading("Glossary"); var window = new ListWindow(L.Glossary.Rows); window.Reset(GlossaryPages.All.Length); int at = GlossaryPages.IndexOf(Glossary.Find(term)); if (GlossaryPages.All[at - 1].Term == null) window.Reveal(at - 1); window.Reveal(at);
        for (int i = 0; i < window.Rows; i++) { var e = GlossaryPages.All[window.At(i)]; var r = L.Glossary.Row.Row(i, L.Glossary.RowStep); if (e.Term == null) { Text(Glossary.Title(e.Group), new(r.X + 2, r.Y, r.W, r.H), Gold); c.Rect(r.X + 2, r.Bottom - 2, r.W - 8, 1, Gold.WithAlpha(128)); continue; } bool on = window.At(i) == at; Img(on ? "row_focus" : "row_idle", on ? new(r.X, r.Y, r.W + 8, r.H + 2) : r); Text(e.Term.Name, new(r.X + 18, r.Y, r.W, r.H), Cream); }
        ScrollMark(L.Glossary.Bar, window.Offset, window.Rows, window.Count); var p = L.Glossary.Panel; Img("panel_gold", new(p.X, p.Y, p.W + 3, p.H + 3)); var t = Glossary.Find(term); Text(Glossary.Title(t.Group), Off(L.Glossary.Group, p), Dim); Text(t.Name, Off(L.Glossary.Name, p), Gold, big: true); Lit(t.Text, Off(L.Glossary.Text, p), Cream, A.Start, A.Start, true, t);
        string art = GlossaryPages.Picture(t); if (art != null) Icon(art, Off(L.Glossary.Picture, p)); int step = GlossaryPages.StepOf(t); if (step >= 0) for (int i = 0; i < 5; i++) { var r = Off(L.Glossary.Step.Column(i, L.Glossary.StepStep), p); Img("tab_white", r, i == step ? Magenta : DeepTeal); Text(((ComboSlot)i).ToString(), r, Cream, A.Center); }
        Text("These words light up in descriptions all over the menus. Rest the pointer on one to read about it there.", L.Glossary.Hint, Dim, A.Start, A.Start, wrap: true); Prompts(("WASD", "Browse"), ("T", "Explain"), ("Esc", "Back")); Save(name);
    }

    static void Number(string s, int scale, int x, int y, Rgba col)
    {
        if (scale == 0) { int bw = body.Measure(s); Text(s, new(x - bw / 2, y - 6, bw + 2, 12), col); return; }
        int w = NumberText.Width(s, scale); x -= w / 2; y -= L.Numbers.DigitH * scale / 2; foreach (char ch in s) { var px = Sprites.All[NumberText.Sprite(ch)].Px; for (int j = 0; j < px.Height * scale; j++) for (int i = 0; i < px.Width * scale; i++) { var k = px.Get(i / scale, j / scale); if (k.A > 0) c.Set(x + i, y + j, Mul(k, col)); } x += L.Numbers.DigitStep * scale; }
    }

    static void Numbers()
    {
        Field(); HudParts(); PixelCanvas First(string set) { var strip = PngReader.Load(Path.Combine(pictures, "Characters", set, set + "_idle.png")); var f = new PixelCanvas(Math.Min(strip.Width, set == "goat" ? 256 : 192), strip.Height); f.Blit(strip, 0, 0); return f; }
        var funky = First("funky"); c.Blit(funky, 180 - funky.Width / 2, 290 - funky.Height); var goat = First("goat"); c.Blit(goat, 380 - goat.Width / 2, 290 - goat.Height, true);
        int[] hits = [18, 18, 36, 22, 9]; string[] text = ["18", "24", "17", "31", "26"]; for (int i = 0; i < 5; i++) Number(text[i], 1, 380 + NumberText.LaneX(i), 200 - NumberText.LaneY(i) - i * 3, White); Number("86", 2, 408, 140, Gold);
        Number("3", 0, 340, 182, AquaWord); Number("Blocked", 0, 420, 226, Rgba.Hex("C4CCD6")); Number("-24", 1, 180, 206, Rgba.Hex("FF5A4A")); Number("+75", 1, 214, 190, Rgba.Hex("7CE05A")); Save("numbers"); c = new PixelCanvas(320, 30); c.Fill(Midnight); for (int i = 0; i < 9; i++) { var b = i == 0 ? MoveBrand.Funky : MoveBrand.OfBoss(BossCatalog.Bosses[i - 1].Id); var r = new UiRect(6 + i * 28, 4, 28, 22); Img("set_idle", r); Img("set_glow", r, Hex(b.Color)); Icon(b.Emblem, r); } c.Upscale(4).SavePng(Path.Combine(outDir, "set_complete.png"));
        c = new PixelCanvas(130, 40); c.Fill(Rgba.Hex("5A4638")); Number("0123456789", 1, 48, 10, White); Number("-24", 1, 112, 10, Rgba.Hex("FF5A4A")); Number("+75", 1, 112, 28, Rgba.Hex("7CE05A")); Number("148", 1, 20, 28, Gold); c.Upscale(6).SavePng(Path.Combine(outDir, "number_font.png"));
    }

    /// <summary>The row of emblems. One press equips all five moves of an owner.</summary>
    static void SetRow(int owned, int focus, int complete)
    {
        for (int i = 0; i <= BossCatalog.Bosses.Length + 2; i++) { var b = i == 0 ? MoveBrand.Funky : i > BossCatalog.Bosses.Length + 1 ? MoveBrand.True : MoveBrand.OfBoss(i > BossCatalog.Bosses.Length ? BossIds.MainstreamMantis : BossCatalog.Bosses[i - 1].Id); var r = L.Loadout.Set(i); bool open = i <= owned; Img(i == focus ? "set_focus" : open ? "set_idle" : "set_off", r); if (i == complete) Img("set_glow", r, Hex(b.Color)); Icon(b.Emblem, r, open ? null : Rgba.Hex("6B8085")); }
    }

    /// <summary>The loadout while the pointer rests on an emblem.</summary>
    static void LoadoutSet(string file, int boss, bool owned, string[] now, string names)
    {
        Begin(true); Heading("Stylish Slashing"); LoadoutButtons(false); LoadoutSlots(-1); SetRow(owned ? 8 : 5, boss + 1, -1); var l = L.Loadout.ListPanel; Img("panel_teal", l); Text("Moves for Opener", new(l.X + 14, l.Y + 7, 280, 14), Gold); string[] n = ["Quick Draw", "Horn Rush Remix", "Laser Draw Remix", "Rust Cut Remix"], ids = [MoveIds.QuickDraw, MoveIds.MetalGoat[0], MoveIds.SynthHawk[0], MoveIds.KurtCrowbain[0]]; for (int i = 0; i < 4; i++) LoadoutRow(i, ids[i], n[i], false, i == 0); ScrollMark(L.Loadout.Bar, 0, 4, 9);
        var card = BossCatalog.Bosses[boss]; var b = MoveBrand.OfBoss(card.Id); var f = L.Loadout.Info; Img("panel_gold", new(f.X, f.Y, f.W + 3, f.H + 3)); Text("All five " + b.Name + " moves", Off(L.Loadout.InfoName, f), owned ? Hex(b.TextColor) : Dim); Text(owned ? "One press fills your whole combo" : "Not learned yet", Off(L.Loadout.InfoOwner, f), owned ? Gold : Dim);
        Lit(owned ? names : "Beat " + card.Name + " to learn these moves.", Off(L.Loadout.InfoText, f), owned ? Dim : Cream, A.Start, A.Start, true); Lit("Solo Act", Off(L.Loadout.TraitName, f), Gold); Lit(BuildConfigs.Reward(BuildConfig.SoloAct) + ". Everything besides the five moves stays as it is.", Off(L.Loadout.TraitText, f), Cream, A.Start, A.Start, true); Lit(BonusText.PerMove(card.Id), Off(L.Loadout.InfoBonus, f), owned ? Hex(b.TextColor) : Dim);
        Bonuses(now, owned ? MoveIds.SetOf(card.Id) : null, true); if (owned) Prompts(("Enter", "Equip all five"), ("T", "Explain"), ("Esc", "Back")); else Prompts(("T", "Explain"), ("Esc", "Back")); Save(file);
    }

    /// <summary>The same panel three times, with a card open over a word in the top, the middle and the last line.</summary>
    static void TermCards()
    {
        LoadoutOf("loadout_term", "Moves for Chorus", [MoveIds.BananaBoogie, MoveIds.MetalGoat[2], MoveIds.KurtCrowbain[2], MoveIds.BassPeacock[2]], ["Banana Boogie", "Forge Hammer Remix", "Broken Chord Remix", "Wub Wub Waltz Remix"], ["", moveTexts.First(t => t.StartsWith("Leap up and slam")), "", ""], 2, 1, () =>
        {
            var f = L.Loadout.Info; var t = MoveTraits.Of(MoveIds.MetalGoat[2]); var r = Off(L.Loadout.TraitText, f); var boxes = TermLayout.Boxes(body, t.Text, r.W, r.H, A.Start, A.Start, true); if (boxes.Count > 0) { var w = TermLayout.Around(boxes, boxes[0].Term); Card(Off(w, r), boxes[0].Term); }
        });
    }
}

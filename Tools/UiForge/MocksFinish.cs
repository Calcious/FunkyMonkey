using ForgeCore;
using FunkyMonkey;
using FunkyMonkey.UI;
using A = FunkyMonkey.UI.TextAlign;
using L = FunkyMonkey.UI.UiLayout;
using static ForgeCore.CorePalette;

namespace UiForge;

/// <summary>The finishing screens over time, from the same scene code the game runs.</summary>
static partial class Mocks
{
    const string LongestReward = "Learned five remixed moves, Stand Still, the Remix Attack Greatest Hits and a new throw, Gold Record. New katana: Platinum Edition. Funky's own five moves have found their true style. New in the Shrine: the outfit Hitmaker and the relic Royalties.";
    static PixelCanvas finishArt;

    sealed record Finishing(FinishLevel Level, string Boss, string File, bool First, bool Best, string Outfit = "funky", bool Calm = false);

    /// <summary>"finish": draws the atlas of the finishing screens again and a sheet for looking at them.</summary>
    public static void BuildFinish(string root, string dir, string preview)
    {
        outDir = preview; pictures = Path.Combine(root, "Assets/Art");
        body = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_body_map.txt"))); display = PixelFont.Parse(File.ReadAllText(Path.Combine(dir, "font_display_map.txt")));
        bodyPx = PngReader.Load(Path.Combine(dir, "font_body.png")); displayPx = PngReader.Load(Path.Combine(dir, "font_display.png"));
        finishArt = PngReader.Load(Path.Combine(dir, "finish_atlas.png")); var atlas = new FinishAtlas(File.ReadAllText(Path.Combine(dir, "finish_atlas_map.txt")));
        finishArt.Upscale(2).SavePng(Path.Combine(preview, "finish_atlas.png"));

        Finishing[] rows = [new(FinishLevel.C, BossIds.MetalGoat, "metal_goat", false, false), new(FinishLevel.B, BossIds.EmoOwl, "emo_owl", true, true), new(FinishLevel.A, BossIds.SynthHawk, "synth_hawk", false, true, "funky_neon"), new(FinishLevel.S, BossIds.MainstreamMantis, "mainstream_mantis", true, true, "funky_golden")];
        const int cols = 6; var sheet = new PixelCanvas(cols * 640, rows.Length * 360);
        for (int r = 0; r < rows.Length; r++)
        {
            float ready = FinishPlan.For(rows[r].Level).Ready, grade = FinishPlan.For(rows[r].Level).At(FinishCue.Grade);
            float[] times = [ready * .1f, ready * .3f, ready * .52f, grade - .1f, grade + .12f, ready + 2f];
            for (int t = 0; t < cols; t++) { DrawFinish(atlas, rows[r], times[t], false); sheet.Blit(c, t * 640, r * 360); if (t >= 4) Save($"finish_{rows[r].Level}_{t}".ToLowerInvariant()); }
        }
        sheet.SavePng(Path.Combine(preview, "finish_sheet.png"));
        DrawFinish(atlas, new(FinishLevel.Defeat, BossIds.McBamboo, "funky", false, false), 1f, false); Save("defeat");
        DrawFinish(atlas, new(FinishLevel.Plain, BossIds.MetalGoat, "dummy_samurai", false, false), 1f, false); Save("finish_plain");
        DrawFinish(atlas, rows[3], 12f, true); Save("victory");
        var clock = System.Diagnostics.Stopwatch.StartNew(); var lights = new FinishLights(640, 360, L.Result.RecordX, L.Result.RecordY, 0xFFC83D, 0xFFF0B0); double build = clock.Elapsed.TotalMilliseconds; clock.Restart();
        var scene = new FinishScene(atlas, FinishPlan.For(FinishLevel.S), 0xFFC83D, false); for (int i = 0; i < 100; i++) { scene.Step(5 + i * .1f, false, false); lights.Paint(scene.Light()); }
        Console.WriteLine($"lights: {build:0.0} ms once, {clock.Elapsed.TotalMilliseconds / 100:0.00} ms per picture, {scene.Back.Quads.Count}+{scene.Front.Quads.Count} quads");
    }

    static void Quads(FinishPen pen, int dx, int dy)
    {
        foreach (var q in pen.Quads)
        {
            var tint = new Rgba((byte)(q.Tint >> 16), (byte)(q.Tint >> 8), (byte)q.Tint, (byte)(q.Tint >> 24));
            for (int y = 0; y < q.To.H; y++) for (int x = 0; x < q.To.W; x++)
            {
                int u = x * q.From.W / q.To.W, v = y * q.From.H / q.To.H; if (q.FlipX) u = q.From.W - 1 - u; if (q.FlipY) v = q.From.H - 1 - v;
                c.Set(q.To.X + x + dx, q.To.Y + y + dy, Mul(finishArt.Get(q.From.X + u, q.From.Y + v), tint));
            }
        }
    }

    static void Letters(string s, UiRect box, int scale, Rgba col)
    {
        var keep = c; c = new PixelCanvas(Math.Max(140, box.W / scale), 30); Text(s, new(0, 0, c.Width, c.Height), col, A.Center, big: true); var big = c.Upscale(scale); c = keep; c.Blit(big, box.X + (box.W - big.Width) / 2, box.Y + (box.H - big.Height) / 2);
    }

    static void DrawFinish(FinishAtlas atlas, Finishing f, float time, bool over)
    {
        var plan = FinishPlan.For(f.Level, f.First, f.Best); bool down = f.Level == FinishLevel.Defeat, won = f.Level >= FinishLevel.C;
        int color = down ? 0x6E8FA0 : f.Level == FinishLevel.Plain ? 0xF0227A : BossCatalog.Find(f.Boss).Color; var scene = new FinishScene(atlas, plan, color, f.Calm);
        scene.Step(time, over || time >= plan.Ready + 30, !won || !f.First); scene.Shake(1, out int sx, out int sy);
        var lights = new FinishLights(640, 360, L.Result.RecordX, L.Result.RecordY, color, 0xFFF0B0); lights.Paint(scene.Light());
        c = new PixelCanvas(640, 360); c.Fill(Rgba.Hex("3A2A38"));
        for (int i = 0; i < c.Px.Length; i++) { uint p = lights.Pixels[i]; c.Set(i % 640, i / 640, new((byte)p, (byte)(p >> 8), (byte)(p >> 16), (byte)(p >> 24))); }
        UiRect At(UiRect r, int dx, int dy) => new(r.X + dx + sx, r.Y + dy + sy, r.W, r.H);
        Quads(scene.Back, sx, sy);

        var strip = PngReader.Load(Path.Combine(pictures, "Characters", f.Outfit, f.Outfit + (won ? "_victory.png" : "_idle.png")));
        int fw = 192, fh = strip.Height, n = strip.Width / fw; float clock = scene.FunkyClock; int first = f.Level == FinishLevel.B ? 9 : 0;
        int frame = !won ? 0 : f.Level == FinishLevel.C ? 14 : clock < 0 ? 9 : Math.Min(n - 1, first + (int)(clock * 11));
        for (int y = 0; y < fh * 2; y++) for (int x = 0; x < fw * 2; x++) c.Set(L.Result.RecordX - fw + x + sx, L.Result.FootY - scene.FunkyUp - (fh - 8) * 2 + y + sy, strip.Get(frame * fw + x / 2, y / 2) is var p && down ? Mul(p, Rgba.Hex("B4C0CC")) : strip.Get(frame * fw + x / 2, y / 2));

        int px = scene.PanelX, py = scene.StripY; if (scene.TitleShown) Letters(won ? "Victory" : down ? "Defeated" : "End of the Tape", At(L.Result.Banner, 0, scene.TitleY), scene.TitleScale, down ? Dim : f.Level == FinishLevel.S ? Rgba.Hex("FFF0B0") : Cream);
        var q = At(L.Result.Portrait, px, 0); Portrait(f.File, q, down ? Rgba.Hex("99A6B3") : null); if (won && scene.SlashShare >= 1) Icon("slash_big", q);
        if (won) Text(BossCatalog.Find(f.Boss).ShortName, At(L.Result.PortraitName, px, 0), Cream, A.Center);
        string[] names = ["Time", "Hits taken", "Perfect dodges", "Flasks used", "Flasks regained", down ? "Phase reached" : "Score"], values = ["4:23", "2", "12", "3", "1", down ? "3" : "94 of 100"];
        for (int i = 0; i < 6; i++) { Text(names[i], At(L.Result.Stat.Row(i, L.Result.StatStep), px, 0), Dim); if (scene.Counted(i, 6) > .5) Text(values[i], At(L.Result.StatValue.Row(i, L.Result.StatStep), px, 0), Cream); }
        if (won && scene.GradeShown) Letters(f.Level.ToString(), At(L.Result.Grade, px, 0), scene.GradeScale, f.Level == FinishLevel.S ? Gold : f.Level == FinishLevel.A ? Magenta : f.Level == FinishLevel.B ? BrightTeal : Cream);
        if (won && scene.VerdictShown) Text(f.Best ? "New best run!" : "Best: A  3:58", At(L.Result.GradeNote, px, 0), f.Best ? Cream : Dim, A.Center);
        bool shortLine = !won || !f.First; Text(down ? "Shake it off. Another round?" : won ? BossCatalog.Find(f.Boss).Name + " has been outplayed." + (f.First ? "\n" + LongestReward : "") : "Dummy Samurai has been outplayed. Your saved game was not touched.", At(shortLine ? L.Result.ShortLine : L.Result.Line, 0, py), Cream, A.Center, A.Center, wrap: true);
        if (time >= plan.Ready || over) { if (won) Button("Return to Shrine", f.First ? L.Result.Button : L.Result.ShortButton, 1, true); else { Button("Retry", L.Result.FirstOfTwo, 1, true); Button("Return to Shrine", L.Result.FirstOfTwo.Row(1, L.Result.ButtonStep), 0, true); } Prompts(("Enter", "Select")); } else Prompts(("Enter", "Skip"));
        if (f.First && (over || time >= plan.At(FinishCue.FirstWin))) c.Blit(PngReader.Load(Path.Combine(pictures, "Katanas", "big_" + Katanas.OfBoss(f.Boss).Art + ".png")), L.Result.Katana.X + sx, L.Result.Katana.Y + sy);
        Quads(scene.Front, sx, sy); c.Rect(0, 0, 640, 360, White.WithAlpha((byte)(scene.Flash * 255)));
    }
}

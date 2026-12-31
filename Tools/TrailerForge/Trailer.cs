/// <summary>The cut list. Times are seconds of the song; beats measured from its waveform (128 BPM, a beat is about 0.468 s).</summary>
public static class Trailer
{
    private static Film f;
    private static readonly string[] Own = ["funky.quick_draw", "funky.rake", "funky.banana_boogie", "funky.cyclone", "funky.execution"];
    private static readonly string[] Mix = ["hawk_remix.laser_draw", "goat_remix.iron_cleave", "pop_remix.glitter_burst", "pop_remix.star_spin", "dub_remix.earthshaker"];
    private static readonly string[] MixNames = ["Laser Draw", "Iron Cleave", "Glitter Burst", "Star Spin", "Earthshaker"], MixIcons = ["icon_synth_15", "icon_metal_15", "icon_pop_15", "icon_pop_15", "icon_dub_15"];
    private static readonly string[] OwnNames = ["Quick Draw", "Rake", "Banana Boogie", "Funky Cyclone", "Execution"], OwnIcons = [.. Enumerable.Repeat("brand_funky_15", 5)];

    /// <summary>Shows a take so that a note of it falls on a second of the song. A take that is not filmed yet becomes a plain card.</summary>
    private static void On(double from, string take, string note, double at, int nth = 0, int plus = 0, double loud = 1, string missing = null)
    {
        if (!Take.Exists(take))
        {
            int here = f.Cuts.Count;
            f.Cuts.Add(new Cut { From = from });
            f.Draw(from, from + .001, (p, t) => { });
            holes.Add((from, missing ?? take));
            return;
        }
        f.Add(from, take, (note == null ? 0 : Take.Get(take).Find(note, nth)) + plus, at, 1, loud);
    }
    private static readonly List<(double from, string what)> holes = [];

    private static void Sign(double from, double to, string text, int cx = 960, int cy = 150, int k = 5, uint color = Kit.Gold) => f.Draw(from, to, (p, t) => Kit.Sign(p, t, text, cx, cy, k, color));
    private static void Tag(double from, double to, string icon, string text) => f.Draw(from, to, (p, t) =>
    {
        int w = Kit.Big.Width(text) * 3 + 190, x = 90 - (int)((1 - Kit.Pop(t)) * 200) * 3;
        Kit.Plate(p, x, 852, w, 108, Kit.Ink, Kit.Gold);
        Kit.Icon(p, icon, x + 90, 906, 2);
        Kit.Big.Write(p, text, x + 160, 906 - Kit.Big.Cap * 3 / 2 - 3, 3, Kit.Cream, 0);
    });

    public static Film Build()
    {
        f = new Film { Length = 81.5 };
        f.GameLoudness = t => t < 14.2 ? .44 : t is > 56.5 and < 59.38 ? .5 : t is >= 59.38 and < 63 ? .32 : t is >= 63 and < 69.7 ? .24 : .37;
        Opening();
        FirstChorus();
        Rivals();
        Systems();
        SecondChorus();
        Breath();
        Finale();
        foreach (var (from, what) in holes)
        {
            double end = f.Cuts.Where(c => c.From > from + .01).Select(c => c.From).DefaultIfEmpty(f.Length).Min();
            f.Drawings.Insert(0, (from, end, (p, t) => { p.Fill(0, 0, p.W, p.H, 0x1A2430); Kit.Small.Write(p, "To be filmed:", 960, 460, 4, Kit.Dim); Kit.Small.Write(p, what, 960, 530, 5, Kit.Cream); }));
        }
        return f;
    }

    private static void Opening()
    {
        f.Cuts.Add(new Cut { From = 0 });
        On(.2, "alone_close", null, .2, plus: 10);
        On(.67, "alone_wide", null, .67, plus: 20);
        On(1.13, "alone_wide", null, 1.13, plus: 92);
        f.Draw(1.6, 4.88, (p, t) => { int w = Kit.Small.Width("A game created with AI") * 4 + 110; Kit.Plate(p, 960 - w / 2 - 12, 880, w, 78, Kit.Ink, Kit.Gold); Kit.Small.Write(p, "A game created with AI", 966, 900, 4, Kit.Cream); });
        Glimpses();
        On(9.6, "alone_close", "start", 12.30);
        f.Draw(11.05, 12.95, (p, t) =>
        {
            double press = t - (12.30 - 11.05);
            int down = press is >= 0 and < .14 ? 15 : 0;
            Kit.Icon(p, "mouse_left", 960, 300 + down, down > 0 ? 13 : 14);
        });
        Sign(11.65, 12.95, "One button", cy: 520, k: 6);
        Sign(13.36, 14.2, "Five moves", cy: 340, k: 6);
    }

    /// <summary>Rivals on the hits of the bass: name and sign, one heavy moment each.</summary>
    private static void Glimpses()
    {
        (double at, string take, int frame, string icon, string name)[] all =
        [
            (4.88, "close_Metal", 4, "icon_metal_32", "Metal Goat"), (5.70, "close_Synth", 34, "icon_synth_32", "Synth Hawk"),
            (6.30, "close_Dub", 12, "icon_dub_32", "Bass Peacock"), (6.77, "close_Rap", 20, "icon_rap_32", "MC Bamboo"),
            (7.24, "close_Grunge", 28, "icon_grunge_32", "Kurt Crowbain"), (7.72, "close_Emo", 8, "icon_emo_32", "Emo Owl"),
            (8.19, "close_Punk", 6, "icon_punk_32", "Punk Rat"), (8.66, "close_Pop", 42, "icon_pop_32", "Pop Flamingo"),
        ];
        for (int i = 0; i < all.Length; i++)
        {
            var g = all[i];
            On(g.at, g.take, null, g.at, 0, g.frame);
            Tag(g.at, i + 1 < all.Length ? all[i + 1].at : 9.6, g.icon, g.name);
        }
    }

    private static void FirstChorus()
    {
        string[] stage = ["Metal", "Synth", "Dub", "Punk", "Emo"];
        double[] beat = [14.29, 15.23, 16.16, 17.10, 18.04];
        for (int i = 0; i < 5; i++)
        {
            On(i == 0 ? 13.9 : beat[i] - .34, "own_" + stage[i], "hit Player " + Own[i], beat[i]);
            int step = i;
            double end = i < 4 ? beat[i + 1] - .34 : 18.75;
            f.Draw(beat[i], end, (p, t) => Kit.Call(p, t, step, 960, 190, 5));
            f.Draw(i == 0 ? 13.9 : beat[i], i < 4 ? beat[i + 1] : 18.75, (p, t) => Kit.Bar(p, t + (step == 0 ? 13.9 : beat[step]) >= beat[step] ? step : -1, step == 0 ? t - .39 : t));
            f.Punches.Add((beat[i], i == 4 ? 5 : 3));
        }
    }

    private const double Beat = .4685;

    /// <summary>One finished move on one beat, with the bar below showing the combo it belongs to.</summary>
    private static void Move(double from, double to, string take, string move, double at, int step, string[] names, string[] icons, int nth = 0)
    {
        On(from, take, "hit Player " + move, at, nth);
        f.Draw(from, to, (p, t) => Kit.Bar(p, from + t >= at ? step : step - 1, from + t - at, names, icons));
        f.Punches.Add((at, 3));
    }

    private static void Menu(double from, string take, string note, double at, int zoom, int x, int y, int nth = 0, int plus = 0)
    {
        On(from, take, note, at, nth, plus, 1.6);
        if (f.Cuts[^1].Take != null) { f.Cuts[^1].Zoom = zoom; f.Cuts[^1].X = x; f.Cuts[^1].Y = y; }
    }

    private static string[] With(string[] all, string[] mine, params int[] changed) => [.. Enumerable.Range(0, 5).Select(i => changed.Contains(i) ? mine[i] : all[i])];

    private static void Rivals()
    {
        // The same five without a break: what one button does.
        On(18.75, "own_Rap", "hit Player " + Own[0], 18.97);
        f.Draw(18.75, 20.95, (p, t) => { int step = -1; double since = 9; Cut c = f.Cuts.Last(k => k.From <= 18.75 + 1e-6 && k.Take != null); int frame = c.Frame(18.75 + t); for (int i = 0; i < 5; i++) { int hit = Take.Get(c.Take).Find("hit Player " + Own[i]); if (frame >= hit) { step = i; since = (frame - hit) / 60.0; } } Kit.Bar(p, step, since, OwnNames, OwnIcons); });

        // "Five hits, my hits, watch me choose": change a move, use it at once.
        Menu(20.95, "ui_loadout", "chosen " + Mix[0], 21.78, 4, 0, 110);
        Move(22.16, 22.95, "mix_1", Mix[0], 22.38, 0, With(OwnNames, MixNames, 0), With(OwnIcons, MixIcons, 0));
        Menu(22.95, "ui_loadout", "chosen " + Mix[1], 23.42, 4, 0, 110);
        Move(23.70, 24.36, "mix_2", Mix[1], 23.98, 1, With(OwnNames, MixNames, 0, 1, 3), With(OwnIcons, MixIcons, 0, 1, 3));
        Menu(24.36, "ui_loadout", "chosen " + Mix[2], 24.62, 4, 0, 110);
        Move(24.83, 25.72, "mix_3", Mix[2], 25.05, 2, MixNames, MixIcons);
        Move(25.72, 26.66, "mix_3", Mix[3], 25.99, 3, MixNames, MixIcons);
        Move(26.66, 28.2, "mix_3", Mix[4], 26.93, 4, MixNames, MixIcons);
        Sign(27.2, 28.2, "Your combo", cy: 200, k: 6);

        // Beat them, take their moves.
        On(28.2, "close_Metal", null, 28.34, plus: 60);
        Tag(28.2, 29.1, "icon_metal_32", "Metal Goat");
        On(29.1, "set_Metal", "hit Player goat_remix.apocalypse", 29.40, 0);
        Sign(29.28, 30.08, "Beat them", cy: 190, k: 5);
        On(30.08, "close_Synth", null, 30.22, plus: 47);
        Tag(30.08, 30.95, "icon_synth_32", "Synth Hawk");
        On(30.95, "set_Synth", "hit Player hawk_remix.final_transmission", 31.27, 0);
        Sign(31.16, 31.95, "Take their moves", cy: 190, k: 5);
        On(31.95, "mix_final", "hit Player " + Mix[0], 32.08);
        f.Draw(31.95, 34.95, (p, t) => { if (!Take.Exists("mix_final")) return; int step = -1; double since = 9; int frame = Take.Get("mix_final").Find("hit Player " + Mix[0]) + (int)Math.Round((31.95 + t - 32.08) * 60); for (int i = 0; i < 5; i++) { int hit = Take.Get("mix_final").Find("hit Player " + Mix[i]); if (frame >= hit) { step = i; since = (frame - hit) / 60.0; } } Kit.Bar(p, step, since, MixNames, MixIcons); });
        On(34.95, "set_Emo", "hit Player owl_remix.final_goodbye", 35.35);
        Sign(33.95, 35.7, "55 moves to mix", cy: 190, k: 5);
    }

    private static void Systems()
    {
        Menu(35.70, "ui_loadout", "chosen " + Mix[4], 35.82, 4, 0, 110);
        Sign(35.82, 36.5, "Pick", cx: 1500, cy: 880, k: 6);
        Menu(36.5, "ui_loadout", "chosen tech", 36.62, 4, 0, 150);
        Sign(36.57, 37.42, "Swap", cx: 1500, cy: 880, k: 6);
        Menu(37.42, "ui_relics", "worn", 37.54, 3, 320, 180, 1);
        Sign(37.54, 38.4, "Stack", cx: 1500, cy: 880, k: 6);
        On(38.4, "remix_goat", "struck", 38.55, missing: "Drop it: a Remix Attack lands");
        Sign(38.55, 39.4, "Drop", cx: 1500, cy: 880, k: 6);

        string[] art = ["cherry_bomb", "glow_sticks", "laser_disc", "mirror_ball"], name = ["Cherry Bomb", "Glow Sticks", "Laser Disc", "Mirror Ball"];
        for (int i = 0; i < 4; i++)
        {
            double at = 39.57 + i * Beat;
            On(i == 0 ? 39.4 : at - .16, "throw_" + art[i], "hit Player", at);
            Tag(i == 0 ? 39.4 : at - .16, i < 3 ? at + Beat - .16 : 41.28, "hand_" + art[i], name[i]);
        }
        string[] tech = ["phase_shift", "shadow_glide", "scurry", "spotlight_step"], techName = ["Phase Shift", "Shadow Glide", "Scurry", "Spotlight Step"], techIcon = ["icon_synth_32", "icon_emo_32", "icon_punk_32", "icon_pop_32"];
        for (int i = 0; i < 4; i++)
        {
            double at = 41.44 + i * Beat;
            On(at - .16, "tech_" + tech[i], "tech", at);
            Tag(at - .16, i < 3 ? at + Beat - .16 : 43.30, techIcon[i], techName[i]);
        }
    }

    /// <summary>Shows a take from a frame on; for passages, where no hit has to land.</summary>
    private static void Go(double from, string take, int frame, double loud = 1) => On(from, take, null, from, 0, frame, loud);

    /// <summary>All eight, their chases and falls. Two beats each.</summary>
    private static void SecondChorus()
    {
        Go(43.30, "way_Pop_3", 340);
        Go(44.25, "duel_Punk_5", 342);
        Go(45.19, "way_Emo_2", 118);
        Go(46.13, "duel_Dub_5", 470);
        Go(47.07, "duel_Metal_3", 535);
        Go(48.00, "way_Punk_4", 120);
        Go(48.94, "duel_Synth_4", 385);
        Go(49.88, "duel_Pop_2", 250);
        Go(50.82, "way_Rap_4", 330);
        Go(51.75, "duel_Emo_4", 380);
        Go(52.69, "way_Dub_3", 118);
        Go(53.62, "way_Grunge_4", 318);
        Go(54.56, "way_Synth_3", 112);
        Sign(43.32, 45.10, "Eight rivals", cy: 190);
        Sign(47.07, 48.90, "The stage fights back", cy: 190);
        Go(55.50, "mantis_tease", 50);
    }

    /// <summary>The breath: the wheel of katanas turns on every beat, he takes his own, and Funky Explosion begins with it. Its strike is the biggest moment of the song.</summary>
    private static void Breath()
    {
        Menu(56.60, "ui_wheel", "turn", 56.92, 3, 320, 180);
        Menu(58.79, "ui_wheel", "taken", 58.79, 6, 480, 214);
        On(59.38, "remix_funky", "struck", Biggest);
        Sign(60.57, 61.42, "Make it yours", cy: 870, k: 6);
    }
    private const double Biggest = 62.082;

    private static void Finale()
    {
        f.Punches.Add((Biggest, 6));
        // One Remix Attack to two beats: its best moment on the first, its finisher on the second.
        (string art, int moment)[] remix = [("hawk", 215), ("crow", 298), ("dub", 261), ("rap", 210), ("punk", 303), ("owl", 262), ("pop", 312)];
        double[] beat = [63.04, 63.52, 63.99, 64.47, 64.95, 65.42, 65.89, 66.36, 66.84, 67.31, 67.78, 68.26, 68.73, 69.20];
        for (int i = 0; i < 7; i++)
        {
            On(beat[i * 2], "remix_" + remix[i].art, null, beat[i * 2], plus: remix[i].moment);
            if (!Take.Exists("remix_" + remix[i].art)) continue;
            On(beat[i * 2 + 1] - .05, "remix_" + remix[i].art, "struck", beat[i * 2 + 1]);
            f.Punches.Add((beat[i * 2 + 1], 4));
        }
        On(69.67, "srank", "finish Grade", 70.61, missing: "Victory with rank S");
        On(71.56, "set_Punk", "hit Player punk_remix.anarchy", 72.03);
        On(72.50, "set_Dub", "hit Player dub_remix.earthshaker", 72.97);
        EndCard(73.45);
    }

    /// <summary>Title, maker and the notice. The notice stands from 75.33 to the end: longer than six seconds.</summary>
    private static void EndCard(double from)
    {
        f.Cuts.Add(new Cut { From = from });
        f.Draw(from, f.Length, (p, t) =>
        {
            Stage.Draw(p, t);
            int k = t < .05 ? 4 : 3;
            double land = t + from - 77.21;
            int up = land is >= 0 and < .2 ? (int)((.2 - land) * 40) * 3 : 0;
            Kit.Logo(p, 960, 230 - up, k);
            if (t > .47) Kit.Sign(p, t - .47, "Stylish Samurai", 960, 440, 3, Kit.Cream);
            if (t > .94) { Kit.Small.Write(p, "Ausgrave Royalty", 960, 560, 5, Kit.Cream); Kit.Small.Write(p, "Early build on itch.io", 960, 640, 4, Kit.Gold); }
            if (t > 1.88)
            {
                Kit.Plate(p, 240, 780, 1420, 150, Kit.Ink, Kit.Gold, .96);
                Kit.Small.Write(p, "Made with AI: art, music and code created with", 975, 804, 4, Kit.Cream);
                Kit.Small.Write(p, "Claude, Suno and Retro Diffusion, directed by a human.", 975, 862, 4, Kit.Cream);
            }
        });
    }
}

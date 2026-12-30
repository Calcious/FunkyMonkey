using ForgeCore;
namespace CharacterForge;

/// <summary>What the programmer has to know about each clip. The numbers come from the clips themselves, so the file cannot go stale.</summary>
public static class MantisTiming
{
    static readonly (string part, string[] names)[] Parts =
    {
        ("Act 1, 2, 4: in the jacket", new[] { "idle", "walk", "turn", "intro", "phase", "recover", "stagger", "defeat", "tumble", "rise", "telegraph_sign_here", "attack_sign_here", "telegraph_fine_print", "attack_fine_print", "telegraph_leaf_sway", "attack_leaf_sway", "leaf_strike", "telegraph_pounce", "attack_pounce", "telegraph_exclusive_deal", "attack_exclusive_deal" }),
        ("Covers, shared by all eight", new[] { "telegraph_cover", "attack_cover", "hook" }), ("Act 5: without the jacket", new[] { "vest_", "stolen" }), ("Act 6: on top of the chart", new[] { "throne" }), ("Act 7: the true form", new[] { "true_", "swarm", "final_cut" })
    };
    /// <summary>Frames on which something lands, and what it is. Names without the prefix of the form.</summary>
    static readonly Dictionary<string, (int[] at, string note)> Notes = new()
    {
        ["idle"] = (new[] { 5 }, "a glint runs over the glasses; he tugs at his cuff around frame 13"), ["walk"] = (new[] { 0, 8 }, "a foot comes down; one loop covers 67 px (2.1 units), so 1.6 units per second without sliding"), ["turn"] = (new[] { 3 }, "from left to right; mirror the sprite from this frame on if you flip in code. The head turns first"),
        ["intro"] = (new[] { 3, 9, 11, 14 }, "looks at the watch / turns round / glasses glint / claws fall open with a snap"), ["phase"] = (new[] { 6, 8, 10, 15 }, "three strokes over the sleeve / glint"), ["recover"] = (new[] { 0 }, "OPEN. Bows to the applause, loops as long as the opening lasts"), ["stagger"] = (new[] { 0, 4 }, "OPEN. Hit / legs tangle; the last frame can be held"),
        ["defeat"] = (new[] { 0, 9, 15 }, "last blow / on his knee / down; hold the last frame"), ["tumble"] = (new[] { 0 }, "falling between two acts, one turn per loop, pivot under him"), ["rise"] = (new[] { 3, 5 }, "leaves the floor / out of the picture, the cell is empty from here"),
        ["sign_here"] = (new[] { 2 }, "HIT, straight ahead, from the shoulder at 2.0 units height down to the tip at 1.1, the tip is 6 units from his middle until frame 5. Safe behind him"), ["fine_print"] = (new[] { 1, 4, 7, 11 }, "draws line 1 / line 2 / line 3 (the lines are mantis_line, no damage) / HIT: he folds the claws and all lines close"), ["leaf_sway"] = (new[] { 12 }, "to here he sways (a hit starts leaf_strike) / from here he straightens the tie: OPEN"), ["leaf_strike"] = (new[] { 0, 4 }, "appears behind Funky in a burst of leaves / HIT, 3 units in front of him. Glint 0.1 s after he appears"),
        ["pounce"] = (new[] { 3, 10, 11, 16 }, "gone, the cell is empty / back in the picture / HIT, lands with both claws, 2.8 units in front / HIT to both sides, 2.6 units each. The spot has to be locked before frame 10"), ["exclusive_deal"] = (new[] { 2, 9, 16 }, "contracts fly / HIT on the floor, 1.0 to 3.4 units in front / HIT, the same again. A glint two frames before each"),
        ["cover"] = (new[] { 0, 4, 8, 12 }, "one beat each, 0.33 s apart. Loop it as long as the cover lasts (speed it so that a beat is a beat of the cover)"), ["telegraph_cover"] = (new[] { 4 }, "the snap: start the record (mantis_record_*, clip flip) here, 1.4 units in front of him and 3.5 up"), ["hook"] = (new[] { 5, 12 }, "glint, 0.33 s before the blow / HIT, 0.6 s after the start: from the floor to above his head, 3.2 units in front. Start it on the last beat of the cover"),
        ["vest_phase"] = (new[] { 4, 9 }, "slips out of the jacket / it lies on the floor behind him"),
        ["stolen_quick_draw"] = (new[] { 2, 3 }, "HIT, both frames, 1.85 units in front, hip height"), ["stolen_rake"] = (new[] { 2, 5 }, "HIT from above / HIT from below, 2.0 units in front"), ["stolen_banana_boogie"] = (new[] { 4, 6 }, "HIT from the first to the second, from above his head to the floor, 1.8 units in front"), ["stolen_cyclone"] = (new[] { 3, 6, 10 }, "HIT to both sides each time, 1.7 units, hip height"), ["stolen_execution"] = (new[] { 5, 7 }, "small glint / HIT, one line from 0.9 units behind to 3.0 units in front of him, at 1.2 units height"),
        ["throne"] = (new[] { 12 }, "a glint on the gold watch. The stack of gold records he sits on is in the clip and stands on the foot line; his hurt box is about 1.6 wide and 3.6 high, middle 0.3 behind the pivot"), ["throne_hit"] = (new[] { 0, 9 }, "Funky's hit / in balance again; then back to throne"), ["throne_fall"] = (new[] { 0, 6 }, "third hit / off the stack and in the air; goes over into tumble"),
        ["true_phase"] = (new[] { 4, 6, 9 }, "a seam gives / another / the suit bursts, four wings"), ["true_idle"] = (new[] { 9 }, "twitch"), ["true_walk"] = (new[] { 0, 6 }, "a foot comes down; one loop covers 98 px (3.1 units), so 3.6 units per second"), ["true_recover"] = (new[] { 0 }, "OPEN. Out of breath, hands on his knees"), ["true_defeat"] = (new[] { 0, 5, 13 }, "last blow / the stolen record comes off / it breaks: Funky's song starts here. Hold the last frame"),
        ["swarm"] = (new[] { 0 }, "HIT the whole time, from 2.8 units behind the pivot to 2.5 in front, 1.5 to 3.8 units above it (wings are only picture). ONE crossing of 0.6 s that loops, four of them are the attack. The game moves him"), ["final_cut"] = (new[] { 3 }, "HIT, 4.7 units in front, from above to the floor. Play it once at each of the three places, in the order of the glints"), ["final_cut_leap"] = (new[] { 3, 5 }, "leaves the floor / the cell is empty from here"), ["final_cut_close"] = (new[] { 1, 6, 9 }, "lands, no hit / glint on both claws / HIT over the whole middle, 5.5 units to each side. After frame 13 he is OPEN, go on with true_recover")
    };
    public static void Save(string dir, List<Clip> clips)
    {
        var o = new System.Text.StringBuilder("# Mainstream Mantis: timing of the clips\n\nWritten by `dotnet run mantis` in Tools/CharacterForge, do not edit. Cell 400x176 px, 32 px = 1 unit, facing right, pivot in the middle of the width on the foot line. At most 20 frames per clip (a strip may be 8192 px wide).\n\n");
        o.Append("Names: a clip that exists in several forms has the prefix of its form (`vest_` act 5, `true_` act 7, none = jacket), one that exists in one form only has no prefix (`attack_stolen_rake`, `attack_swarm`).\n\nEvery telegraph: folded up after 0.15 s, then completely still, the glint begins 0.25 s before the end and is brightest at 0.2 s; the last frame can be held. Percent = moment / length of the clip.\n");
        var left = clips.ToList();
        foreach (var (part, names) in Parts)
        {
            var mine = left.Where(c => names.Any(n => n.EndsWith('_') ? c.Name.StartsWith(n) : c.Name == n || (n is "stolen" or "throne" or "swarm" or "final_cut") && c.Name.Contains(n))).ToList(); left.RemoveAll(mine.Contains); if (mine.Count == 0) continue;
            o.Append($"\n## {part}\n\n| Clip | Frames | fps | Seconds | Loop | Moments: frame (percent, seconds) | Picture reaches in front, units | What |\n|---|---|---|---|---|---|---|---|\n");
            foreach (var c in mine)
            {
                string n = c.Name; bool tell = n.Contains("telegraph_"); string bare = n.Replace("vest_", "").Replace("true_", ""); var k = Notes.TryGetValue(n, out var a) ? a : Notes.TryGetValue(bare, out a) ? a : tell ? (new[] { c.Frames.Count - 5, c.Frames.Count - 4 }, "glint begins / brightest; hold the last frame") : Notes.TryGetValue(bare.Replace("attack_", ""), out a) ? a : throw new Exception("no timing for " + n);
                if (n is "telegraph_final_cut") k = (new[] { 7, 11, 15 }, "glint on one claw / on the other / on the eyes; light the three places on these frames"); if (k.Item1.Any(f => f >= c.Frames.Count)) throw new Exception("timing of " + n);
                o.Append($"| {n} | {c.Frames.Count} | {c.Fps} | {F(c.Frames.Count / (double)c.Fps)} | {(c.Loop ? "yes" : "")} | {string.Join(" / ", k.Item1.Select(f => $"{f} ({100.0 * f / c.Frames.Count:0} %, {F(f / (double)c.Fps)})"))} | {string.Join(" / ", k.Item1.Select(f => F(Front(c.Frames[f].C))))} | {k.Item2} |\n");
            }
        }
        if (left.Count > 0) throw new Exception("not in the timing file: " + left[0].Name); o.Append("\n## Effects (folder fx)\n\n" + MantisStrips.Table); File.WriteAllText(Path.Combine(dir, "timing.md"), o.ToString().Replace("\r", ""));
    }
    static double Front(PixelCanvas c) { for (int x = c.Width - 1; x > c.Width / 2; x--) for (int y = 0; y < c.Height; y++) if (c.Get(x, y).A > 0) return (x + 1 - c.Width / 2) / 32.0; return 0; }
    static string F(double d) => d.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
}

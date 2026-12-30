using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Provisional tuning for the moves Funky remixes from bosses. See Docs/Production/07-metal-goat-remixes.md.
    /// Metal Goat's set is slower than Funky's own, but hits harder and staggers more.
    /// </summary>
    public static class RemixMoves
    {
        /// <returns>False when the id is not a remix.</returns>
        public static bool Fill(MoveDefinition m, string id)
        {
            switch (id)
            {
                case MoveIds.HornRushRemix:
                    StartingMoves.Describe(m, "Horn Rush Remix", "Hat down, horns up. A quick charge that closes the gap.", "remix_horn_rush", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.1f, 0.14f, 0.18f, 0.12f, 0.5f, 2.6f);
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.1f, 0.14f, 0.9f, 0.8f, 1.7f, 1.1f, 7f, 10f, 3f, 0.05f) };
                    return true;
                case MoveIds.IronCleaveRemix:
                    StartingMoves.Describe(m, "Iron Cleave Remix", "A wide axe swing. Its echo cuts a second time.", "remix_iron_cleave", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.16f, 0.24f, 0.2f, 0.12f, 0.5f, 0.7f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.16f, 0.08f, 1.3f, 0.75f, 2.5f, 1.1f, 10f, 10f, 2f, 0.05f),
                        StartingMoves.Hit(0.34f, 0.06f, 1.3f, 0.75f, 2.5f, 1.1f, 4f, 4f, 1f, 0.03f)
                    };
                    return true;
                case MoveIds.ForgeHammerRemix:
                    StartingMoves.Describe(m, "Forge Hammer Remix", "Leap up and slam the stage. The shock hits both sides.", "remix_forge_hammer", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.28f, 0.2f, 0.28f, 0.14f, 0.55f, 1.2f);
                    m.leapVelocity = 10f; // lands about 0.36 s in, just before the shock
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.28f, 0.08f, 1f, 0.9f, 1.8f, 2.2f, 13f, 16f, 3f, 0.06f),
                        StartingMoves.Hit(0.39f, 0.08f, 0.4f, 0.45f, 4f, 0.9f, 6f, 10f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.SteelTempestRemix:
                    StartingMoves.Describe(m, "Steel Tempest Remix", "A headbanging windmill that keeps rolling forward.", "remix_steel_tempest", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.14f, 0.56f, 0.24f, 0.14f, 0.6f, 1.6f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.06f, 0f, 0.95f, 3.2f, 1.5f, 4f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.3f, 0.06f, 0f, 0.95f, 3.2f, 1.5f, 4f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.46f, 0.06f, 0f, 0.95f, 3.2f, 1.5f, 4f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.62f, 0.08f, 0f, 0.95f, 3.4f, 1.5f, 8f, 8f, 3f, 0.06f)
                    };
                    return true;
                case MoveIds.ApocalypseRemix:
                    StartingMoves.Describe(m, "Apocalypse Remix", "Slide in on your knees, hit one last chord, and the stage erupts.", "remix_apocalypse", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.5f, 0.36f, 0.5f, 0.1f, 0f, 2f);
                    HitWindow eruption = StartingMoves.Hit(0.74f, 0.12f, 2f, 1.2f, 3.6f, 2.4f, 22f, 28f, 7f, 0.14f);
                    eruption.heavy = true;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.5f, 0.08f, 1.3f, 0.6f, 2.6f, 1.1f, 10f, 12f, 1f, 0.05f), eruption };
                    return true;
                case MoveIds.LaserDrawRemix:
                    StartingMoves.Describe(m, "Laser Draw Remix", "Blink forward on a line of light. The cut lands behind you.", "remix_laser_draw", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.08f, 0.12f, 0.16f, 0.12f, 0.5f, 3.2f);
                    m.travelSeconds = 0.12f;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.1f, 0.1f, -0.4f, 0.85f, 4.4f, 1.1f, 7f, 4f, 2f, 0.05f) };
                    return true;
                case MoveIds.NeonCrossRemix:
                    StartingMoves.Describe(m, "Neon Cross Remix", "Moonwalk in and cut an X. It pops a beat later.", "remix_neon_cross", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.22f, 0.3f, 0.1f, 0.08f, 0.5f, 1.6f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.22f, 0.06f, 1.1f, 0.9f, 2.1f, 1.4f, 4f, 3f, 1f, 0.03f),
                        StartingMoves.Hit(0.33f, 0.06f, 1.1f, 0.9f, 2.1f, 1.4f, 4f, 3f, 1f, 0.03f),
                        StartingMoves.Hit(0.45f, 0.07f, 1.2f, 0.9f, 2.8f, 2f, 7f, 6f, 2f, 0.06f)
                    };
                    return true;
                case MoveIds.AfterimageArrayRemix:
                    StartingMoves.Describe(m, "Afterimage Array Remix", "Do the robot. Three neon copies slash their way forward.", "remix_afterimage_array", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.14f, 0.42f, 0.2f, 0.14f, 0.55f, 2.4f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.08f, 0.8f, 0.9f, 2.4f, 1.6f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.31f, 0.08f, 1.6f, 0.9f, 2.4f, 1.6f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.48f, 0.08f, 2.4f, 0.9f, 2.4f, 1.6f, 8f, 6f, 2f, 0.06f)
                    };
                    return true;
                case MoveIds.PrismSpiralRemix:
                    StartingMoves.Describe(m, "Prism Spiral Remix", "Corkscrew up through a column of light, then float down.", "remix_prism_spiral", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.13f, 0.61f, 0.2f, 0.16f, 0.7f, 1f);
                    m.leapVelocity = 13f;
                    m.fallGravity = 0.2f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.13f, 0.07f, 0f, 0.9f, 3f, 2f, 5f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.3f, 0.07f, 0f, 0.7f, 3f, 2.4f, 5f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.47f, 0.07f, 0f, 0.4f, 3f, 2.8f, 5f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.64f, 0.1f, 0f, 0.2f, 3.6f, 3.4f, 7f, 6f, 2f, 0.06f)
                    };
                    return true;
                case MoveIds.FinalTransmissionRemix:
                    StartingMoves.Describe(m, "Final Transmission Remix", "Spring back, play the blade like a keytar, and let one long beam answer.", "remix_final_transmission", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.44f, 0.44f, 0.24f, 0.1f, 0f, -2.4f);
                    m.travelSeconds = 0.26f;
                    m.leapVelocity = 5f;
                    HitWindow beam = StartingMoves.Hit(0.56f, 0.28f, 5.2f, 0.95f, 9.2f, 1.6f, 24f, 20f, 6f, 0.12f);
                    beam.heavy = true;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.44f, 0.08f, 1.2f, 0.9f, 2f, 1.4f, 5f, 4f, 0f, 0.03f), beam };
                    return true;
                case MoveIds.RustCutRemix:
                    StartingMoves.Describe(m, "Rust Cut Remix", "Slide in on your knees and rip upward. An echo of you does it again.", "remix_rust_cut", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.21f, 0.18f, 0.06f, 0.08f, 0.5f, 3.5f);
                    m.travelSeconds = 0.2f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.21f, 0.08f, 1f, 1f, 2.4f, 1.9f, 6f, 8f, 2f, 0.05f),
                        StartingMoves.Hit(0.33f, 0.06f, 0.6f, 1f, 3f, 1.9f, 3f, 4f, 1f, 0.03f)
                    };
                    return true;
                case MoveIds.FeedbackRemix:
                    StartingMoves.Describe(m, "Feedback Remix", "Lean back and strum the blade. Two rings of noise burst around you.", "remix_feedback", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.16f, 0.32f, 0.12f, 0.1f, 0.5f, 0.8f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.16f, 0.08f, 0f, 0.95f, 3.4f, 1.9f, 5f, 6f, 1f, 0.03f),
                        StartingMoves.Hit(0.4f, 0.08f, 0f, 0.95f, 5.2f, 2.4f, 9f, 10f, 3f, 0.06f)
                    };
                    return true;
                case MoveIds.BrokenChordRemix:
                    StartingMoves.Describe(m, "Broken Chord Remix", "Windmill your arm through three broken hops. Every landing raises a wall of sound.", "remix_broken_chord", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.16f, 0.55f, 0.09f, 0.12f, 0.55f, 2.8f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.16f, 0.07f, 1.1f, 1.1f, 1.9f, 2.4f, 5f, 6f, 1f, 0.03f),
                        StartingMoves.Hit(0.33f, 0.07f, 1.1f, 1.1f, 1.9f, 2.4f, 5f, 6f, 1f, 0.03f),
                        StartingMoves.Hit(0.63f, 0.08f, 1.2f, 1.2f, 2.5f, 2.6f, 11f, 13f, 3f, 0.07f)
                    };
                    return true;
                case MoveIds.MeltdownRemix:
                    StartingMoves.Describe(m, "Meltdown Remix", "Lose it completely. Six wild cuts while you stumble, spin and roll.", "remix_meltdown", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.1f, 0.66f, 0.14f, 0.12f, 0.6f, 2f);
                    m.hits = new List<HitWindow>();
                    float[] cuts = { 0.1f, 0.2f, 0.33f, 0.43f, 0.56f, 0.7f };   // the frames where his blade lands
                    for (int i = 0; i < 6; i++)
                        m.hits.Add(StartingMoves.Hit(cuts[i], 0.06f, i % 2 == 0 ? 0.9f : 0.3f, 0.95f, 2.8f, 1.8f, i == 5 ? 7f : 3f, i == 5 ? 7f : 4f, i == 5 ? 3f : 0f, i == 5 ? 0.06f : 0.02f));
                    return true;
                case MoveIds.LastEncoreRemix:
                    StartingMoves.Describe(m, "Last Encore Remix", "Leap up and smash the blade down like a guitar. Two echoes smash after you.", "remix_last_encore", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.49f, 0.46f, 0.2f, 0.08f, 0f, 2.6f);
                    m.travelSeconds = 0.4f;
                    m.leapVelocity = 12f;
                    HitWindow smash = StartingMoves.Hit(0.49f, 0.1f, 1.1f, 0.9f, 3.2f, 2.2f, 18f, 24f, 5f, 0.13f);
                    smash.heavy = true;
                    m.hits = new List<HitWindow>
                    {
                        smash, StartingMoves.Hit(0.68f, 0.08f, 1.8f, 0.9f, 3f, 2f, 7f, 8f, 1f, 0.05f), StartingMoves.Hit(0.87f, 0.08f, 2.5f, 0.9f, 3f, 2f, 7f, 8f, 3f, 0.06f)
                    };
                    return true;
                // Bass Peacock: a set built upside down. The build-up is the longest move there is, the drop the shortest.
                case MoveIds.BassDropRemix:
                    StartingMoves.Describe(m, "Bass Drop Remix", "The build-up. A drum roll of eight cuts, each one quicker than the last.", "remix_bass_drop", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.12f, 0.82f, 0.16f, 0.14f, 0.6f, 2.5f);
                    m.hits = new List<HitWindow>();
                    float[] roll = { 0.12f, 0.28f, 0.42f, 0.54f, 0.64f, 0.73f, 0.81f, 0.88f };
                    for (int i = 0; i < roll.Length; i++)
                        m.hits.Add(StartingMoves.Hit(roll[i], 0.05f, 1.1f, 0.95f, 2.4f, 1.6f, i == 7 ? 6f : 3f, i == 7 ? 6f : 2f, i == 7 ? 2f : 0f, i == 7 ? 0.05f : 0.015f));
                    return true;
                case MoveIds.SubwooferSwingRemix:
                    StartingMoves.Describe(m, "Subwoofer Swing Remix", "Uppercut into the sky, then dive straight back down with the blade.", "remix_subwoofer_swing", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.14f, 0.4f, 0.12f, 0.1f, 0.6f, 1f);
                    m.leapVelocity = 17f;
                    m.travelSeconds = 0.3f;
                    m.diveTime = 0.36f;
                    m.diveSpeed = 34f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.1f, 0.9f, 0.9f, 2.2f, 3f, 9f, 8f, 1f, 0.05f),
                        StartingMoves.Hit(0.46f, 0.08f, 0.5f, 0.7f, 3f, 2f, 13f, 12f, 2f, 0.06f)
                    };
                    return true;
                case MoveIds.WubWubWaltzRemix:
                    StartingMoves.Describe(m, "Wub Wub Waltz Remix", "Waltz on thin air. Every turn sends a bass wave flying far ahead.", "remix_wub_wub_waltz", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.2f, 0.6f, 0.15f, 0.14f, 0.7f, -0.6f);
                    m.leapVelocity = 10f;
                    m.fallGravity = 0.04f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.2f, 0.1f, 4.4f, 0.4f, 8.2f, 3.2f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.44f, 0.1f, 4.4f, 0.4f, 8.2f, 3.2f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.7f, 0.1f, 4.4f, 0.4f, 8.2f, 3.2f, 8f, 7f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.ResonanceSpinRemix:
                    StartingMoves.Describe(m, "Resonance Spin Remix", "Fly flat like a spinning record, right through the boss and back again.", "remix_resonance_spin", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.08f, 0.67f, 0.1f, 0.1f, 0.6f, 6f);
                    m.flies = m.returns = true;
                    m.hits = new List<HitWindow>();
                    float[] turns = { 0.08f, 0.22f, 0.36f, 0.52f, 0.66f };
                    foreach (float at in turns) m.hits.Add(StartingMoves.Hit(at, 0.09f, 0f, 0.8f, 3.6f, 2f, 5f, 4f, 0f, 0.02f));
                    return true;
                case MoveIds.EarthshakerRemix:
                    StartingMoves.Describe(m, "Earthshaker Remix", "The drop. One stomp, and the whole floor jumps. Your quickest finisher.", "remix_earthshaker", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.08f, 0.12f, 0.16f, 0.06f, 0f, 0f);
                    m.diveSpeed = 34f;   // from the air he comes straight down
                    HitWindow drop = StartingMoves.Hit(0.08f, 0.1f, 0f, 0.9f, 9f, 2.6f, 28f, 28f, 7f, 0.14f);
                    drop.heavy = true;
                    m.hits = new List<HitWindow> { drop };
                    return true;
                // MC Bamboo: reach, a built-in dodge, a vault, an improvised solo and three booms. Less damage, more stagger.
                case MoveIds.MicCheckRemix:
                    StartingMoves.Describe(m, "Mic Check Remix", "Swing the sword on its cord like a microphone. It flies out, snaps back and pulls you in.", "remix_mic_check", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.14f, 0.32f, 0.14f, 0.12f, 0.6f, 2.5f);
                    m.travelFrom = 0.32f;
                    m.travelSeconds = 0.14f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.1f, 3.3f, 0.9f, 5.8f, 1.2f, 6f, 9f, 1f, 0.04f),
                        StartingMoves.Hit(0.32f, 0.1f, 3.3f, 0.9f, 5.8f, 1.2f, 6f, 9f, 0f, 0.05f)
                    };
                    return true;
                case MoveIds.FlowStateRemix:
                    StartingMoves.Describe(m, "Flow State Remix", "Lean back under anything they throw. Nothing touches you. Then answer.", "remix_flow_state", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.28f, 0.2f, 0.08f, 0.08f, 0.55f, 1.2f);
                    m.evadeTo = 0.26f;
                    m.travelFrom = 0.24f;
                    m.travelSeconds = 0.16f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.28f, 0.08f, 1.1f, 0.95f, 2.4f, 1.8f, 10f, 14f, 2f, 0.06f),
                        StartingMoves.Hit(0.42f, 0.06f, 0.6f, 0.95f, 3f, 1.8f, 7f, 8f, 2f, 0.04f)
                    };
                    return true;
                case MoveIds.BarBreakerRemix:
                    StartingMoves.Describe(m, "Bar Breaker Remix", "Pole-vault right over the boss, turn in the air and crack them from behind.", "remix_bar_breaker", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.48f, 0.12f, 0.18f, 0.14f, 0.6f, 4.6f);
                    m.travelSeconds = 0.4f;
                    m.leapVelocity = 15f;
                    m.vaults = true;
                    m.turnTime = 0.42f;
                    m.diveTime = 0.4f;
                    m.diveSpeed = 24f;
                    HitWindow crack = StartingMoves.Hit(0.48f, 0.12f, 0.9f, 1f, 3.6f, 2.6f, 17f, 28f, 4f, 0.1f);
                    m.hits = new List<HitWindow> { crack };
                    return true;
                case MoveIds.FreestyleRemix:
                    StartingMoves.Describe(m, "Freestyle Remix", "Make it up as you go: windmill, toprock or airflare. Never the same one twice.", "remix_freestyle", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.1f, 0.66f, 0.1f, 0.1f, 0.6f, 1.8f);
                    m.routines = new List<string>(MoveIds.Routines);
                    m.hits = new List<HitWindow>();
                    float[] mill = { 0.1f, 0.24f, 0.38f, 0.52f, 0.68f };
                    for (int i = 0; i < mill.Length; i++)
                        m.hits.Add(StartingMoves.Hit(mill[i], 0.07f, 0f, 0.7f, 3.8f, 1.5f, i == 4 ? 8f : 5f, i == 4 ? 8f : 4f, i == 4 ? 3f : 0f, i == 4 ? 0.06f : 0.02f));
                    return true;
                case MoveIds.FreestyleToprock:
                    StartingMoves.Describe(m, "Freestyle Remix", "Toprock: strut in with three big swings.", "remix_freestyle_2", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.14f, 0.62f, 0.1f, 0.1f, 0.6f, 2.6f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.08f, 0.9f, 1f, 3.2f, 2f, 8f, 7f, 1f, 0.04f),
                        StartingMoves.Hit(0.4f, 0.08f, 0f, 1f, 5f, 2f, 8f, 7f, 1f, 0.04f),   // all the way round, his back included
                        StartingMoves.Hit(0.66f, 0.09f, 1f, 1f, 3.6f, 2.2f, 12f, 10f, 3f, 0.07f)
                    };
                    return true;
                case MoveIds.FreestyleAirflare:
                    StartingMoves.Describe(m, "Freestyle Remix", "Airflare: spring off one hand, flip twice, land in a freeze.", "remix_freestyle_3", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.12f, 0.66f, 0.08f, 0.08f, 0.6f, 1.2f);
                    m.leapVelocity = 14f;
                    m.fallGravity = 0.75f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.12f, 0.08f, 0.3f, 1f, 3.2f, 2.8f, 6f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.32f, 0.08f, 0.3f, 0.4f, 3.2f, 3.4f, 6f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.5f, 0.08f, 0.3f, 0.5f, 3.2f, 3.2f, 6f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.7f, 0.08f, 0f, 0.8f, 3.8f, 1.8f, 10f, 9f, 3f, 0.06f)
                    };
                    return true;
                case MoveIds.FinalVerseRemix:
                    StartingMoves.Describe(m, "Final Verse Remix", "Hold the sword out. Let go. Three booms roll outward, each wider than the last.", "remix_final_verse", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.42f, 0.44f, 0.14f, 0.06f, 0f, 0f);
                    m.diveSpeed = 34f;
                    HitWindow boom = StartingMoves.Hit(0.42f, 0.09f, 0f, 1f, 3.6f, 2.4f, 16f, 22f, 2f, 0.1f);
                    boom.heavy = true;
                    m.hits = new List<HitWindow>
                    {
                        boom, StartingMoves.Hit(0.58f, 0.09f, 0f, 1f, 6.4f, 2.4f, 9f, 12f, 2f, 0.05f), StartingMoves.Hit(0.76f, 0.1f, 0f, 1f, 9.6f, 2.4f, 8f, 10f, 6f, 0.07f)
                    };
                    return true;
                // Punk Rat: the fastest set. Short, dirty, many small hits.
                case MoveIds.CheapShotRemix:
                    StartingMoves.Describe(m, "Cheap Shot Remix", "Kick dirt in their face, then stab from behind your back. No bow, no warning.", "remix_cheap_shot", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.06f, 0.18f, 0.1f, 0.08f, 0.5f, 1.6f);
                    m.travelFrom = 0.1f;
                    m.travelSeconds = 0.1f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.06f, 0.06f, 1.2f, 0.6f, 2.2f, 1.2f, 3f, 5f, 0f, 0.02f),
                        StartingMoves.Hit(0.18f, 0.06f, 1.4f, 0.7f, 2.8f, 0.9f, 7f, 7f, 1f, 0.05f)
                    };
                    return true;
                case MoveIds.GnawRemix:
                    StartingMoves.Describe(m, "Gnaw Remix", "Sword between your teeth, down on all fours, and thrash. Six cuts before they blink.", "remix_gnaw", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.08f, 0.33f, 0.09f, 0.08f, 0.5f, 1.6f);
                    m.hits = new List<HitWindow>();
                    for (int i = 0; i < 6; i++)
                        m.hits.Add(StartingMoves.Hit(0.08f + i * 0.055f, 0.045f, 0.9f, 0.6f, 2.6f, 1.3f, i == 5 ? 5f : 2.5f, i == 5 ? 5f : 2f, i == 5 ? 2f : 0f, i == 5 ? 0.04f : 0.01f));
                    return true;
                case MoveIds.DumpsterDiveRemix:
                    StartingMoves.Describe(m, "Dumpster Dive Remix", "Throw yourself through the air in a wild flat spin and crash down in a shower of scrap.", "remix_dumpster_dive", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.12f, 0.5f, 0.1f, 0.1f, 0.6f, 4f);
                    m.travelSeconds = 0.5f;
                    m.leapVelocity = 7f;   // the clip lifts him as well
                    m.diveTime = 0.44f;
                    m.diveSpeed = 26f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.12f, 0.07f, 0f, 1f, 3.8f, 2.4f, 4f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.24f, 0.07f, 0f, 0.9f, 3.8f, 2.6f, 4f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.36f, 0.07f, 0f, 0.8f, 3.8f, 2.6f, 4f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.54f, 0.08f, 0.3f, 0.8f, 4f, 2f, 10f, 11f, 2f, 0.07f)
                    };
                    return true;
                case MoveIds.StreetRiotRemix:
                    StartingMoves.Describe(m, "Street Riot Remix", "Dash right through them, back through again, spin until dizzy and finish with a headbutt.", "remix_street_riot", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.1f, 0.72f, 0.1f, 0.1f, 0.6f, 5.2f);
                    m.flies = m.returns = m.darts = true;
                    m.travelSeconds = 0.4f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.1f, 0.08f, 0.6f, 0.8f, 3.6f, 1.6f, 7f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.3f, 0.08f, 0.6f, 0.8f, 3.6f, 1.6f, 7f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.5f, 0.1f, 0f, 0.8f, 3.6f, 1.8f, 6f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.72f, 0.1f, 1.1f, 0.9f, 2.8f, 1.8f, 12f, 16f, 5f, 0.09f)
                    };
                    return true;
                case MoveIds.AnarchyRemix:
                    StartingMoves.Describe(m, "Anarchy Remix", "Stick a lit cracker on your hat, throw it, cover your ears. The hat comes back. Most of it.", "remix_anarchy", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.18f, 0.56f, 0.26f, 0.1f, 0f, -1.2f);
                    m.travelFrom = 0.2f;
                    m.travelSeconds = 0.2f;
                    HitWindow bang = StartingMoves.Hit(0.6f, 0.12f, 3.5f, 1.6f, 7f, 4f, 27f, 24f, 8f, 0.13f);
                    bang.heavy = true;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.18f, 0.1f, 1.8f, 1f, 3.2f, 1f, 4f, 3f, 0f, 0.02f), bang };
                    return true;
                // Emo Owl: few blows, big ones, and the best of them land when he has already turned away.
                case MoveIds.SilentWingRemix:
                    StartingMoves.Describe(m, "Silent Wing Remix", "Glide right past them without a sound. Click. Only then does the cut open.", "remix_silent_wing", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.4f, 0.1f, 0.12f, 0.1f, 0.5f, 3.5f);
                    m.flies = m.darts = true;   // through the boss, then he stands
                    m.travelSeconds = 0.24f;
                    m.turnTime = 0.48f;
                    HitWindow past = StartingMoves.Hit(0.4f, 0.1f, -1.75f, 0.9f, 4.6f, 1.6f, 13f, 10f, 2f, 0.07f);
                    past.madeAt = 0.24f;
                    m.hits = new List<HitWindow> { past };
                    return true;
                case MoveIds.FallingFeatherRemix:
                    StartingMoves.Describe(m, "Falling Feather Remix", "Rise, spread your arms and hang there. Then fall like a feather with a point.", "remix_falling_feather", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.54f, 0.1f, 0.14f, 0.1f, 0.6f, 2.4f);
                    m.leapVelocity = 18f;   // three units up in 0.36 s
                    m.fallGravity = 0.05f;
                    m.travelFrom = 0.42f;
                    m.travelSeconds = 0.14f;
                    m.diveTime = 0.42f;
                    m.diveSpeed = 20f;      // still off the ground when the stab lands
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.54f, 0.1f, 0.9f, 0.5f, 2.8f, 2.8f, 18f, 14f, 3f, 0.08f) };
                    return true;
                case MoveIds.MoonlitLamentRemix:
                    StartingMoves.Describe(m, "Moonlit Lament Remix", "A slow turn in the air, coat out. Three rings open around you, each wider than the last.", "remix_moonlit_lament", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.2f, 0.58f, 0.12f, 0.1f, 0.6f, 1f);
                    m.leapVelocity = 9f;
                    m.fallGravity = 0.04f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.2f, 0.1f, 0f, 0.5f, 3.4f, 2.2f, 5f, 4f, 0f, 0.03f),
                        StartingMoves.Hit(0.44f, 0.1f, 0f, 0.5f, 5f, 2.2f, 7f, 6f, 1f, 0.04f),
                        StartingMoves.Hit(0.68f, 0.1f, 0f, 0.5f, 6.8f, 2.4f, 11f, 9f, 3f, 0.07f)
                    };
                    return true;
                case MoveIds.MidnightWaltzRemix:
                    StartingMoves.Describe(m, "Midnight Waltz Remix", "Dance on the air with a partner made of feathers. Lead gently. Then let go.", "remix_midnight_waltz", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.16f, 1.1f, 0.04f, 0.04f, 0.6f, 1.6f);
                    m.leapVelocity = 10f;
                    m.fallGravity = 0.015f;
                    m.drift = 3.5f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.16f, 0.08f, 0f, 0.6f, 3.6f, 2.4f, 7f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.5f, 0.08f, 0f, 0.6f, 3.6f, 2.4f, 8f, 6f, 0f, 0.04f),
                        StartingMoves.Hit(0.92f, 0.08f, 0f, 0.6f, 3.6f, 2.4f, 9f, 7f, 0f, 0.05f),
                        StartingMoves.Hit(1.18f, 0.08f, 0f, 0.6f, 3.8f, 2.6f, 12f, 10f, 4f, 0.08f)
                    };
                    return true;
                case MoveIds.FinalGoodbyeRemix:
                    StartingMoves.Describe(m, "Final Goodbye Remix", "Two crossing cuts. Turn your back, walk away, sheathe. The feathers finish it.", "remix_final_goodbye", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.14f, 0.76f, 0.15f, 0.08f, 0f, -1.4f);
                    m.travelFrom = 0.34f;   // he walks off while the cross still hangs there
                    m.travelSeconds = 0.4f;
                    HitWindow goodbye = StartingMoves.Hit(0.8f, 0.1f, 1.4f, 1.1f, 5.6f, 3.2f, 27f, 24f, 7f, 0.14f);
                    goodbye.madeAt = 0.26f;
                    goodbye.heavy = true;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.14f, 0.08f, 1.2f, 1f, 3f, 2f, 7f, 6f, 0f, 0.04f), StartingMoves.Hit(0.26f, 0.08f, 1.2f, 1f, 3f, 2f, 7f, 6f, 0f, 0.04f), goodbye
                    };
                    return true;
                // Electro Pop Flamingo: kicks and quick steps. Many light hits, and never where he was.
                case MoveIds.SpotlightStepRemix:
                    StartingMoves.Describe(m, "Spotlight Step Remix", "Half a turn and a long side kick, sword and leg in one line.", "remix_spotlight_step", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.16f, 0.08f, 0.18f, 0.1f, 0.5f, 1.8f);
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.16f, 0.08f, 1.3f, 0.95f, 2.8f, 1.2f, 9f, 6f, 2f, 0.05f) };
                    return true;
                case MoveIds.FlashDanceRemix:
                    StartingMoves.Describe(m, "Flash Dance Remix", "Four kicks on ribbons of light: left, left, right, and one with the tail.", "remix_flash_dance", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.1f, 0.52f, 0.08f, 0.08f, 0.5f, 2f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.1f, 0.06f, 1.1f, 0.9f, 2.6f, 1.6f, 4f, 3f, 0f, 0.02f),
                        StartingMoves.Hit(0.22f, 0.06f, 1.1f, 0.9f, 2.6f, 1.6f, 4f, 3f, 0f, 0.02f),
                        StartingMoves.Hit(0.36f, 0.06f, 1.1f, 0.9f, 2.6f, 1.6f, 4f, 3f, 0f, 0.03f),
                        StartingMoves.Hit(0.56f, 0.06f, 1f, 0.9f, 3.2f, 1.8f, 6f, 5f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.GlitterBurstRemix:
                    StartingMoves.Describe(m, "Glitter Burst Remix", "A pirouette on one toe. A ring of light, then glitter goes off all around.", "remix_glitter_burst", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.18f, 0.38f, 0.16f, 0.12f, 0.55f, 0.6f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.18f, 0.08f, 0f, 0.95f, 3.2f, 1.9f, 6f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.46f, 0.1f, 0f, 1f, 5.6f, 2.8f, 13f, 10f, 3f, 0.07f)
                    };
                    return true;
                case MoveIds.StarSpinRemix:
                    StartingMoves.Describe(m, "Star Spin Remix", "Spin on your back, then up into the air like a star. Steer it where you want it.", "remix_star_spin", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.12f, 0.85f, 0.18f, 0.14f, 0.6f, 2f);
                    m.leapVelocity = 10f;
                    m.fallGravity = 0.03f;
                    m.drift = 5f;
                    m.hits = new List<HitWindow>();
                    for (int i = 0; i < 6; i++)
                        m.hits.Add(StartingMoves.Hit(0.12f + i * 0.15f, 0.07f, 0f, 0.6f, 3.6f, 2.2f, i == 5 ? 7f : 5f, i == 5 ? 7f : 4f, i == 5 ? 3f : 0f, i == 5 ? 0.06f : 0.02f));
                    return true;
                case MoveIds.SupernovaFinaleRemix:
                    StartingMoves.Describe(m, "Supernova Finale Remix", "Leap out of the spotlight, hold the pose at the top, land on one knee. Everything goes off.", "remix_supernova_finale", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.72f, 0.24f, 0.14f, 0.06f, 0f, 1.4f);
                    m.travelSeconds = 0.4f;
                    m.leapVelocity = 20f;   // four units up in 0.4 s
                    m.leapsInAir = true;
                    m.fallGravity = 0.03f;
                    m.diveTime = 0.56f;
                    m.diveSpeed = 34f;
                    HitWindow nova = StartingMoves.Hit(0.72f, 0.1f, 0f, 1.2f, 6.2f, 3.4f, 25f, 24f, 6f, 0.14f);
                    nova.heavy = true;
                    m.hits = new List<HitWindow> { nova, StartingMoves.Hit(0.84f, 0.1f, 0f, 1.2f, 7.4f, 3f, 9f, 8f, 2f, 0.05f) };
                    return true;
                // ---------- Mainstream Mantis: he stands as still as a leaf, then he is too fast to see ----------
                case MoveIds.SignHereRemix:
                    StartingMoves.Describe(m, "Sign Here Remix", "Stand still, then sign. The point of the sword is the pen.", "remix_sign_here", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.16f, 0.08f, 0.18f, 0.12f, 0.5f, 1f);
                    m.travelFrom = 0.1f;
                    m.travelSeconds = 0.08f;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.16f, 0.08f, 1.6f, 1.1f, 3.4f, 1f, 9f, 5f, 2f, 0.05f) };
                    return true;
                case MoveIds.FinePrintRemix:
                    StartingMoves.Describe(m, "Fine Print Remix", "Three cuts in a tenth of a second. Nobody reads that fast.", "remix_fine_print", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.25f, 0.151f, 0.235f, 0.17f, 0.5f, 1.2f);
                    m.travelFrom = 0.18f;
                    m.travelSeconds = 0.1f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.25f, 0.04f, 1.2f, 1.2f, 2.6f, 2.2f, 5f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.295f, 0.04f, 1.2f, 1.1f, 2.6f, 2.2f, 5f, 4f, 0f, 0.02f),
                        StartingMoves.Hit(0.341f, 0.06f, 1.2f, 1.1f, 2.8f, 2.2f, 7f, 5f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.LeafSwayRemix:
                    StartingMoves.Describe(m, "Leaf Sway Remix", "Sway like a leaf in the wind, then one long cut from the floor to the ceiling.", "remix_leaf_sway", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.46f, 0.1f, 0.16f, 0.12f, 0.55f, 1.4f);
                    m.travelFrom = 0.36f;
                    m.travelSeconds = 0.14f;
                    m.hits = new List<HitWindow> { StartingMoves.Hit(0.46f, 0.1f, 1.1f, 1.6f, 2.6f, 3.4f, 21f, 12f, 3f, 0.08f) };
                    return true;
                case MoveIds.SwarmRemix:
                    StartingMoves.Describe(m, "Swarm Remix", "Eleven cuts in the air, on every side at once. Steer it where you want it.", "remix_swarm", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.116f, 0.768f, 0.093f, 0.08f, 0.6f, 1.6f);
                    m.leapVelocity = 8f;
                    m.fallGravity = 0.03f;
                    m.drift = 5f;
                    m.hits = new List<HitWindow>();
                    for (int i = 0; i < 10; i++) m.hits.Add(StartingMoves.Hit(0.116f + i * 0.0698f, 0.05f, 0f, 1.3f, 4f, 2.8f, 2f, 1.5f, 0f, 0.01f));
                    m.hits.Add(StartingMoves.Hit(0.814f, 0.07f, 0.4f, 0.9f, 4.4f, 2.6f, 7f, 6f, 3f, 0.06f));
                    return true;
                case MoveIds.FinalCutRemix:
                    StartingMoves.Describe(m, "Final Cut Remix", "Pray, wait, then three cuts that cross in one point. There will be no director's cut.", "remix_final_cut", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.711f, 0.205f, 0.189f, 0.06f, 0f, 1.8f);
                    m.travelFrom = 0.62f;
                    m.travelSeconds = 0.12f;
                    HitWindow last = StartingMoves.Hit(0.816f, 0.1f, 1.4f, 1.3f, 3.8f, 2.8f, 16f, 14f, 6f, 0.14f);
                    last.heavy = true;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.711f, 0.045f, 1.4f, 1.3f, 3.6f, 2.6f, 9f, 5f, 0f, 0.03f),
                        StartingMoves.Hit(0.763f, 0.045f, 1.4f, 1.3f, 3.6f, 2.6f, 9f, 5f, 0f, 0.03f),
                        last
                    };
                    return true;

                // ---------- Funky's true style: his own five moves with one more beat ----------
                case MoveIds.TrueQuickDraw:
                    StartingMoves.Describe(m, "True Quick Draw", "The fast slash, and one more on the way back.", "quick_draw", ComboSlot.Opener);
                    StartingMoves.Time(m, 0.07f, 0.19f, 0.06f, 0.06f, 0.5f, 0.5f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.07f, 0.08f, 1f, 0.85f, 1.9f, 1.1f, 8f, 5f, 2f, 0.04f),
                        StartingMoves.Hit(0.22f, 0.04f, 1.1f, 0.85f, 2.2f, 1.3f, 5f, 3f, 1f, 0.03f)
                    };
                    return true;
                case MoveIds.TrueRake:
                    StartingMoves.Describe(m, "True Rake", "Two angled cuts, then both of them at once.", "rake", ComboSlot.Groove);
                    StartingMoves.Time(m, 0.09f, 0.32f, 0.066f, 0.06f, 0.5f, 0.7f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.09f, 0.06f, 1f, 1f, 1.9f, 1.3f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.23f, 0.06f, 1.1f, 0.8f, 2f, 1.3f, 6f, 5f, 1f, 0.03f),
                        StartingMoves.Hit(0.36f, 0.05f, 1.2f, 0.9f, 2.5f, 1.8f, 7f, 5f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.TrueBananaBoogie:
                    StartingMoves.Describe(m, "True Banana Boogie", "The leaping overhead slash. The landing hits too.", "banana_boogie", ComboSlot.Chorus);
                    StartingMoves.Time(m, 0.2f, 0.24f, 0.16f, 0.14f, 0.55f, 1.4f);
                    m.leapVelocity = 8f;
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.2f, 0.14f, 0.95f, 0.8f, 1.9f, 2.1f, 14f, 10f, 2f, 0.06f),
                        StartingMoves.Hit(0.37f, 0.07f, 0.4f, 0.6f, 4.6f, 1.4f, 7f, 5f, 2f, 0.05f)
                    };
                    return true;
                case MoveIds.TrueCyclone:
                    StartingMoves.Describe(m, "True Funky Cyclone", "The spinning slash, and a last wide ring as he opens up.", "cyclone", ComboSlot.Solo);
                    StartingMoves.Time(m, 0.12f, 0.46f, 0.14f, 0.13f, 0.6f, 0.9f);
                    m.hits = new List<HitWindow>
                    {
                        StartingMoves.Hit(0.12f, 0.06f, 0f, 0.85f, 3.4f, 1.3f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.26f, 0.06f, 0f, 0.85f, 3.4f, 1.3f, 5f, 4f, 1f, 0.03f),
                        StartingMoves.Hit(0.4f, 0.08f, 0f, 0.85f, 3.6f, 1.3f, 7f, 6f, 1f, 0.04f),
                        StartingMoves.Hit(0.52f, 0.06f, 0f, 0.9f, 5.6f, 1.8f, 8f, 6f, 3f, 0.06f)
                    };
                    return true;
                case MoveIds.TrueExecution:
                    StartingMoves.Describe(m, "True Execution", "The iaijutsu finisher. A moment later the cut blooms.", "execution", ComboSlot.Closer);
                    StartingMoves.Time(m, 0.42f, 0.26f, 0.261f, 0.1f, 0f, 1.6f);
                    HitWindow finisher = StartingMoves.Hit(0.42f, 0.08f, 1.5f, 0.85f, 3.2f, 1.4f, 26f, 25f, 2f, 0.12f);
                    finisher.heavy = true;
                    m.hits = new List<HitWindow> { finisher, StartingMoves.Hit(0.6f, 0.08f, 1.8f, 1f, 4.4f, 3f, 10f, 8f, 6f, 0.06f) };
                    return true;
                default: return false;
            }
        }
    }
}

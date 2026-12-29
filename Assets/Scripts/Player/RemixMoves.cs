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
                default: return false;
            }
        }
    }
}

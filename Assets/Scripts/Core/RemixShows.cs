using System;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// What Funky does in the arena between the pictures of a Remix Attack and its blow. One show per attack, each with its own path,
    /// rhythm and finisher (Docs/Production/24-remix-performances.md). Timings are provisional.
    /// </summary>
    public static class RemixShows
    {
        // In front of fighters and hazards, behind Funky (RemixStage.FunkyOrder).
        private const int Back = 7, Blast = 22, Front = 26, Top = 32;
        private static RemixShow[] all;

        public static RemixShow[] All => all ??= new[] { Goat(), Hawk(), Crow(), Dub(), Rap(), Punk(), Owl(), Pop(), Mantis(), Funky() };
        public static RemixShow Find(string id) => Array.Find(All, s => s.Id == id);

        private static ShowSpot H(float x = 0f, float y = 0f) => ShowSpot.Home(x, y);
        private static ShowSpot F(float x, float y = 0f) => ShowSpot.Floor(x, y);
        private static ShowSpot B(float x, float y) => ShowSpot.Boss(x, y);
        private static Vector2 V(float x, float y) => new Vector2(x, y);

        /// <summary>A wall of amps, a knee slide, up over his head, the hammer, and one chord that sets everything on fire. Heavy.</summary>
        private static RemixShow Goat()
        {
            var s = new RemixShow(RemixAttacks.HellOfASolo, 2.5f, 3.15f, 1.75f, Palette.Ember, Palette.Lava, new Color32(0x2A, 0x06, 0x04, 255));
            s.Dim(0f, 0.8f).Cam(0f, 0.3f, H(-0.6f, 1.6f), 1.3f, 2f).Move(0f, 0.5f, "remix_apocalypse", 0f, 0.32f, H(), look: ShowLook.Boss).Say(0.08f, "goat.amps");
            for (int i = 0; i < 6; i++)
                s.Fx(0.08f + i * 0.07f, Vfx.ShowAmp, H(-1.5f - i % 3 * 1.8f, i / 3 * 2.25f), Back, seconds: 3f - i * 0.07f).Fx(0.08f + i * 0.07f, Vfx.DustSlam, H(-1.5f - i % 3 * 1.8f), Back + 1).Shake(0.08f + i * 0.07f, 0.22f);
            s.Say(0.55f, "goat.slide").Cam(0.52f, 0.25f, B(-0.6f, -0.2f), 1.15f, -3f).Streaks(0.55f, 0.3f).Move(0.55f, 0.32f, "remix_horn_rush", 0.2f, 0.75f, F(-1.5f), ShowEase.Settle, ghosts: true)
                .Hit(0.84f, 0.03f, -0.4f).Fx(0.84f, Vfx.HitMetal, B(-0.4f, -0.2f), Front, bright: true).Shake(0.84f, 0.35f);
            s.Say(0.98f, "goat.uppercut").Move(0.95f, 0.38f, "remix_iron_cleave", 0.25f, 0.8f, B(-0.7f, 3f), ShowEase.Settle, ghosts: true).Fx(1.02f, Vfx.RemixIronCleave, B(-0.8f, -0.4f), Front, 2f)
                .Hit(1.08f, 0.04f, 0.2f, 0.5f).Fx(1.08f, Vfx.HitMetal, B(0.1f, 0.4f), Front, bright: true).Shake(1.08f, 0.4f);
            // Held a beat too long.
            s.Say(1.36f, "goat.hang").Cam(1.33f, 0.25f, B(-0.4f, 2.6f), 1.5f, 6f).Dim(1.33f, 0.9f).Move(1.34f, 0.4f, "remix_forge_hammer", 0.1f, 0.3f, B(-0.7f, 3.15f));
            s.Say(1.76f, "goat.hammer").Move(1.75f, 0.13f, "remix_forge_hammer", 0.35f, 0.55f, F(-1.2f), ShowEase.Rush, ghosts: true).Cam(1.76f, 0.1f, F(-0.5f, 2.4f), 1.1f, -2f)
                .Hit(1.88f, 0.06f).Fx(1.88f, Vfx.RemixForgeShock, F(0f), Front, 2f, bright: true).Fx(1.88f, Vfx.DustSlam, F(-1f), Front, 2f).Shake(1.88f, 0.75f);
            s.Move(2f, 0.3f, "remix_apocalypse", 0.1f, 0.3f, H(), ShowEase.Smooth, 1.6f, true, turns: -1f).Cam(2.05f, 0.3f, H(1.5f, 1.8f), 1.05f).Say(2.3f, "goat.chord").Move(2.32f, 0.18f, "remix_apocalypse", 0.36f, 0.5f, H());
            s.Dim(2.5f, 0.55f).Cam(2.5f, 0.12f, B(-0.8f, 1f), 0.88f, 3f).Move(2.5f, 0.6f, "remix_apocalypse", 0.55f, 0.8f, H()).Fx(2.5f, Vfx.RemixStrum, H(0.4f, 1f), Front, 2f)
                .Fx(2.5f, Vfx.RemixEruption, F(0f), Blast, 3f, bright: true).Fx(2.58f, Vfx.RemixEruption, F(-4.5f), Blast - 1, 2f).Fx(2.64f, Vfx.RemixEruption, F(4.5f), Blast - 1, 2f).Shake(2.5f, 1f).Shake(2.75f, 0.5f);
            return s.Done();
        }

        /// <summary>Drives through him three times without a scratch on him; the cuts hang in the air and all arrive together. Sideways, fast, then still.</summary>
        private static RemixShow Hawk()
        {
            var s = new RemixShow(RemixAttacks.MidnightConvertible, 2.35f, 2.95f, 1.55f, Palette.NeonCyan, Palette.NeonPink, new Color32(0x10, 0x04, 0x2A, 255));
            s.Dim(0f, 0.82f).Cam(0f, 0.2f, H(0f, 1f), 1.25f).Move(0f, 0.2f, "phase_shift", 0f, 0.6f, H()).Fx(0.16f, Vfx.PhaseOut, H(), Front).Say(0.05f, "hawk.engine");
            s.Move(0.2f, 0.14f, "remix_final_transmission", 0.85f, 0.95f, F(-20f, 0.55f), hidden: true).Cam(0.22f, 0.15f, B(0f, 1f), 0.95f);
            Drive(s, 0.36f, 0.42f, F(-20f, 0.55f), F(20f, 0.55f), 0f, 0.03f);
            Drive(s, 0.84f, 0.36f, B(20f, 0.4f), B(-20f, 0.4f), 0f, 0.04f);
            Drive(s, 1.24f, 0.32f, F(-20f, 0.2f), B(20f, 4.5f), 16f, 0.05f);
            // The car is gone. He stands with his back to him and puts the sword away.
            s.Move(1.62f, 0.02f, "execution", 0.7f, 0.7f, H(), look: ShowLook.Away, from: H()).Fx(1.6f, Vfx.PhaseIn, H(), Front).Dim(1.62f, 0.92f).Cam(1.62f, 0.35f, H(1.2f, 1.5f), 1.2f, 3f).Say(1.66f, "hawk.sheath")
                .Move(1.66f, 0.62f, "execution", 0.72f, 0.95f, H(), look: ShowLook.Away);
            s.Say(2.27f, "hawk.click").Fx(2.27f, Vfx.TelGlint, H(0.4f, 1.1f), Top).Move(2.35f, 0.5f, "execution", 0.95f, 1f, H(), look: ShowLook.Away);
            s.Dim(2.35f, 0.6f).Cam(2.35f, 0.08f, B(-0.5f, 1f), 0.85f, -2f).Fx(2.35f, Vfx.NeonBlast, F(0f), Blast, 2f, bright: true).Fx(2.42f, Vfx.NeonBlast, F(-6f), Blast - 1, 1f).Fx(2.42f, Vfx.NeonBlast, F(6f), Blast - 1, 1f)
                .Line(2.35f, 0.4f, F(-20f, 1.4f), F(20f, 1.4f), 0.5f).Line(2.4f, 0.4f, B(20f, 0.8f), B(-20f, 0.8f), 0.5f).Line(2.45f, 0.4f, F(-14f, -3f), B(14f, 5.5f), 0.5f).Shake(2.35f, 0.9f).Shake(2.45f, 0.6f);
            return s.Done();
        }

        private static void Drive(RemixShow s, float at, float seconds, ShowSpot from, ShowSpot to, float slope, float share)
        {
            bool back = from.Shift.x > to.Shift.x;
            s.Say(at, "hawk.pass").Streaks(at, seconds, slope).Move(at, seconds, "remix_final_transmission", 0.55f, 0.8f, to, ShowEase.Even, ghosts: true, look: ShowLook.Travel, from: from)
                .Fx(at, Vfx.ShowCar, H(0f, -0.62f), Front - 4, angle: slope, seconds: seconds, onFunky: true)
                .Line(at + seconds * 0.5f, 2.35f - at - seconds * 0.5f, back ? B(9f, 0.8f) : from.Anchor == to.Anchor ? F(-9f, 1.4f) : F(-6f, 0f), back ? B(-9f, 0.8f) : from.Anchor == to.Anchor ? F(9f, 1.4f) : B(6f, 3f), 0.09f)
                .Hit(at + seconds * 0.5f, share, back ? 0.5f : -0.3f).Fx(at + seconds * 0.5f, Vfx.HitNeon, B(0f, 0f), Front).Shake(at + seconds * 0.5f, 0.35f);
        }

        /// <summary>Alone under one bulb. Three soft notes, a look up, and then everything he had been holding back. Quiet, then raw.</summary>
        private static RemixShow Crow()
        {
            var s = new RemixShow(RemixAttacks.Unplugged, 2.65f, 3.3f, 1.8f, Palette.Rust, Palette.Bone, new Color32(0x12, 0x0C, 0x08, 255));
            s.Dim(0f, 0.93f, 0.25f).Cam(0f, 0.4f, H(0f, 1.3f), 1.7f).Fx(0.05f, Vfx.ShowBulb, H(), Back, seconds: 1.45f).Move(0f, 0.3f, "remix_last_encore", 0.7f, 0.8f, H()).Say(0.05f, "crow.bulb");
            for (int i = 0; i < 3; i++)
                s.Move(0.3f + i * 0.33f, 0.3f, "remix_broken_chord", 0.02f + i * 0.03f, 0.08f + i * 0.03f, H()).Say(0.32f + i * 0.33f, "crow.pluck" + (i + 1)).Fx(0.32f + i * 0.33f, Vfx.FeedbackRing, H(0.4f, 0.8f), Front)
                    .Hit(0.4f + i * 0.33f, 0.01f, 0f, 0.3f * i).Fx(0.4f + i * 0.33f, Vfx.EchoPuff, B(0f, 0.3f * i), Front);
            s.Cam(1.05f, 0.4f, H(0f, 1.2f), 2f).Move(1.3f, 0.18f, "remix_last_encore", 0.05f, 0.12f, H());   // he looks up
            s.Say(1.5f, "crow.snap").Fx(1.5f, Vfx.BulbBurst, H(0f, 3.3f), Top).Dim(1.5f, 0.7f, 0.05f).Shake(1.5f, 0.6f).Cam(1.5f, 0.12f, B(0f, 0.8f), 1.1f, -5f).Streaks(1.5f, 0.25f)
                .Move(1.52f, 0.18f, "shoulder_rush", 0.1f, 0.7f, B(-1.4f, -0.9f), ShowEase.Rush, ghosts: true);
            string[] cuts = { Vfx.SlashMeltdown1, Vfx.SlashMeltdown2, Vfx.SlashMeltdown3 };
            for (int i = 0; i < 3; i++)
            {
                float at = 1.72f + i * 0.15f, side = i % 2 == 0 ? 1.3f : -1.3f;
                s.Move(at, 0.13f, "remix_meltdown", 0.1f + i * 0.25f, 0.35f + i * 0.25f, B(side, -0.9f), ShowEase.Settle, ghosts: true, look: ShowLook.Travel).Say(at, "crow.slash" + (i + 1)).Fx(at + 0.03f, cuts[i], B(0f, 0f), Front, 2f)
                    .Hit(at + 0.05f, 0.03f, -side * 0.4f, 0.2f * i).Fx(at + 0.05f, Vfx.HitGrunge, B(0f, 0.2f), Front, bright: i == 0).Shake(at + 0.05f, 0.4f);
            }
            s.Say(2.2f, "crow.leap").Move(2.18f, 0.27f, "remix_last_encore", 0.15f, 0.4f, B(0.3f, 3.2f), ShowEase.Settle, ghosts: true, look: ShowLook.Boss).Cam(2.2f, 0.25f, B(0f, 2f), 1.3f, 5f).Dim(2.3f, 0.92f)
                .Move(2.47f, 0.18f, "remix_last_encore", 0.4f, 0.52f, F(-0.9f), ShowEase.Rush, ghosts: true);
            s.Dim(2.65f, 0.6f).Cam(2.65f, 0.08f, B(-0.4f, 0.8f), 0.85f, 2f).Fx(2.65f, Vfx.EncoreSmash, F(0f), Blast, 2f, bright: true).Fx(2.65f, Vfx.FeedbackRingBig, B(0f, 0f), Front, 2f)
                .Fx(2.7f, Vfx.ChordSlab, F(-4f), Blast - 1, 2f).Fx(2.76f, Vfx.ChordSlab, F(4f), Blast - 1, 2f).Shake(2.65f, 1f).Shake(2.85f, 0.7f)
                .Move(2.65f, 0.25f, "remix_last_encore", 0.55f, 0.62f, F(-0.9f)).Move(2.92f, 0.3f, "remix_last_encore", 0.66f, 0.95f, H(), ShowEase.Smooth, 0.9f, look: ShowLook.Boss);
            return s.Done();
        }

        /// <summary>Bounces on the boss's head to the beat, higher each time; then silence, one finger, one button. Straight up and down.</summary>
        private static RemixShow Dub()
        {
            var s = new RemixShow(RemixAttacks.GuestList, 2.6f, 3.25f, 1.7f, Palette.Aqua, Palette.Magenta, new Color32(0x06, 0x08, 0x2C, 255));
            s.Dim(0f, 0.85f).Cam(0f, 0.3f, B(0f, 1.4f), 1f).Move(0f, 0.14f, "bass_leap", 0f, 0.15f, H()).Say(0.12f, "dub.leap").Fx(0.14f, Vfx.PadBounce, H(), Back + 1, 2f, bright: true);
            float[] height = { 2.2f, 2.9f, 3.6f };
            for (int i = 0; i < 3; i++)
            {
                float land = 0.52f + i * 0.4f;
                s.Move(land - 0.38f, 0.38f, "bass_leap", 0.2f, 0.85f, B(0f, 1.1f), ShowEase.Even, height[i], true).Say(land, "dub.stomp" + (i + 1))
                    .Hit(land, 0.03f + i * 0.01f, 0f, 0.7f).Fx(land, Vfx.LeapSlam, B(0f, 1f), Front, 1f + i / 2, bright: i != 1).Fx(land, Vfx.HitDub, B(0f, 0.7f), Front)
                    .Fx(land, Vfx.WubWave, B(0f, 0.2f), Blast, 1f + i / 2).Fx(land, Vfx.WubWave, B(0f, 0.2f), Blast, 1f + i / 2, 180f).Shake(land, 0.4f + i * 0.15f).Cam(land, 0.12f, B(0f, 1f), 1.12f + i * 0.06f, i % 2 == 0 ? 3f : -3f);
            }
            s.Move(1.34f, 0.4f, "remix_bass_drop", 0.1f, 0.6f, H(), ShowEase.Smooth, 3f, true, turns: 1f).Cam(1.4f, 0.4f, H(1.2f, 1.4f), 1.25f);
            // Nothing at all for half a second. Then one finger.
            s.Say(1.78f, "dub.silence").Dim(1.74f, 0.97f, 0.08f).Fx(1.76f, Vfx.ShowButton, H(0.75f, 0f), Front, seconds: 0.84f).Move(1.76f, 0.5f, "remix_earthshaker", 0f, 0.2f, H()).Move(2.3f, 0.3f, "remix_earthshaker", 0.25f, 0.5f, H()).Fx(2.3f, Vfx.DropHush, H(0.75f, 0.6f), Top);
            s.Say(2.52f, "dub.button").Dim(2.6f, 0.5f, 0.05f).Move(2.6f, 0.6f, "remix_earthshaker", 0.55f, 1f, H()).Cam(2.6f, 0.08f, B(-0.4f, 1.2f), 0.85f, 0f).Fx(2.6f, Vfx.Earthshaker, F(0f), Blast, 2f, bright: true)
                .Fx(2.6f, Vfx.WubWave, F(0f, 1f), Front, 1f).Fx(2.6f, Vfx.WubWave, F(0f, 1f), Front, 1f, 180f).Fx(2.72f, Vfx.ConfettiPop, B(-3f, 3f), Top).Fx(2.76f, Vfx.ConfettiPop, B(3f, 3f), Top).Shake(2.6f, 1f).Shake(2.85f, 0.35f);
            return s.Done();
        }

        /// <summary>Breaks on the floor right through him and back, turns round, walks off, and holds out a hand. The mic is much too big. On the ground, never in a hurry.</summary>
        private static RemixShow Rap()
        {
            var s = new RemixShow(RemixAttacks.LastWord, 2.7f, 3.3f, 1.85f, Palette.Lime, Palette.Gold, new Color32(0x10, 0x16, 0x06, 255));
            s.Dim(0f, 0.72f).Cam(0f, 0.3f, F(-0.5f, 1.8f), 1.25f).Say(0f, "rap.scratch").Fx(0f, Vfx.VinylScratch, H(0f, 0.8f), Back + 1, 2f)
                .Move(0f, 0.55f, "remix_freestyle", 0.05f, 0.42f, F(2.2f), ShowEase.Smooth, ghosts: true).Move(0.6f, 0.45f, "remix_freestyle", 0.42f, 0.75f, F(-2f), ShowEase.Smooth, ghosts: true)
                .Fx(0f, Vfx.FreeWindmill, H(0f, 0.7f), Front, seconds: 1.05f, onFunky: true);
            for (int i = 0; i < 4; i++)
                s.Say(0.25f + i * 0.21f, "rap.kick" + (i + 1)).Hit(0.25f + i * 0.21f, 0.02f, i % 2 == 0 ? -0.3f : 0.3f, -0.4f + 0.2f * i).Fx(0.25f + i * 0.21f, Vfx.HitRap, B(i % 2 == 0 ? -0.3f : 0.3f, -0.4f), Front, bright: i == 0).Shake(0.25f + i * 0.21f, 0.25f);
            s.Say(1.1f, "rap.freeze").Move(1.08f, 0.3f, "remix_freestyle", 0.84f, 0.88f, F(-2f)).Cam(1.1f, 0.15f, F(-1.6f, 1.2f), 1.7f, -6f).Fx(1.1f, Vfx.FreeFreeze, F(-2f, 0.6f), Front, kept: true);
            // He is done talking to him.
            s.Move(1.4f, 0.5f, "run", 0f, 1f, H(), ShowEase.Even, look: ShowLook.Travel).Cam(1.45f, 0.5f, H(0.4f, 1.6f), 1.35f).Dim(1.45f, 0.88f, 0.4f).Say(1.95f, "rap.hush")
                .Move(1.92f, 0.48f, "remix_final_verse", 0.12f, 0.45f, H(), look: ShowLook.Away);
            s.Say(2.38f, "rap.drop").Cam(2.38f, 0.25f, B(-0.2f, 2.4f), 1f, 2f).Move(2.4f, 0.9f, "remix_final_verse", 0.45f, 0.6f, H(), look: ShowLook.Away)
                .Fx(2.42f, Vfx.ShowMic, new ShowSpot(ShowAnchor.Boss, 0f, 12.6f), Blast, 2f, seconds: 0.28f, drift: V(0f, -45f));
            s.Dim(2.7f, 0.5f, 0.05f).Cam(2.7f, 0.06f, B(-0.4f, 1.2f), 0.85f, -2f).Fx(2.7f, Vfx.ShowMic, B(0f, -0.4f), Blast, 2f, seconds: 0.6f).Fx(2.7f, Vfx.DropBoom3, F(0f), Front, 2f, bright: true)
                .Fx(2.7f, Vfx.WordBreak, B(0f, 0.8f), Front, 2f).Fx(2.74f, Vfx.PaintBurst, B(-3f, 1f), Front, 2f).Fx(2.8f, Vfx.PaintBurst, B(3f, 1.4f), Front, 2f).Shake(2.7f, 1f).Shake(2.9f, 0.7f);
            return s.Done();
        }

        /// <summary>Ricochets off every edge of the screen, then comes down the street on a burning dumpster and hops off in time. Diagonal, frantic.</summary>
        private static RemixShow Punk()
        {
            var s = new RemixShow(RemixAttacks.GarbageDayId, 2.35f, 3f, 1.55f, Palette.Toxic, Palette.RiotPurple, new Color32(0x08, 0x1C, 0x10, 255));
            s.Dim(0f, 0.75f).Cam(0f, 0.15f, B(0f, 1f), 1f).Move(0f, 0.12f, "scurry", 0f, 0.3f, H());
            ShowSpot[] path = { B(7f, 3f), B(-6.5f, 4f), F(6f), B(-7f, 1.5f), B(4f, 5f), F(-5f) };
            for (int i = 0; i < path.Length; i++)
            {
                float at = 0.13f + i * 0.15f;
                s.Say(at, "punk.zip" + (i + 1)).Move(at, 0.13f, "scurry", 0.35f, 0.75f, path[i], ShowEase.Even, ghosts: true, look: ShowLook.Travel).Hit(at + 0.07f, 0.015f, (i % 3 - 1) * 0.4f, i % 2 * 0.5f)
                    .Fx(at + 0.07f, i % 2 == 0 ? Vfx.RatSlash : Vfx.HitPunk, B((i % 3 - 1) * 0.4f, i % 2 * 0.5f), Front, bright: i == 1).Fx(at + 0.13f, Vfx.DirtKick, path[i], Front, kept: true).Cam(at, 0.1f, B(0f, 1f), 1.05f + i * 0.03f, i % 2 == 0 ? 4f : -4f).Shake(at + 0.07f, 0.28f);
            }
            s.Say(1.12f, "punk.whistle").Move(1.06f, 0.4f, "remix_anarchy", 0.3f, 0.5f, F(-5f)).Cam(1.08f, 0.2f, F(-4f, 1.4f), 1.5f, 5f).Move(1.48f, 0.05f, "run", 0f, 0.1f, B(-20f, 6f), hidden: true);
            // The street comes down from behind him.
            s.Say(1.55f, "punk.dumpster").Cam(1.52f, 0.2f, B(-1f, 1.6f), 0.95f, -8f).Streaks(1.55f, 0.6f, -24f).Move(1.55f, 0.55f, "remix_street_riot", 0.3f, 0.7f, B(-1.4f, 1.1f), ShowEase.Rush, ghosts: true, look: ShowLook.Travel, from: B(-20f, 7f))
                .Fx(1.55f, Vfx.ShowDumpster, H(0f, -2f), Blast, angle: -20f, seconds: 0.55f, onFunky: true).Shake(1.7f, 0.3f).Shake(1.9f, 0.4f);
            s.Fx(2.1f, Vfx.ShowDumpster, F(-0.9f), Blast, angle: -8f, seconds: 0.25f).Say(2.1f, "punk.crash").Hit(2.1f, 0.04f).Fx(2.1f, Vfx.LidClang, B(-0.4f, 0f), Front, 2f, bright: true).Shake(2.1f, 0.7f)
                .Move(2.1f, 0.25f, "air_jump", 0f, 1f, H(), ShowEase.Smooth, 2.6f, true, turns: -1f).Move(2.36f, 0.6f, "remix_anarchy", 0.82f, 1f, H(), look: ShowLook.Away);
            s.Dim(2.35f, 0.5f, 0.05f).Cam(2.12f, 0.22f, B(-0.4f, 1.3f), 0.85f, 2f).Fx(2.35f, Vfx.HatBlast, F(0f), Blast, 3f, bright: true).Fx(2.35f, Vfx.BinBlowout, F(0f), Blast - 1, 1f).Shake(2.35f, 1f);
            return s.Done();
        }

        /// <summary>The moon rises. Three slow waltz turns through him, a farewell in front of the moon, and the cut arrives when he has already landed. Slow curves, no hurry at all.</summary>
        private static RemixShow Owl()
        {
            var s = new RemixShow(RemixAttacks.DearDiary, 2.85f, 3.5f, 1.95f, Palette.Violet, Palette.Moon, new Color32(0x0C, 0x06, 0x1E, 255));
            s.Dim(0f, 0.88f, 0.4f).Cam(0f, 0.6f, B(0f, 1.6f), 1.05f).Fx(0f, Vfx.ShowMoon, new ShowSpot(ShowAnchor.Boss, 0f, -0.6f), Back - 1, 2f, seconds: 0.8f, drift: V(0f, 3f)).Fx(0.8f, Vfx.ShowMoon, B(0f, 1.8f), Back - 1, 2f, seconds: 2.65f).Say(0f, "owl.moon")
                .Move(0f, 0.4f, "shadow_glide", 0f, 0.35f, B(-2.6f, 0.6f), ShowEase.Smooth, 1f, true, ShowLook.Travel);
            ShowSpot[] turn = { B(2.6f, 1.2f), B(-2.4f, 1.9f), B(2.2f, 2.6f) };
            for (int i = 0; i < 3; i++)
            {
                float at = 0.42f + i * 0.38f;
                s.Say(at + 0.1f, "owl.waltz" + (i + 1)).Move(at, 0.36f, "remix_midnight_waltz", 0.1f + i * 0.25f, 0.35f + i * 0.25f, turn[i], ShowEase.Smooth, i % 2 == 0 ? -1.6f : 1.4f, true, ShowLook.Travel)
                    .Hit(at + 0.18f, 0.025f, 0f, 0.3f * i).Fx(at + 0.14f, i % 2 == 0 ? Vfx.WaltzA : Vfx.WaltzB, B(0f, 0f), Front, 2f).Fx(at + 0.18f, Vfx.OwlFeathers, B(0f, 0.4f), Front).Shake(at + 0.18f, 0.2f);
            }
            s.Say(1.62f, "owl.apex").Move(1.58f, 0.3f, "shadow_glide", 0.4f, 0.6f, B(0f, 3.4f), ShowEase.Settle, ghosts: true).Cam(1.58f, 0.4f, B(0f, 3f), 1.45f).Dim(1.6f, 0.94f, 0.3f).Move(1.9f, 0.35f, "remix_final_goodbye", 0.12f, 0.4f, B(0f, 3.4f));
            // Falls like a feather.
            s.Say(2.25f, "owl.fall").Move(2.25f, 0.42f, "remix_final_goodbye", 0.42f, 0.5f, H(), ShowEase.Smooth, 0.5f, look: ShowLook.Away).Cam(2.3f, 0.4f, H(1.4f, 1.5f), 1.15f, -2f).Fx(2.1f, Vfx.FeatherFall, B(-1.5f, 3f), Front).Fx(2.2f, Vfx.FeatherFall, B(1.2f, 3.4f), Front)
                .Move(2.68f, 0.16f, "remix_final_goodbye", 0.5f, 0.6f, H(), look: ShowLook.Away);
            s.Say(2.8f, "owl.goodbye").Dim(2.85f, 0.6f, 0.05f).Cam(2.85f, 0.08f, B(-0.4f, 1.2f), 0.85f, 0f).Fx(2.85f, Vfx.GoodbyeLate, B(0f, 0.2f), Front, 2f, bright: true).Fx(2.9f, Vfx.SongLand, F(0f), Blast, 2f)
                .Line(2.85f, 0.5f, B(-14f, -9f), B(14f, 9f), 0.35f).Line(2.88f, 0.5f, B(-14f, 9f), B(14f, -9f), 0.35f).Shake(2.85f, 0.8f).Move(2.85f, 0.6f, "remix_final_goodbye", 0.6f, 0.75f, H(), look: ShowLook.Away);
            return s.Done();
        }

        /// <summary>Five spotlights, five poses, five Funkys; on the last beat they all go for him at once. Snaps from place to place, never moves in between.</summary>
        private static RemixShow Pop()
        {
            var s = new RemixShow(RemixAttacks.CostumeChange, 2.45f, 3.05f, 1.6f, Palette.Magenta, Palette.Aqua, new Color32(0x24, 0x04, 0x20, 255));
            s.Dim(0f, 0.86f).Cam(0f, 0.25f, B(0f, 1.2f), 0.98f).Move(0f, 0.12f, "spotlight_step", 0f, 0.3f, H()).Say(0f, "pop.countin").Fx(0.08f, Vfx.SpotOut, H(), Front);
            ShowSpot[] places = { F(-4.4f), B(-2.9f, 2.2f), F(4.4f), B(2.9f, 2.2f), B(0f, 3.3f) };
            string[] poses = { "remix_flash_dance", "remix_star_spin", "remix_glitter_burst", "remix_supernova_finale", "remix_spotlight_step" };
            float[] frame = { 0.45f, 0.5f, 0.55f, 0.42f, 0.5f };
            Color[] light = { PopColors.Hot, PopColors.Aqua, Palette.Gold, Palette.Violet, PopColors.Pink };
            for (int i = 0; i < 5; i++)
            {
                float at = 0.14f + i * 0.27f;
                s.Say(at, "pop.pose" + (i + 1)).Move(at, 0.24f, poses[i], frame[i], frame[i] + 0.02f, places[i], from: places[i]).Fx(at, Vfx.PopSpotlight, places[i], Back, seconds: 2.3f - at, tint: light[i], kept: true).Fx(at, Vfx.SpotIn, places[i], Front, kept: true)
                    .Copy(at + 0.23f, light[i]).Shake(at, 0.16f).Cam(at, 0.1f, B(0f, 1.2f), 1f + i * 0.04f, i % 2 == 0 ? -2f : 2f).Hit(at + 0.1f, 0.012f, (i - 2) * 0.25f, 0.2f).Fx(at + 0.1f, Vfx.HitPop, B((i - 2) * 0.25f, 0.2f), Front, bright: i == 0);
            }
            // The lights hold their breath.
            s.Say(1.55f, "pop.hold").Dim(1.52f, 0.95f, 0.1f).Cam(1.55f, 0.45f, B(0f, 1f), 1.1f).Move(1.5f, 0.55f, "remix_supernova_finale", 0.38f, 0.5f, B(0f, 3.3f));
            s.Say(2.1f, "pop.all").Move(2.1f, 0.15f, "remix_flash_dance", 0.6f, 0.75f, B(0f, -0.8f), ShowEase.Rush, ghosts: true).Hit(2.25f, 0.04f).Fx(2.25f, Vfx.GlitterRing, B(0f, 0f), Front, 2f, bright: true).Shake(2.25f, 0.6f)
                .Move(2.26f, 0.17f, "remix_star_spin", 0.4f, 0.8f, H(), ShowEase.Settle, 1.4f, true);
            s.Dim(2.45f, 0.5f, 0.05f).Cam(2.45f, 0.06f, B(-0.3f, 1.3f), 0.85f, 0f).Fx(2.45f, Vfx.PopNova, F(0f), Blast, 3f, bright: true)
                .Fx(2.6f, Vfx.ConfettiPop, B(-4f, 3f), Top).Fx(2.66f, Vfx.ConfettiPop, B(4f, 3f), Top).Shake(2.45f, 0.95f).Shake(2.65f, 0.6f).Move(2.45f, 0.6f, "remix_supernova_finale", 0.78f, 0.95f, H());
            return s.Done();
        }

        /// <summary>One cut out of every rival's book, once around the boss like the hand of a clock, each with their sign; then he signs the record. Eight quick beats and one long line.</summary>
        private static RemixShow Mantis()
        {
            var s = new RemixShow(RemixAttacks.GreatestHits, 2.75f, 3.4f, 1.9f, Palette.Gold, Palette.Magenta, new Color32(0x1A, 0x10, 0x04, 255));
            s.Dim(0f, 0.84f).Cam(0f, 0.2f, B(0f, 0.4f), 1.15f).Move(0f, 0.1f, "quick_draw", 0f, 0.2f, H()).Say(0f, "mantis.needle");
            string[] clip = { "remix_iron_cleave", "remix_laser_draw", "remix_rust_cut", "remix_subwoofer_swing", "remix_mic_check", "remix_gnaw", "remix_falling_feather", "remix_flash_dance" };
            string[] mark = { Vfx.MarkMetalGoat, Vfx.MarkSynthHawk, Vfx.MarkKurtCrowbain, Vfx.MarkBassPeacock, Vfx.MarkMcBamboo, Vfx.MarkPunkRat, Vfx.MarkEmoOwl, Vfx.MarkFlamingo };
            string[] cut = { Vfx.RemixIronCleave, Vfx.SlashLaserDraw, Vfx.SlashRustCut, Vfx.SlashFan1, Vfx.FlowCut, Vfx.RatSlash, Vfx.WaltzCut, Vfx.RibbonA };
            for (int i = 0; i < 8; i++)
            {
                float at = 0.12f + i * 0.17f, angle = (180f - i * 45f) * Mathf.Deg2Rad, x = Mathf.Cos(angle), y = Mathf.Sin(angle);
                s.Say(at, "mantis.beat" + (i + 1)).Move(at, 0.15f, clip[i], 0.25f, 0.75f, B(x * 1.5f, y * 1.6f - 0.8f), ShowEase.Settle, ghosts: true, from: B(x * 3.6f, y * 2.8f - 0.8f)).Fx(at, mark[i], B(-Mathf.Cos(i * Mathf.PI / 7f) * 4.6f, Mathf.Sin(i * Mathf.PI / 7f) * 3.8f + 0.2f), Back)
                    .Fx(at + 0.05f, cut[i], B(x * 0.9f, y * 0.9f), Front).Hit(at + 0.07f, 0.012f, x * 0.5f, y * 0.5f).Shake(at + 0.07f, 0.24f);
            }
            s.Say(1.5f, "mantis.record").Fx(1.5f, Vfx.ShowRecord, B(0f, 0f), Back, 2f, seconds: 1.25f).Dim(1.5f, 0.92f).Move(1.5f, 0.3f, "remix_final_cut", 0.02f, 0.1f, H(), ShowEase.Settle, 2f, true, turns: 1f).Cam(1.55f, 0.4f, H(1.5f, 1.6f), 1.15f)
                .Move(1.82f, 0.5f, "remix_final_cut", 0.1f, 0.55f, H());
            // The signature: one long line right across the record.
            s.Say(2.34f, "mantis.sign").Move(2.34f, 0.3f, "remix_final_cut", 0.62f, 0.78f, H()).Cam(2.32f, 0.2f, B(-0.3f, 0.6f), 1.05f, -2f).Line(2.4f, 0.4f, B(-8f, -1.8f), B(8f, 2.4f), 0.12f).Hit(2.42f, 0.03f).Fx(2.4f, Vfx.SignLine, B(0f, 0f), Front, 2f);
            s.Dim(2.75f, 0.5f, 0.05f).Cam(2.75f, 0.06f, B(-0.3f, 0.8f), 0.85f, 2f).Fx(2.75f, Vfx.FinalBreak, B(0f, 0f), Blast, 3f, bright: true).Shake(2.75f, 1f).Move(2.75f, 0.6f, "victory", 0.8f, 1f, H(), look: ShowLook.Away);
            for (int i = 0; i < 4; i++) { float a = (22f + i * 45f) * Mathf.Deg2Rad; s.Line(2.75f + i * 0.03f, 0.45f, B(-Mathf.Cos(a) * 14f, -Mathf.Sin(a) * 14f), B(Mathf.Cos(a) * 14f, Mathf.Sin(a) * 14f), 0.3f); }
            s.Fx(2.85f, Vfx.CriticalConfetti, B(-4f, 2f), Top, 1f).Fx(2.9f, Vfx.CriticalConfetti, B(4f, 2f), Top, 1f);
            return s.Done();
        }

        /// <summary>
        /// The mirror ball comes down, the floor lights up tile by tile under his feet, he spins on his head with the sword in his foot and kicks the ball awake.
        /// Then the lights go out, the tail tosses the sword, and everything goes off when he catches it. A dance with one beat of nothing in it.
        /// </summary>
        private static RemixShow Funky()
        {
            var s = new RemixShow(RemixAttacks.FunkyExplosion, 2.7f, 3.35f, 1.85f, Palette.Gold, Palette.Magenta, new Color32(0x22, 0x08, 0x1A, 255));
            Color[] light = { Palette.Gold, Palette.Magenta, Palette.Aqua, Palette.Ember };
            ShowSpot ball = B(0f, 4.5f);
            s.Dim(0f, 0.86f, 0.2f).Cam(0f, 0.4f, B(-0.4f, 1.8f), 0.96f).Say(0f, "funky.ball").Fx(0f, Vfx.ShowBall, B(0f, 9.3f), Back, 2f, seconds: 0.4f, drift: V(0f, -12f)).Fx(0.4f, Vfx.ShowBall, ball, Back, 2f, seconds: 1.22f)
                .Move(0f, 0.3f, "idle_fidget", 0.05f, 0.45f, H());
            for (int i = 0; i < 11; i++) s.Fx(0.26f + i * 0.045f, Vfx.ShowTile, F(-7.5f + i * 1.5f), Back + 1, seconds: 1.79f - i * 0.045f, tint: light[i % 4]);
            // Across the lit floor in three turns.
            s.Say(0.3f, "funky.floor").Move(0.3f, 0.45f, "remix_wub_wub_waltz", 0.08f, 0.42f, F(-1.7f), ShowEase.Smooth, 0.5f, true, ShowLook.Travel).Hit(0.7f, 0.02f, -0.3f, 0.3f).Fx(0.7f, Vfx.CriticalConfetti, B(-0.3f, 0.3f), Front).Shake(0.7f, 0.25f);
            // On his head, sword in his foot, right through him and out on the other side.
            s.Say(0.78f, "funky.headspin").Cam(0.78f, 0.25f, F(0f, 1.6f), 1.25f, -3f).Move(0.76f, 0.56f, "cyclone", 0.12f, 0.64f, F(1.7f), ShowEase.Smooth, ghosts: true);
            for (int i = 0; i < 3; i++) s.Hit(0.9f + i * 0.13f, 0.02f, (i - 1) * 0.35f, -0.5f + i * 0.3f).Fx(0.9f + i * 0.13f, Vfx.TrueHit, B((i - 1) * 0.35f, -0.5f + i * 0.3f), Front, bright: i == 0).Shake(0.9f + i * 0.13f, 0.28f);
            // Up, and the ball gets a kick. Its light goes everywhere.
            s.Say(1.32f, "funky.kick").Move(1.32f, 0.3f, "remix_freestyle_3", 0.17f, 0.4f, B(0.5f, 2.7f), ShowEase.Settle, ghosts: true, look: ShowLook.Boss).Cam(1.34f, 0.25f, B(0f, 2.6f), 1.15f, 4f)
                .Say(1.6f, "funky.sparkle").Hit(1.6f, 0.03f, 0f, 0.6f).Fx(1.6f, Vfx.GlitterRing, ball, Front, 2f, bright: true).Shake(1.6f, 0.45f);
            for (int i = 0; i < 8; i++) { float a = (200f + i * 20f) * Mathf.Deg2Rad; s.Line(1.6f + i * 0.02f, 0.5f, ball, B(Mathf.Cos(a) * 14f, 4.5f + Mathf.Sin(a) * 14f), 0.14f); }
            s.Fx(1.62f, Vfx.ShowBall, ball, Back, 2f, seconds: 0.28f).Fx(1.9f, Vfx.ShowBall, ball, Back, 2f, seconds: 0.8f)
                .Move(1.66f, 0.36f, "banana_boogie", 0.25f, 0.6f, H(), ShowEase.Smooth, 1.2f, true, turns: -1f).Fx(2.02f, Vfx.DustLand, H(), Front);
            // Lights out. Only his tile is left. The tail tosses the sword, and nobody breathes.
            s.Say(2.05f, "funky.hush").Dim(2.02f, 0.96f, 0.2f).Cam(2.04f, 0.5f, H(1.5f, 1.8f), 1.1f).Fx(2.05f, Vfx.ShowTile, H(), Back + 1, seconds: 0.65f, tint: Palette.Gold)
                .Move(2.02f, 0.3f, "idle_fidget", 0.4f, 0.55f, H()).Say(2.34f, "funky.toss").Fx(2.5f, Vfx.FinalGlint, H(0.68f, 2.95f), Top).Move(2.32f, 0.37f, "idle_fidget", 0.57f, 0.68f, H());
            s.Dim(2.7f, 0.5f, 0.06f).Cam(2.7f, 0.07f, B(-0.4f, 1.5f), 0.85f, 3f).Move(2.7f, 0.6f, "idle_fidget", 0.7f, 0.74f, H()).Fx(2.7f, Vfx.AfroWave, B(0f, 0.2f), Blast, 3f, bright: true).Shake(2.7f, 0.9f);
            for (int i = 0; i < 4; i++) s.Fx(2.72f + i * 0.05f, Vfx.TileBurst, F(-2.2f - i * 2.2f), Front).Fx(2.72f + i * 0.05f, Vfx.TileBurst, F(2.2f + i * 2.2f), Front);
            return s.Done();
        }
    }
}

using System;

namespace FunkyMonkey
{
    /// <summary>Pure mapping from game facts to audio ids. No playback here, so it can be tested on its own.</summary>
    public static class AudioRoutes
    {
        public const string TitleMusic = "music.title", ShrineMusic = "music.shrine", SelectMusic = "music.select",
            VictorySting = "sting.victory", DefeatSting = "sting.defeat", GateSting = "sting.gate",
            GateOpen = "sfx.gate.open", CrowdAmbience = "sfx.ambience.crowd", CrowdCheer = "sfx.crowd.cheer", AirJump = "sfx.player.air_jump", ShrineAmbience = "sfx.ambience.shrine", RainAmbience = "sfx.ambience.rain", SeaAmbience = "sfx.ambience.sea", GarageOpen = "sfx.gate.garage", LavaAmbience = "sfx.ambience.lava",
            SwingLight = "sfx.player.swing_light", SwingHeavy = "sfx.player.swing_heavy", Dodge = "sfx.player.dodge",
            Evade = "sfx.player.evade", Jump = "sfx.player.jump", Land = "sfx.player.land", Footstep = "sfx.player.footstep",
            Hurt = "sfx.player.hurt", Flask = "sfx.player.flask", Death = "sfx.player.death",
            HitLight = "sfx.hit.light", HitHeavy = "sfx.hit.heavy", Guard = "sfx.hit.guard",
            UiMove = "sfx.ui.move", UiConfirm = "sfx.ui.confirm", UiBack = "sfx.ui.back", UiDenied = "sfx.ui.denied", UiSave = "sfx.ui.save", UiAdjust = "sfx.ui.adjust",
            FunkyVoice = "sfx.dialogue.funky", FlaskRegained = "sfx.player.flask_regained",
            Critical = "sfx.player.critical", RelicUnlocked = "sfx.player.relic", ChargeSpent = "sfx.player.iron_guard_release",
            Showtime = "sfx.player.showtime", ShowtimeFull = "sfx.player.showtime_full", ShowtimeLost = "sfx.player.showtime_lost", Echo = "sfx.player.echo",
            StaggerBreak = "sfx.boss.stagger_break", StaggerReady = "sfx.boss.stagger_ready", BassPad = "sfx.dub.pad", FestivalAmbience = "sfx.ambience.festival",
            TrainAmbience = "sfx.ambience.train", SubwayAmbience = "sfx.ambience.subway", WordReturn = "sfx.player.word_return";

        public const string FunkyMovePrefix = "funky.";

        /// <summary>Music for a scene, or null when the scene has none. Boss scenes start on their lounge track.</summary>
        public static string SceneMusic(string scene)
        {
            switch (scene)
            {
                case "MainMenu": return TitleMusic;
                case "Hub": return ShrineMusic;
                case "LevelSelect": return SelectMusic;
                default: return IsBoss(scene) ? LoungeMusic(scene) : null;
            }
        }

        public static string SceneAmbience(string scene) =>
            scene == "Hub" ? ShrineAmbience : scene == BossIds.MetalGoat ? LavaAmbience : scene == BossIds.SynthHawk ? RainAmbience : scene == BossIds.KurtCrowbain ? SeaAmbience : scene == BossIds.McBamboo ? SubwayAmbience : null;

        public static bool IsBoss(string id) => Array.IndexOf(BossIds.Standard, id) >= 0;
        public static string LoungeMusic(string bossId) => "music." + bossId.ToLowerInvariant() + ".lounge";
        public static string DuelMusic(string bossId) => "music." + bossId.ToLowerInvariant() + ".duel";

        /// <summary>The track for one act of a duel.</summary>
        public static string ActMusic(string bossId, int act)
        {
            if (bossId == BossIds.SynthHawk && act >= 2)
                return "music.synth." + (act == 2 ? "grid" : act == 3 ? "lift" : act == 4 ? "spire" : "overload");
            if (bossId == BossIds.KurtCrowbain && act >= 2)
                return "music.grunge." + (act == 2 ? "chorus" : act == 3 ? "undertow" : act == 4 ? "dock" : "encore");
            if (bossId == BossIds.BassPeacock && act >= 2)
                return "music.dub." + (act == 2 ? "display" : act == 3 ? "mirrors" : act == 4 ? "festival" : "headline");
            if (bossId == BossIds.McBamboo && act >= 2)
                return "music.rap." + (act == 2 ? "cypher" : act == 3 ? "express" : act == 4 ? "ring" : "verse");
            if (bossId != BossIds.MetalGoat || act < 3) return DuelMusic(bossId);
            return "music.metal." + (act == 3 ? "chase" : act == 4 ? "concert" : "inferno");
        }

        /// <summary>Background sound for one act, or null to keep the scene's own.</summary>
        public static string ActAmbience(string bossId, int act) => bossId == BossIds.McBamboo && act == 3 ? TrainAmbience : act < 4 ? null
            : bossId == BossIds.BassPeacock ? FestivalAmbience : bossId == BossIds.MetalGoat || bossId == BossIds.SynthHawk || bossId == BossIds.McBamboo ? CrowdAmbience : null;

        /// <summary>The name a boss uses inside sound ids: sfx.goat.*, sfx.dialogue.goat.</summary>
        public static string BossVoice(string bossId) => bossId == BossIds.MetalGoat ? "goat" : bossId == BossIds.SynthHawk ? "hawk" : bossId == BossIds.KurtCrowbain ? "crow" : bossId == BossIds.BassPeacock ? "dub" : (bossId ?? "").ToLowerInvariant();

        public static string BossAttack(string voice, string attackId, bool telegraph) =>
            "sfx." + voice + "." + ShortName(attackId) + (telegraph ? ".telegraph" : ".impact");

        public static string BossSound(string voice, string name) => "sfx." + voice + "." + name;
        /// <summary>A hazard as it becomes dangerous. The hawk's lines share one laser, his shots one note.</summary>
        public static string Hazard(string voice, BossHazardKind kind)
        {
            switch (kind)
            {
                case BossHazardKind.Cross:
                case BossHazardKind.Feather: return BossSound(voice, "bolt");
                case BossHazardKind.Column: return BossAttack(voice, "neon_grid", false);
                case BossHazardKind.EchoCut:
                case BossHazardKind.EchoSlam: return BossSound(voice, "echo");
                case BossHazardKind.WaveLow:
                case BossHazardKind.WaveHigh: return BossSound(voice, "wave");
                case BossHazardKind.Ring: return voice == BossVoice(BossIds.BassPeacock) ? BossSound(voice, "ring") : null;   // the crow's attack itself sounds
                case BossHazardKind.Lane: return BossSound(voice, "strafe");
                case BossHazardKind.Tag: return BossSound(voice, "ring");
                case BossHazardKind.Fist: return BossSound(voice, "pillar");
                case BossHazardKind.Train: return BossSound(voice, "lane");
                case BossHazardKind.SignalLow:
                case BossHazardKind.SignalHigh: return BossSound(voice, "signal");
                default: return BossSound(voice, kind.ToString().ToLowerInvariant());
            }
        }

        public static string Dialogue(string voice) => "sfx.dialogue." + voice;

        public static string Swing(string moveId) =>
            moveId == MoveIds.Execution || moveId == MoveIds.BananaBoogie || moveId == MoveIds.FunkyCyclone ? SwingHeavy : SwingLight;

        /// <summary>Sound of a move or Move Tech learned from a boss, or null for Funky's own.</summary>
        public static string Remix(string id)
        {
            string boss = MoveIds.BossOf(id);
            return boss == null ? null : "sfx.remix." + BossVoice(boss) + "." + ShortName(id);
        }

        /// <summary>Contact sound for a resolved hit, or null for silence.</summary>
        public static string Contact(HitOutcome outcome, bool heavy)
        {
            switch (outcome)
            {
                case HitOutcome.Hit:
                case HitOutcome.Killed: return heavy ? HitHeavy : HitLight;
                case HitOutcome.Guarded: return Guard;
                case HitOutcome.Evaded: return Evade;
                default: return null;
            }
        }

        private static string ShortName(string id)
        {
            if (string.IsNullOrEmpty(id)) return "";
            int dot = id.LastIndexOf('.');
            return dot < 0 ? id : id.Substring(dot + 1);
        }
    }
}

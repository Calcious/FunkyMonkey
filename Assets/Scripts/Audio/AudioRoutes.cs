using System;
using FunkyMonkey.UI;

namespace FunkyMonkey
{
    /// <summary>Pure mapping from game facts to audio ids. No playback here, so it can be tested on its own.</summary>
    public static class AudioRoutes
    {
        public const string TitleMusic = "music.title", TutorialMusic = "music.tutorial", TutorialDuelMusic = "music.tutorial.duel", CreditsMusic = "music.main.credits", ShrineMusic = "music.shrine", SelectMusic = "music.select",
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
            TrainAmbience = "sfx.ambience.train", SubwayAmbience = "sfx.ambience.subway", WordReturn = "sfx.player.word_return", SewerAmbience = "sfx.ambience.sewer", FlaskBack = "sfx.player.flask_back",
            RemixReady = "sfx.player.remix_ready", RemixDenied = "sfx.player.remix_denied", LostBalance = "sfx.player.staggered", VolumeUp = "sfx.player.volume",
            Refrain = "sfx.player.refrain", Discord = "sfx.player.discord", TechReady = "sfx.player.tech_ready", Dice = "sfx.ui.dice";

        public const string HandDenied = "sfx.hand.denied", HandBlocked = "sfx.hand.blocked", HandDazed = "sfx.hand.dazed", HandCharge = "sfx.hand.charge", WallGrab = "sfx.player.wall_grab", WallSlide = "sfx.player.wall_slide", WallJump = "sfx.player.wall_jump",
            BossGrown = "sfx.boss.grown", BossEchoed = "sfx.boss.echoed";

        public const string RoofRainAmbience = "sfx.ambience.roof_rain", BelfryAmbience = "sfx.ambience.belfry", BinBlowout = "sfx.punk.blowout",
            StudioAmbience = "sfx.ambience.studio", ClubAmbience = "sfx.ambience.club", BridgeCrumble = "sfx.owl.bridge_crumble", BridgeCollapse = "sfx.owl.bridge_collapse", BridgeMusic = "music.owl.bridge";

        public const string TravelBreak = "sfx.travel.break", TravelLand = "sfx.travel.land", RunArrow = "sfx.travel.arrow";

        /// <summary>The riff at the gate, played by the band of the boss who waits behind it. Bosses without a version of their own get the plain one.</summary>
        public static string Gate(string bossId) => HasBand(bossId) ? GateSting + "." + BossVoice(bossId) : GateSting;

        /// <summary>The stinger that introduces a boss. Its hit comes 1.4 s in, with the pose.</summary>
        public static string Showcase(string bossId) => "sfx.intro." + BossVoice(bossId);

        /// <summary>What a trip sounds like. Null when Funky runs himself, unless the bridge comes down behind him. The crow travels by water, the flamingo on a parade float.</summary>
        public static string Travel(PassageKind kind, string voice) => kind == PassageKind.Fall ? "sfx.travel.fall" : kind == PassageKind.Launch ? "sfx.travel.launch"
            : kind == PassageKind.Ride ? voice == BossVoice(BossIds.KurtCrowbain) ? "sfx.travel.water" : voice == BossVoice(BossIds.ElectroPopFlamingo) ? "sfx.travel.float" : "sfx.travel.train"
            : IsBridge(kind, voice) ? BridgeCollapse : IsParade(kind, voice) ? Parade("roll") : kind == PassageKind.Run && voice == BossVoice(BossIds.MainstreamMantis) ? "sfx.mantis.belt" : null;

        /// <summary>The only run over something that falls: from the owl's nave to his spire.</summary>
        public static bool IsBridge(PassageKind kind, string voice) => kind == PassageKind.Run && voice == BossVoice(BossIds.EmoOwl);

        /// <summary>The run in front of the mirror ball. ParadeCourse makes its own sounds.</summary>
        public static bool IsParade(PassageKind kind, string voice) => kind == PassageKind.Run && voice == BossVoice(BossIds.ElectroPopFlamingo);

        /// <summary>The song of a run that is an act of its own, or null: then the last one goes on.</summary>
        public static string RunMusic(PassageKind kind, string voice) => IsBridge(kind, voice) ? BridgeMusic : kind == PassageKind.Run && voice == BossVoice(BossIds.MainstreamMantis) ? "music.main.plant" : null;

        /// <summary>How loud a press of the plant is at this distance: full beside him, a quarter where the course stops telling.</summary>
        public static float PressLoudness(float away) => 1f - 0.75f * Math.Max(0f, Math.Min(1f, (away - 3f) / 13f));

        /// <summary>On the parade: roll (the ambience), land, dark, crumble, cannon, drum, lift.</summary>
        public static string Parade(string name) => "sfx.pop.parade_" + name;

        public const int ParadeNotes = 6;
        /// <summary>The tiles he lights up are a tune: up the scale and down again.</summary>
        public static string ParadeTile(int count)
        {
            int way = 2 * (ParadeNotes - 1), at = (count % way + way) % way;
            return Parade("tile_" + (1 + (at < ParadeNotes ? at : way - at)));
        }

        /// <summary>The moment the floor gives way. In the owl's tower it is the great bell that comes down, in the studio the floor goes dark panel by panel.</summary>
        public static string TravelStart(PassageKind kind, string voice) => kind == PassageKind.Fall && voice == BossVoice(BossIds.EmoOwl) ? BossSound(voice, "bell_break")
            : kind == PassageKind.Fall && voice == BossVoice(BossIds.ElectroPopFlamingo) ? BossSound(voice, "floor_out") : TravelBreak;

        /// <summary>The band waits until the street has finished falling, or the bell.</summary>
        public static float ActChangeDelay(string bossId, int act) => act != 3 ? 0f : bossId == BossIds.PunkRat ? 0.9f : bossId == BossIds.EmoOwl ? 1.6f : 0f;

        /// <summary>The whole scene of a Remix Attack, or its impact alone.</summary>
        public static string Special(string remixId, bool wholeScene)
        {
            RemixAttack attack = RemixAttacks.Find(remixId);
            return attack == null ? null : "sfx.remix." + attack.Voice + (wholeScene ? ".special" : ".special_hit");
        }

        public const string KatanaTurnForward = "sfx.katana.turn_forward", KatanaTurnBack = "sfx.katana.turn_back", KatanaSettled = "sfx.katana.settle", KatanaRefused = "sfx.katana.refused", KatanasArrive = "sfx.katana.arrive";
        /// <summary>His own button, the same pair for every katana. Not "draw.": that is the big one, when he takes a blade from the wheel.</summary>
        public const string SwordDrawn = "sfx.katana.unsheathe", SwordSheathed = "sfx.katana.sheathe";
        public static readonly string KatanaTurnPrefix = "sfx.katana.turn", KatanaHumPrefix = "sfx.katana.hum.", KatanaDrawPrefix = "sfx.katana.draw.";
        /// <summary>The light inside a blade, and the blade as it leaves the wheel, by the name of its pictures.</summary>
        public static string KatanaHum(string art) => KatanaHumPrefix + art;
        public static string KatanaDraw(string art) => KatanaDrawPrefix + art;

        public static readonly string ShowPrefix = "sfx.show.", ScenePrefix = "sfx.remix.";   // not sounds themselves
        /// <summary>A moment of a Remix Attack in the arena. The three passes of the car have one name and three sounds. pass counts from 1.</summary>
        public static string Show(string cue, int pass = 1) => ShowPrefix + cue + (cue == "hawk.pass" ? pass.ToString() : "");
        /// <summary>The same moment for the short version, where the show has one that runs faster.</summary>
        public static string ShowHurried(string cue, int pass = 1) => Show(cue, pass) + ".fast";
        public static string ShowStruck(string remixId)
        {
            RemixAttack attack = RemixAttacks.Find(remixId);
            return attack == null ? null : ShowPrefix + attack.Voice + ".struck";
        }

        public const string FunkyMovePrefix = "funky.";

        /// <summary>Music for a scene, or null when the scene has none. Boss scenes start on their lounge track.</summary>
        public static string SceneMusic(string scene)
        {
            switch (scene)
            {
                case "MainMenu": return TitleMusic;
                case "Hub": return ShrineMusic;
                case "LevelSelect": return SelectMusic;
                case "Tutorial": return TutorialMusic;
                default: return HasBand(scene) ? LoungeMusic(scene) : null;
            }
        }

        public static string SceneAmbience(string scene) =>
            scene == "Hub" ? ShrineAmbience : scene == BossIds.MetalGoat ? LavaAmbience : scene == BossIds.SynthHawk ? RainAmbience : scene == BossIds.KurtCrowbain ? SeaAmbience : scene == BossIds.McBamboo ? SubwayAmbience : scene == BossIds.EmoOwl ? RoofRainAmbience : scene == BossIds.ElectroPopFlamingo ? StudioAmbience : null;

        public static bool IsBoss(string id) => Array.IndexOf(BossIds.Standard, id) >= 0;
        /// <summary>The eight, and the one who is not among them.</summary>
        public static bool HasBand(string id) => IsBoss(id) || id == BossIds.MainstreamMantis;
        public static string LoungeMusic(string bossId) => Song(bossId, "lounge");
        public static string DuelMusic(string bossId) => Song(bossId, bossId == BossIds.MainstreamMantis ? "meeting" : "duel");
        // The owl is called Emo everywhere but in his songs.
        private static string Song(string bossId, string name) => "music." + (bossId == BossIds.EmoOwl ? "owl" : bossId.ToLowerInvariant()) + "." + name;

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
            if (bossId == BossIds.PunkRat && act >= 2)
                return "music.punk." + (act == 2 ? "bins" : act == 3 ? "sewer" : act == 4 ? "pit" : "riot");
            if (bossId == BossIds.EmoOwl && act >= 2)
                return "music.owl." + (act == 2 ? "belfry" : act == 3 ? "nave" : act == 4 ? "spire" : "eclipse");
            if (bossId == BossIds.ElectroPopFlamingo && act >= 2)
                return "music.pop." + (act == 2 ? "floor" : act == 3 ? "prism" : act == 4 ? "sky" : "encore");
            if (bossId == BossIds.MainstreamMantis && act >= 2)
                return "music.main." + (act == 2 ? "hits_a" : act == 3 ? "plant" : act == 4 ? "hits_b" : act == 5 ? "cover" : act == 6 ? "chart" : "finale");
            if (bossId != BossIds.MetalGoat || act < 3) return DuelMusic(bossId);
            return "music.metal." + (act == 3 ? "chase" : act == 4 ? "concert" : "inferno");
        }

        /// <summary>Background sound for one act, or null to keep the scene's own.</summary>
        public static string ActAmbience(string bossId, int act) => bossId == BossIds.McBamboo && act == 3 ? TrainAmbience : bossId == BossIds.PunkRat && act == 3 ? SewerAmbience : bossId == BossIds.EmoOwl && act >= 2 ? BelfryAmbience : bossId == BossIds.ElectroPopFlamingo && act == 2 ? ClubAmbience : bossId == BossIds.ElectroPopFlamingo && act == 3 ? StudioAmbience : act < 4 ? null
            : bossId == BossIds.BassPeacock ? FestivalAmbience : bossId == BossIds.MetalGoat || bossId == BossIds.SynthHawk || bossId == BossIds.McBamboo || bossId == BossIds.PunkRat || bossId == BossIds.ElectroPopFlamingo ? CrowdAmbience : null;

        /// <summary>Does a crowd greet the new act? Nobody cheers on the roof of a train, nobody has ever visited the owl, and a studio has to be quiet.</summary>
        public static bool IsCheered(string ambience) => ambience != null && ambience != TrainAmbience && ambience != BelfryAmbience && ambience != StudioAmbience;

        /// <summary>The name a boss uses inside sound ids: sfx.goat.*, sfx.dialogue.goat.</summary>
        public static string BossVoice(string bossId) => bossId == BossIds.MetalGoat ? "goat" : bossId == BossIds.SynthHawk ? "hawk" : bossId == BossIds.KurtCrowbain ? "crow" : bossId == BossIds.BassPeacock ? "dub" : bossId == BossIds.EmoOwl ? "owl" : bossId == BossIds.MainstreamMantis ? "mantis" : (bossId ?? "").ToLowerInvariant();

        public static string BossAttack(string voice, string attackId, bool telegraph) =>
            "sfx." + voice + "." + ShortName(attackId) + (telegraph ? ".telegraph" : ".impact");

        /// <summary>A landing is only heard beforehand if it has a sound. The rat's leap out of the smoke shares its id with his dive, so what came before decides.</summary>
        public static string Telegraph(string voice, string attackId, string before) =>
            IsGlinted(attackId) ? null :
            attackId == MainstreamMantisBoss.FinalLanding || attackId == MainstreamMantisBoss.CoverHawk + "_land" ? BossAttack(voice, MainstreamMantisBoss.PounceLanding, true) :   // he always comes down in the same way
            attackId == PunkRatBoss.DiveLanding && before == PunkRatBoss.SmokeOut ? BossSound(voice, "smoke_leap") : BossAttack(voice, attackId, true);

        /// <summary>The landings of the owl have the glint, and nothing may sound over it.</summary>
        public static bool IsGlinted(string attackId) => attackId == EmoOwlBoss.FeatherLanding || attackId == EmoOwlBoss.SongLanding;

        /// <summary>Is this swing of an attack heard? Two files of the owl hold all swings of the attack and start with the first.</summary>
        public static bool IsSwingHeard(string attackId, bool first) =>
            first || attackId != EmoOwlBoss.LastSong && attackId != EmoOwlBoss.MoonlitLament;

        /// <summary>What a blow of a boss sounds like; swing counts from 0 for every attack. Null for silence. The flamingo's kicks each have a file of their own, because their rhythm belongs to the fight.</summary>
        public static string BossSwing(string voice, string attackId, int swing)
        {
            if (attackId == ElectroPopFlamingoBoss.FlashDance && swing < 2 || attackId == ElectroPopFlamingoBoss.SupernovaFinale && swing < 3) return Kick(swing + 1);
            if (attackId == ElectroPopFlamingoBoss.Copycat && swing > 0) return Kick(swing);
            if (attackId == MainstreamMantisBoss.Pounce && swing > 0) return BossSound(voice, "pounce_close");
            if (attackId == MainstreamMantisBoss.FinalCut && swing < 3) return BossSound(voice, "claw");   // three places, and then the whole middle
            return IsSwingHeard(attackId, swing == 0) ? BossAttack(voice, attackId, false) : null;
        }
        public static string Kick(int number) => "sfx.pop.kick_" + Math.Max(1, Math.Min(3, number));

        /// <summary>The dance floor cheers a little higher and louder every time.</summary>
        public const int Cheers = 6;
        public static string Cheer(int count) => "sfx.pop.cheer_" + Math.Max(1, Math.Min(Cheers, count));

        /// <summary>The three great bells of the belfry, each deeper than the last.</summary>
        public const string AnyBell = "sfx.owl.bell";
        public static string Bell(int ring) => AnyBell + "_" + Math.Max(1, Math.Min(3, ring));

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
                case BossHazardKind.Cracker:
                case BossHazardKind.Grenade: return null;   // only pictures: what goes off next to them sounds
                case BossHazardKind.Crash: return BossSound(voice, "grenade");
                case BossHazardKind.BinRat: return BossSound(voice, "pop");
                case BossHazardKind.BinBomb: return BossSound(voice, "bin_bomb");
                case BossHazardKind.Fist: return BossSound(voice, "pillar");
                case BossHazardKind.Train: return BossSound(voice, "lane");
                case BossHazardKind.SignalLow:
                case BossHazardKind.SignalHigh: return BossSound(voice, "signal");
                case BossHazardKind.ArcH: return BossSound(voice, "cut_h");
                case BossHazardKind.ArcV: return BossSound(voice, "cut_v");
                case BossHazardKind.Shade: return BossSound(voice, "glide");
                case BossHazardKind.Star:
                case BossHazardKind.Petals: return null;   // heard as they leave her, see HazardWarning
                case BossHazardKind.StarBurst: return BossSound(voice, "star_burst");
                case BossHazardKind.Searchlight: return BossSound(voice, "beam");
                case BossHazardKind.NovaRay: return BossSound(voice, "nova_ray");
                case BossHazardKind.NovaMark: return BossSound(voice, "nova_mark");
                default: return BossSound(voice, kind.ToString().ToLowerInvariant());
            }
        }

        /// <summary>A hazard while it is only announced, or null for silence.</summary>
        public static string HazardWarning(string voice, BossHazardKind kind) =>
            kind == BossHazardKind.Geyser ? BossSound(voice, "geyser_warn") : kind == BossHazardKind.BinRat ? BossSound(voice, "rattle")
            : kind == BossHazardKind.Cracker || kind == BossHazardKind.Grenade ? BossSound(voice, "fuse")
            : kind == BossHazardKind.Star ? BossSound(voice, "star") : kind == BossHazardKind.Petals ? BossSound(voice, "cascade") : null;

        /// <summary>The same for one blow: the pictures of the rat's smoke are crackers, but nothing burns there.</summary>
        public static string HazardWarning(string voice, BossHazardKind kind, string blowId) =>
            kind == BossHazardKind.Cracker && Belongs(blowId, PunkRatBoss.SmokeOut) ? BossSound(voice, "smoke") : HazardWarning(voice, kind);

        /// <summary>Something a hazard adds to its own sound, or null: the ground answers the hammer.</summary>
        public static string HazardExtra(string voice, BossHazardKind kind, string blowId) =>
            kind == BossHazardKind.Shockwave && Belongs(blowId, MetalGoatBoss.HammerAnswer) ? BossSound(voice, "hammer_answer") : null;

        private static bool Belongs(string blowId, string attackId) => blowId != null && blowId.StartsWith(attackId, StringComparison.Ordinal);

        // Ids from Docs/Production/22-mainstream-mantis.md. They are heard as soon as somebody uses them.
        public static readonly string StandStill = "tech.stand_still", FinishPrefix = "sfx.finish.", FinishRain = "sfx.finish.rain", GoldRecord = "hand.gold_record", MantisRemixPrefix = "mantis_remix.";
        private static string TeacherOf(string id) => MoveIds.BossOf(id) ?? (id != null && (id == StandStill || id.StartsWith(MantisRemixPrefix, StringComparison.Ordinal)) ? BossIds.MainstreamMantis : null);

        /// <summary>A hazard of the Mantis as it strikes. In a cover every beat is a volley, and a volley is one blow; the library's minimum interval keeps it to one sound.</summary>
        public static string MantisHazard(BossHazardKind kind, string blowId)
        {
            const string voice = "mantis";
            if (blowId == null || kind == BossHazardKind.Contract || kind == BossHazardKind.Grenade) return null;   // paper is heard as it falls, the lobbed record as it goes off
            if (Belongs(blowId, MainstreamMantisBoss.FinalCut)) return BossSound(voice, "claw");                    // the last blow is the big one
            int end = blowId.LastIndexOf('_');
            return end <= 0 ? null : BossAttack(voice, blowId.Substring(0, end), false);
        }

        /// <summary>The same while it is only announced.</summary>
        public static string MantisWarning(BossHazardKind kind) =>
            kind == BossHazardKind.Print ? "sfx.mantis.print_line" : kind == BossHazardKind.Contract ? "sfx.mantis.contract" : null;

        /// <summary>The tape deck and the dummy: tape_play, tape_stop, tape_rewind, track_done, tick, mallet_warn, mallet_hit, chain, settle, cheer.</summary>
        public static string Tutorial(string name) => "sfx.tutorial." + name;

        public static string Dialogue(string voice) => "sfx.dialogue." + voice;

        /// <summary>The letters follow whoever speaks: in the Shrine that is seldom the boss of the last duel. That one is only for names nobody knows.</summary>
        public static string SpeakerVoice(string speaker, string bossVoice)
        {
            if (speaker != null && speaker.IndexOf("Funky", StringComparison.OrdinalIgnoreCase) >= 0) return FunkyVoice;
            BossCard card = BossCatalog.FindByName(speaker);
            return Dialogue(card != null ? BossVoice(card.Id) : bossVoice);
        }

        public static string Swing(string moveId) =>
            moveId == MoveIds.Execution || moveId == MoveIds.BananaBoogie || moveId == MoveIds.FunkyCyclone || moveId == MoveIds.TrueExecution || moveId == MoveIds.TrueBananaBoogie || moveId == MoveIds.TrueCyclone ? SwingHeavy : SwingLight;

        /// <summary>Funky's true style: the blow he added to a move answers with a sound of its own. Counted from 0; null for every other blow.</summary>
        public static string TrueBeat(string moveId, int blow)
        {
            if (!MoveIds.IsTrue(moveId)) return null;
            int added = moveId == MoveIds.TrueRake ? 2 : moveId == MoveIds.TrueCyclone ? 3 : 1;
            return blow == added ? "sfx.funky.true." + ShortName(moveId) : null;
        }

        /// <summary>
        /// Most remix sounds start with the first blow. Those of the later teachers are timed from the start of the move, silences included,
        /// so they start with the move and its blows are silent.
        /// </summary>
        public static bool StartsWithTheMove(string moveId)
        {
            string teacher = TeacherOf(moveId);
            return teacher == BossIds.BassPeacock || teacher == BossIds.McBamboo || teacher == BossIds.PunkRat || teacher == BossIds.EmoOwl || teacher == BossIds.ElectroPopFlamingo || teacher == BossIds.MainstreamMantis;
        }

        /// <summary>Sound of a move or Move Tech learned from a boss, or null for Funky's own.</summary>
        public static string Remix(string id)
        {
            string boss = TeacherOf(id);
            // Her step is a move and a Move Tech, and both are called the same.
            return boss == null ? null : "sfx.remix." + BossVoice(boss) + "." + (id == MoveTechIds.SpotlightStep || id == StandStill ? "tech_" : "") + ShortName(id);
        }

        /// <summary>The off-hand's own sounds: throw, hit, burst, bounce, caught. Null for an unknown one, or when it makes no such sound.</summary>
        public static string Hand(string handId, string what)
        {
            if (handId == GoldRecord) return "sfx.hand.gold_record." + what;
            OffHand hand = OffHands.Find(handId);
            if (hand == null) return null;
            bool has = what == "throw" || what == "hit" || what == "bounce" && (handId == OffHands.LaserDisc || handId == OffHands.Cowbell || handId == OffHands.Kunai || handId == OffHands.RavenQuill || handId == OffHands.GlowSticks) || what == "caught" && handId == OffHands.Dubplate
                || what == "burst" && (handId == OffHands.GuitarPick || handId == OffHands.MirrorBall || handId == OffHands.CherryBomb || handId == OffHands.RavenQuill);
            return has ? "sfx.hand." + hand.Art + "." + what : null;
        }

        /// <summary>The sound for a moment of the finishing screen, or null for silence. A run without a grade is treated like the lowest. The gold leaf is a loop, see FinishRain.</summary>
        public static string Finish(FinishCue cue, DuelGrade grade, int index)
        {
            char g = grade == DuelGrade.S ? 's' : grade == DuelGrade.A ? 'a' : grade == DuelGrade.B ? 'b' : 'c';
            switch (cue)
            {
                case FinishCue.Open: return FinishPrefix + "open." + (g == 'a' ? 'b' : g);
                case FinishCue.Gong: return FinishPrefix + "gong";
                case FinishCue.Lamp: return FinishPrefix + "lamp_" + "abcd"[index % 4];
                case FinishCue.Record: return FinishPrefix + (g == 's' ? "record.s" : "record");
                case FinishCue.Funky: return FinishPrefix + (g == 'b' ? "funky.b" : "funky.spin");
                case FinishCue.Title: return FinishPrefix + (g == 's' ? "title.s" : "title");
                case FinishCue.Panel: return FinishPrefix + "panel";
                case FinishCue.Slash: return FinishPrefix + "slash";
                case FinishCue.Count: return FinishPrefix + "count." + g;
                case FinishCue.Hush: return FinishPrefix + "hush";
                case FinishCue.Grade: return FinishPrefix + "grade." + g;
                case FinishCue.Burst: return FinishPrefix + (g == 'b' ? "burst.b" : "burst");
                case FinishCue.BestRun: return FinishPrefix + "best";
                case FinishCue.FirstWin: return FinishPrefix + "first";
                case FinishCue.Skipped: return FinishPrefix + "skip." + g;
                case FinishCue.Defeat: return FinishPrefix + "defeat";
                default: return null;
            }
        }

        /// <summary>How far the music steps back when a throw lands, and for how long: a little for what is light, more for the bell, the bomb and the pick that goes off.</summary>
        public static (float depth, float hold, float release) HandDuck(string handId, bool goesOff) =>
            goesOff || handId == OffHands.Cowbell || handId == OffHands.CherryBomb ? (0.65f, 0.1f, 0.3f) : (0.8f, 0.06f, 0.2f);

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

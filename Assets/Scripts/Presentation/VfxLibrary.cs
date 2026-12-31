using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    [Serializable]
    public class VfxClip
    {
        public string name;
        public Sprite[] frames;
        public float fps = 20f;
        public bool loop;
        [Tooltip("Keeps playing during hitstop.")] public bool unscaled;
        [Tooltip("First frame shown with Reduced Flashing on.")] public int reducedStart;
    }

    /// <summary>All effect flipbooks and materials. Built by VfxContentBuilder, loaded from Resources.</summary>
    public class VfxLibrary : ScriptableObject
    {
        public const string ResourceName = "VfxLibrary";

        public List<VfxClip> clips = new List<VfxClip>();
        [Tooltip("Effects ignore scene lights.")] public Material effectMaterial;
        [Tooltip("Solid color in the sprite's shape, for flashes and after-images.")] public Material solidMaterial;

        [NonSerialized] private Dictionary<string, VfxClip> byName;
        private static VfxLibrary loaded;

        /// <summary>Null when the content has not been built; callers then simply show nothing.</summary>
        public static VfxLibrary Load()
        {
            if (loaded == null) loaded = Resources.Load<VfxLibrary>(ResourceName);
            return loaded;
        }

        public VfxClip Find(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return null;
            if (byName == null)
            {
                byName = new Dictionary<string, VfxClip>(clips.Count);
                foreach (VfxClip c in clips)
                    if (c != null && c.frames != null && c.frames.Length > 0 && !string.IsNullOrEmpty(c.name)) byName[c.name] = c;
            }
            return byName.TryGetValue(clipName, out VfxClip clip) ? clip : null;
        }

        public Sprite Frame(string clipName, int index = 0)
        {
            VfxClip clip = Find(clipName);
            return clip == null ? null : clip.frames[Mathf.Clamp(index, 0, clip.frames.Length - 1)];
        }

        private void OnEnable() => byName = null;
        private void OnValidate() => byName = null;
    }

    /// <summary>Effect names as drawn by Tools/VfxForge.</summary>
    public static class Vfx
    {
        public const string HitLight = "hit_light", HitHeavy = "hit_heavy", Guard = "guard", Evade = "evade", Heal = "heal",
            DeathBurst = "death_burst", PhaseRing = "phase_ring", EmberBurst = "ember_burst", FinisherFlash = "finisher_flash",
            Ember = "ember", Firefly = "firefly",
            DustDodge = "dust_dodge", DustJump = "dust_jump", DustLand = "dust_land", DustStep = "dust_step", DustSlam = "dust_slam",
            SlashQuickDraw = "slash_quick_draw", SlashRakeA = "slash_rake_a", SlashRakeB = "slash_rake_b",
            SlashBananaBoogie = "slash_banana_boogie", SlashCyclone = "slash_cyclone", SlashExecution = "slash_execution",
            TelGlint = "tel_glint", TelBase = "tel_base", TelFill = "tel_fill", TelLane = "tel_lane", TelPost = "tel_post",
            TelArrow = "tel_arrow", TelArc = "tel_arc",
            HitRing = "hit_ring", HitSparks = "hit_sparks", ChipsMetal = "chips_metal", CutLine = "cut_line",
            HurtBurst = "hurt_burst", HurtBits = "hurt_bits", EdgeFrame = "edge_frame", DustKick = "dust_kick",
            AxeCleave = "axe_cleave", AxeHammer = "axe_hammer", AxeTempest = "axe_tempest", RushWake = "rush_wake",
            ShieldBack = "shield_back", ShieldPlates = "shield_plates", ShieldFlame = "shield_flame", ShieldUp = "shield_up",
            ShieldRipple = "shield_ripple", ShieldBreak = "shield_break", ShieldMote = "shield_mote", GoNow = "go_now", Deflect = "deflect";

        /// <summary>Moves Funky remixed from Metal Goat (Tools/VfxForge/Metal.cs).</summary>
        public const string RemixHornRush = "remix_horn_rush", RemixIronCleave = "remix_iron_cleave", RemixIronCleaveEcho = "remix_iron_cleave_echo",
            RemixForgeHammer = "remix_forge_hammer", RemixForgeShock = "remix_forge_shock", RemixSteelTempest = "remix_steel_tempest",
            RemixStrum = "remix_strum", RemixEruption = "remix_eruption",
            IronGuardUp = "iron_guard_up", IronGuardHit = "iron_guard_hit", IronGuardReady = "iron_guard_ready",
            MarkMetalGoat = "mark_metal_goat", HitMetal = "hit_metal";

        /// <summary>Funky's own emblem, a double-damage hit, and the wall of wreckage between phases (Tools/VfxForge/Funk.cs).</summary>
        public const string MarkFunky = "mark_funky", CriticalBurst = "critical_burst", WreckWall = "wreck_wall",
            CriticalWave = "critical_wave", CriticalConfetti = "critical_confetti", IronGuardAura = "iron_guard_aura", IronGuardRelease = "iron_guard_release",
            RelicPoison = "relic_poison", RelicRegen = "relic_regen";

        /// <summary>Synth Hawk and the moves Funky remixed from him (Tools/VfxForge/Neon.cs).</summary>
        public const string MarkSynthHawk = "mark_synth_hawk", HitNeon = "hit_neon", SlashLaserDraw = "slash_laser_draw", SlashNeonCross1 = "slash_neon_cross_1",
            SlashNeonCross2 = "slash_neon_cross_2", CrossPop = "cross_pop", SlashAfterimage = "slash_afterimage", PrismSpiral = "prism_spiral",
            TransmissionBeam = "transmission_beam", BeamMuzzle = "beam_muzzle", PhaseOut = "phase_out", PhaseIn = "phase_in", NeonBlast = "neon_blast", WreckGlass = "wreck_glass";

        /// <summary>Kurt Crowbain and the moves Funky remixed from him (Tools/VfxForge/Grunge.cs).</summary>
        public const string MarkKurtCrowbain = "mark_kurt_crowbain", HitGrunge = "hit_grunge", SlashRustCut = "slash_rust_cut", SlashRustEcho = "slash_rust_echo",
            FeedbackRing = "feedback_ring", FeedbackRingBig = "feedback_ring_big", ChordSlab = "chord_slab", SlashMeltdown1 = "slash_meltdown_1",
            SlashMeltdown2 = "slash_meltdown_2", SlashMeltdown3 = "slash_meltdown_3", EncoreSmash = "encore_smash", EncoreEcho = "encore_echo",
            RushTrail = "rush_trail", RushArmor = "rush_armor", Absorb = "absorb", FeatherBurst = "feather_burst", BeamDust = "beam_dust", WaterSplash = "water_splash",
            RelicAir = "relic_air", RelicShell = "relic_shell", WreckRust = "wreck_rust", WreckPlanks = "wreck_planks";

        /// <summary>Bass Peacock, the moves Funky remixed from him, Showtime and stagger (Tools/VfxForge/Dub.cs).</summary>
        public const string MarkBassPeacock = "mark_bass_peacock", HitDub = "hit_dub", SlashFan1 = "slash_fan_1", SlashFan2 = "slash_fan_2", SlashFan3 = "slash_fan_3",
            SlashSubRise = "slash_sub_rise", SlashSubDive = "slash_sub_dive", WubWave = "wub_wave", ResonanceDisc = "resonance_disc", Earthshaker = "earthshaker", DropHush = "drop_hush",
            LeapTrail = "leap_trail", LeapSlam = "leap_slam", GlassBurst = "glass_burst", PlumeBurst = "plume_burst", PadBounce = "pad_bounce", ConfettiPop = "confetti_pop",
            ShowtimeTick = "showtime_tick", ShowtimeFull = "showtime_full", ShowtimeLost = "showtime_lost", EchoPuff = "echo_puff", StaggerBreak = "stagger_break", StaggerStars = "stagger_stars";

        /// <summary>MC Bamboo, the moves Funky remixed from him, and words that go back and forth (Tools/VfxForge/Rap.cs).</summary>
        public const string MarkMcBamboo = "mark_mc_bamboo", HitRap = "hit_rap", MicOut = "mic_out", MicBack = "mic_back", FlowLean = "flow_lean", FlowPalm = "flow_palm", FlowCut = "flow_cut",
            VaultArc = "vault_arc", VaultSmash = "vault_smash", FreeWindmill = "free_windmill", FreeSwingA = "free_swing_a", FreeSwingB = "free_swing_b", FreeFlare = "free_flare", FreeFreeze = "free_freeze",
            DropBoom1 = "drop_boom_1", DropBoom2 = "drop_boom_2", DropBoom3 = "drop_boom_3", ParryReady = "parry_ready", ParryBurst = "parry_burst", WordReturn = "word_return", WordBreak = "word_break",
            FlowGuard = "flow_guard", FlowCaught = "flow_caught", StaffSweep = "staff_sweep", StaffSlam = "staff_slam", PaintBurst = "paint_burst", VinylScratch = "vinyl_scratch", SpinWake = "spin_wake",
            WreckTrain = "wreck_train";

        /// <summary>Punk Rat, the moves Funky remixed from him, and stolen flasks (Tools/VfxForge/Punk.cs).</summary>
        public const string MarkPunkRat = "mark_punk_rat", HitPunk = "hit_punk", DirtKick = "dirt_kick", SneakStab = "sneak_stab", GnawFlurry = "gnaw_flurry", DiveWhirl = "dive_whirl", DiveCrash = "dive_crash",
            RiotDashA = "riot_dash_a", RiotDashB = "riot_dash_b", RiotSpin = "riot_spin", RiotButt = "riot_butt", HatFuse = "hat_fuse", HatBlast = "hat_blast", ScurryBlur = "scurry_blur", ScurryReady = "scurry_ready",
            FlaskStolen = "flask_stolen", FlaskBack = "flask_back", LidClang = "lid_clang", BinBurst = "bin_burst", CaughtBurst = "caught_burst", RatSlash = "rat_slash", RatFlurry = "rat_flurry", RatSlam = "rat_slam",
            GumPop = "gum_pop", SludgeSplash = "sludge_splash", UnderdogAura = "underdog_aura", WreckStreet = "wreck_street", BinBlowout = "bin_blowout";

        /// <summary>Emo Owl, the moves Funky remixed from him, and the Raven Quill (Tools/VfxForge/Emo.cs).</summary>
        public const string MarkEmoOwl = "mark_emo_owl", HitOwl = "hit_owl", OwlGlint = "owl_glint", OwlHold = "owl_hold", OwlEyes = "owl_eyes", SilenceBroken = "silence_broken", WingCut = "wing_cut",
            FeatherFall = "feather_fall", FeatherLand = "feather_land", LamentRingSmall = "lament_ring_small", LamentRing = "lament_ring", LamentRingBig = "lament_ring_big", WaltzCut = "waltz_cut", GoodbyeX = "goodbye_x",
            SongLand = "song_land", BellWave = "bell_wave", BellDull = "bell_dull", MothDust = "moth_dust", CandleOut = "candle_out", OwlFeathers = "owl_feathers",
            LateCut = "late_cut", QuillDrop = "quill_drop", LamentSmall = "lament_small", LamentMid = "lament_mid", LamentBig = "lament_big", WaltzPartner = "waltz_partner", WaltzA = "waltz_a", WaltzB = "waltz_b",
            GoodbyeCut = "goodbye_cut", GoodbyeLate = "goodbye_late", GlideShadow = "glide_shadow", GlideOut = "glide_out", QuillTurn = "quill_turn";

        /// <summary>Electro Pop Flamingo, the moves Funky remixed from her, and the Glow Sticks (Tools/VfxForge/Pop.cs).</summary>
        public const string MarkFlamingo = "mark_flamingo", HitPop = "hit_pop", PopStepMark = "pop_step_mark", PopRibbonLow = "pop_ribbon_low", PopRibbonHigh = "pop_ribbon_high", PopRing = "pop_ring", PopRayFlash = "pop_ray_flash",
            PopSpin = "pop_spin", PopHoloBreak = "pop_holo_break", PopCopyOut = "pop_copy_out", PopCheer = "pop_cheer", PopMiss = "pop_miss", PopCascade = "pop_cascade", PopNova = "pop_nova", PopCameraFlash = "pop_camera_flash",
            PopPoseRing = "pop_pose_ring", PopPoseOk = "pop_pose_ok", PopDazzle = "pop_dazzle", PopSpotlight = "pop_spotlight",
            SpotKick = "spot_kick", RibbonA = "ribbon_a", RibbonB = "ribbon_b", RibbonC = "ribbon_c", RibbonTail = "ribbon_tail", GlitterRing = "glitter_ring", GlitterGo = "glitter_go", StarSpinLoop = "star_spin_loop",
            StarSpinHit = "star_spin_hit", NovaLand = "nova_land", NovaStars = "nova_stars", SpotOut = "spot_out", SpotIn = "spot_in", SpotlightAura = "spotlight_aura", GlowFan = "glow_fan", GlowPop = "glow_pop";

        /// <summary>What Funky learned from Mainstream Mantis, his gold record, and his own moves in their true style.</summary>
        public const string MarkMantis = "mark_mantis", SignLine = "sign_line", SignName = "sign_name", PrintCut = "print_cut_", PrintPaper = "print_paper", LeafCut = "leaf_cut", LeafFall = "leaf_fall",
            SwarmCut = "swarm_cut", SwarmEnd = "swarm_end", FinalGlint = "final_glint", FinalCut = "final_cut_", FinalBreak = "final_break",
            StillLeaf = "still_leaf", StillGo = "still_go", StillCome = "still_come", StillCut = "still_cut", RecordThrow = "record_throw", RecordRing = "record_ring",
            TrueQuickDraw = "true_quick_draw", TrueQuickDraw2 = "true_quick_draw_2", TrueRakeA = "true_rake_a", TrueRakeB = "true_rake_b", TrueRake3 = "true_rake_3", TrueBananaBoogie = "true_banana_boogie",
            TrueBananaLand = "true_banana_land", TrueCyclone = "true_cyclone", TrueCycloneOut = "true_cyclone_out", TrueExecution = "true_execution", TrueExecutionBloom = "true_execution_bloom", TrueHit = "true_hit";

        /// <summary>What stands on the stage while Funky performs a Remix Attack, and the burst of a full meter (Tools/VfxForge/Shows.cs).</summary>
        public const string ShowAmp = "show_amp", ShowCar = "show_car", ShowBulb = "show_bulb", ShowButton = "show_button", ShowMic = "show_mic", ShowDumpster = "show_dumpster", ShowMoon = "show_moon",
            ShowRecord = "show_record", ReadyBurst = "ready_burst", BulbBurst = "bulb_burst", ShowBall = "show_ball", ShowTile = "show_tile", TileBurst = "tile_burst", AfroWave = "afro_wave";

        /// <summary>The off-hand, walls, and bosses who have been practicing (Tools/VfxForge/OffHand.cs). The thrown things are "hand_" and OffHand.Art.</summary>
        public const string HandFlash = "hand_flash", HandHit = "hand_hit", PickBurst = "pick_burst", MirrorPulse = "mirror_pulse", CherryBlast = "cherry_blast", WallDust = "wall_dust", WallKick = "wall_kick",
            GrownFire = "grown_fire_", IronHide = "iron_hide", SmokeOut = "smoke_out";
    }
}

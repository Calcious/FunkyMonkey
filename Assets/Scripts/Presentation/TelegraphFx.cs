using System;
using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    public enum TelegraphShape { Impact, Lane, Arc, Zone, Landing, Stage,
        /// <summary>Only a glint on the boss: the danger marks itself somewhere else.</summary>
        Glint }

    /// <summary>How one boss attack is announced. Sizes come from the boss's own hit data; these are used when there is none.</summary>
    [Serializable]
    public class TelegraphEntry
    {
        public string attackId;
        public TelegraphShape shape;
        [Tooltip("Fallback: center of the danger, in units in front of the boss.")] public float offset = 1.8f;
        [Tooltip("Fallback: width of the danger in units.")] public float width = 2.4f;
        [Tooltip("Fallback: distance the boss travels while attacking.")] public float travel;

        public TelegraphEntry() { }
        public TelegraphEntry(string attackId, TelegraphShape shape, float offset, float width, float travel = 0f)
        {
            this.attackId = attackId; this.shape = shape; this.offset = offset; this.width = width; this.travel = travel;
        }
    }

    public static class TelegraphMath
    {
        /// <summary>World x range that will be dangerous. from is where filling starts, which may be right of to.</summary>
        /// <param name="minX">Leftmost x the boss's body center can reach.</param>
        public static void Span(TelegraphShape shape, float bossX, float facing, float offset, float width, float travel,
            float minX, float maxX, float targetX, out float from, out float to)
        {
            float half = width * 0.5f;
            if (shape == TelegraphShape.Landing || shape == TelegraphShape.Stage)
            {
                float center = shape == TelegraphShape.Landing ? Mathf.Clamp(targetX, minX, maxX) : bossX;
                from = center - half;
                to = center + half;
                return;
            }
            float end = Mathf.Clamp(bossX + facing * travel, minX, maxX);
            from = bossX + facing * (offset - half);
            to = end + facing * (offset + half);
        }
    }

    /// <summary>
    /// Red danger language: a glint on the boss plus a floor band that is exactly as wide as the danger and
    /// fills over exactly the telegraph time. Nothing else in the game uses this red.
    /// </summary>
    public class TelegraphFx : MonoBehaviour
    {
        private const float Pixel = 1f / PixelMath.PixelsPerUnit, BandHeight = 8f * Pixel, LingerSeconds = 0.08f;

        public List<TelegraphEntry> table = new List<TelegraphEntry>
        {
            new TelegraphEntry("horn_rush", TelegraphShape.Lane, 0.7f, 1.8f, 23f),
            new TelegraphEntry("iron_cleave", TelegraphShape.Arc, 1.9f, 3.2f),
            new TelegraphEntry("forge_hammer", TelegraphShape.Impact, 1.8f, 2.2f),
            new TelegraphEntry("steel_tempest", TelegraphShape.Zone, 0f, 4.2f, 6.5f),
            new TelegraphEntry("apocalypse", TelegraphShape.Landing, 0f, 4.6f),
            new TelegraphEntry("infernal_solo", TelegraphShape.Stage, 0f, 3f),
            new TelegraphEntry("stampede", TelegraphShape.Lane, 0.7f, 1.8f, 14f),
            new TelegraphEntry("spike_riff", TelegraphShape.Stage, 0f, 2f),
            new TelegraphEntry("power_chord", TelegraphShape.Stage, 0f, 2.6f),
            new TelegraphEntry("stage_dive", TelegraphShape.Stage, 0f, 2f),
            new TelegraphEntry("stage_dive_land", TelegraphShape.Landing, 0f, 3.6f),
            new TelegraphEntry("skull_riff", TelegraphShape.Stage, 0f, 2f),
            new TelegraphEntry("hellgate", TelegraphShape.Stage, 0f, 2f),
            new TelegraphEntry("brimstone", TelegraphShape.Stage, 0f, 2f),
            new TelegraphEntry("laser_draw", TelegraphShape.Lane, 0f, 1.8f, 9f),
            new TelegraphEntry("neon_cross", TelegraphShape.Arc, 1.6f, 2.8f),
            new TelegraphEntry("afterimage_array", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("prism_spiral", TelegraphShape.Zone, 0f, 2.8f, 2.2f),
            new TelegraphEntry("neon_divebomb", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("neon_divebomb_land", TelegraphShape.Landing, 0f, 3.4f),
            new TelegraphEntry("neon_grid", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("skyline_strafe", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("arpeggio", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("thunder_chord", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("final_transmission", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("rust_cut", TelegraphShape.Lane, 1.5f, 3f, 2.4f),
            new TelegraphEntry("feedback", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("broken_chord", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("carrion_drop", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("carrion_drop_land", TelegraphShape.Landing, 0f, 3.2f),
            new TelegraphEntry("bleeding_chorus", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("undertow", TelegraphShape.Lane, 0f, 60f),   // the whole floor
            new TelegraphEntry("falling_beam", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("murder", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("meltdown", TelegraphShape.Zone, 1.4f, 3.2f, 4.6f),
            new TelegraphEntry("last_encore", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("last_encore_land", TelegraphShape.Landing, 0f, 4f),
            new TelegraphEntry("fan_cut", TelegraphShape.Lane, 1.5f, 3f, 2.5f),
            new TelegraphEntry("plume_volley", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("peacock_drop", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("peacock_drop_land", TelegraphShape.Landing, 0f, 3.4f),
            new TelegraphEntry("bass_line", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("freeze_frame", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("wub_display", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("mirror_match", TelegraphShape.Arc, 1.6f, 3.6f),
            new TelegraphEntry("glass_rain", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("resonance", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("the_drop", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("mic_check", TelegraphShape.Lane, 1.9f, 3.2f, 2.4f),
            new TelegraphEntry("spit_bars", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("bar_breaker", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("bar_breaker_land", TelegraphShape.Landing, 0f, 3.4f),
            new TelegraphEntry("flow_state", TelegraphShape.Glint, 0f, 0f),   // no red: he only listens
            new TelegraphEntry("flow_answer", TelegraphShape.Zone, 0.6f, 5.8f, 1.1f),
            new TelegraphEntry("scratch", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("mic_drop", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("headspin", TelegraphShape.Lane, 0f, 2.6f, 12f),
            new TelegraphEntry("tag_wall", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("last_train", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("mural_fist", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("final_verse", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("cheap_shot", TelegraphShape.Lane, 1.1f, 2.6f, 4.8f),
            new TelegraphEntry("gnaw", TelegraphShape.Lane, 0.5f, 2f, 8f),
            new TelegraphEntry("lid_toss", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("cherry_bomb", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("dumpster_dive", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("dumpster_dive_land", TelegraphShape.Landing, 0f, 3.2f),
            new TelegraphEntry("street_riot", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("hide_and_seek", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("pipe_run", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("bottle_storm", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("anarchy_crash", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("billboard", TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry("anarchy", TelegraphShape.Arc, 1f, 2.8f),
            new TelegraphEntry("anarchy_land", TelegraphShape.Landing, 0f, 7f),
            // Learned later (BossGrowth). What they send out marks itself; the leap out of the smoke uses dumpster_dive_land.
            new TelegraphEntry(MetalGoatBoss.WallOfDeath, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(SynthHawkBoss.Hologram, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(KurtCrowbainBoss.Static, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(BassPeacockBoss.PlumeHalo, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(McBambooBoss.DoubleTime, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(PunkRatBoss.SmokeOut, TelegraphShape.Glint, 0f, 0f),
            // Emo Owl. The length of his warnings includes a pause nobody may see coming, so none of them fills. Only the landings do: they are honest.
            new TelegraphEntry(EmoOwlBoss.SilentWing, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.FallingFeather, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.FeatherLanding, TelegraphShape.Landing, 0f, 2.8f),
            new TelegraphEntry(EmoOwlBoss.MoonlitLament, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.MidnightWaltz, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.QuillRain, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.Moths, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.SilentHunt, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.CandlesOut, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.FinalGoodbye, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.BleedingMoon, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.LastSong, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(EmoOwlBoss.SongLanding, TelegraphShape.Landing, 0f, 7f),
            new TelegraphEntry(EmoOwlBoss.NightTerror, TelegraphShape.Glint, 0f, 0f),
            // Electro Pop Flamingo. Her outlines of light mark most of it themselves. A step is marked when it has found its spot (StepMarked), a spin when it starts (BossDashMarked).
            new TelegraphEntry(ElectroPopFlamingoBoss.SpotlightStep, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.FlashDance, TelegraphShape.Lane, 1.3f, 2.8f),
            new TelegraphEntry(ElectroPopFlamingoBoss.GlitterBurst, TelegraphShape.Zone, 0f, 4f),
            new TelegraphEntry(ElectroPopFlamingoBoss.PrismFan, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.StarSpin, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.FollowSpot, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.Copycat, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.Searchlights, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.StarlightCascade, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(ElectroPopFlamingoBoss.SupernovaFinale, TelegraphShape.Lane, 1.3f, 2.8f),
            new TelegraphEntry(ElectroPopFlamingoBoss.NovaLanding, TelegraphShape.Landing, 0f, 7f),
            new TelegraphEntry(ElectroPopFlamingoBoss.Paparazzi, TelegraphShape.Glint, 0f, 0f),
            // Mainstream Mantis. His own glint is the warning; the hazards, the lanes (BossDashMarked) and the places (MantisMarked) mark themselves.
            new TelegraphEntry(MainstreamMantisBoss.SignHere, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.FinePrint, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.LeafSway, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.LeafStrike, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.Pounce, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.PounceLanding, TelegraphShape.Landing, 0f, 5.6f),
            new TelegraphEntry(MainstreamMantisBoss.ExclusiveDeal, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.Swarm, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.FinalCut, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.FinalLanding, TelegraphShape.Landing, 0f, 10.4f),
            new TelegraphEntry(MainstreamMantisBoss.Hook, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.Medley, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.NumberOne, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverGoat, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverHawk, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverHawk + "_land", TelegraphShape.Landing, 0f, 1.6f),
            new TelegraphEntry(MainstreamMantisBoss.CoverCrow, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverPeacock, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverBamboo, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverRat, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverOwl, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.CoverFlamingo, TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.StolenOrder[0], TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.StolenOrder[1], TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.StolenOrder[2], TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.StolenOrder[3], TelegraphShape.Glint, 0f, 0f),
            new TelegraphEntry(MainstreamMantisBoss.StolenOrder[4], TelegraphShape.Glint, 0f, 0f)
        };
        [Min(1)] public int prewarm = 18;
        [Tooltip("Longest a landing marker waits for the boss to come down.")] public float maxLandingHold = 1.5f;
        public LayerMask groundMask = (1 << 8) | (1 << 11);

        private enum Fill { Forward, FromCenter, EdgesIn }

        private sealed class Marker
        {
            public SpriteRenderer band, fillA, fillB, postLeft, postRight, extra;
            public VfxClip extraClip;
            public bool active, extraFills, waitForActive;
            public Fill fill;
            public float left, right, y, direction, duration, hold, time;
            public string attackId;
            public BossController boss;
            public BossHazard hazard;
        }

        private readonly List<Marker> markers = new List<Marker>();
        private VfxLibrary library;
        private SpriteFx fx;
        private Sprite bandSprite, laneSprite;
        private float sinceHazardGlint = 1f;

        private void Awake() => Prepare();

        private void Prepare()
        {
            if (library != null) return;
            library = VfxLibrary.Load();
            if (library == null) return;
            bandSprite = library.Frame(Vfx.TelBase);
            laneSprite = library.Frame(Vfx.TelLane);
            while (markers.Count < prewarm) markers.Add(Create());
        }

        public void Bind(SpriteFx effects) => fx = effects;

        // ---------------------------------------------------------------- requests

        public void Begin(GameObject bossObject, string attackId, float seconds, Transform player)
        {
            Prepare();
            if (library == null || bossObject == null || seconds <= 0f) return;
            CancelBoss();

            var boss = bossObject.GetComponent<BossController>();
            TelegraphEntry entry = Find(attackId);
            Vector2 at = boss != null ? boss.Position : (Vector2)bossObject.transform.position;
            float facing = Facing(boss, bossObject);
            float height = boss != null && boss.definition != null ? boss.definition.bodySize.y : 2.6f;
            // When the owl comes down his own glint says so at the same moment; two would blur the signal.
            if (fx != null && attackId != EmoOwlBoss.FeatherLanding && attackId != EmoOwlBoss.SongLanding) fx.Play(Vfx.TelGlint, at + new Vector2(facing * 0.5f, height * 0.85f), facing, FxOrder.Glint, bossObject.transform);
            if (entry.shape == TelegraphShape.Glint) return;
            float minX = boss != null ? boss.MinX : at.x - 100f, maxX = boss != null ? boss.MaxX : at.x + 100f;
            float targetX = player != null ? player.position.x : at.x + facing * 3f;

            float offset = entry.offset, width = entry.width, travel = entry.travel, hold = LingerSeconds;
            BossAttackDefinition attack = boss != null && boss.definition != null ? boss.definition.FindAttack(attackId) : null;
            if (attack != null && attack.windows.Count > 0 && entry.shape != TelegraphShape.Stage)
            {
                BossHitWindow first = attack.windows[0], last = attack.windows[attack.windows.Count - 1];
                offset = first.offset.x;
                width = first.size.x;
                travel = attack.moveSpeed * Mathf.Min(last.end, attack.active);
                // She only moves while she kicks, and turns before each kick: just the first one can be promised.
                if (attackId == ElectroPopFlamingoBoss.FlashDance || attackId == ElectroPopFlamingoBoss.SupernovaFinale) travel = attack.moveSpeed * (first.end - first.start + 0.08f);
                hold = Mathf.Max(hold, first.start + 0.1f);
            }

            TelegraphMath.Span(entry.shape, at.x, facing, offset, width, travel, minX, maxX, targetX, out float from, out float to);
            float y = entry.shape == TelegraphShape.Stage ? at.y : boss != null ? entry.shape == TelegraphShape.Landing ? boss.LandingY : boss.FloorY : GroundBelow(at);

            Marker m = Rent();
            m.boss = boss;
            m.attackId = attackId;
            m.waitForActive = entry.shape == TelegraphShape.Landing;
            Fill fill = entry.shape == TelegraphShape.Landing || entry.shape == TelegraphShape.Impact ? Fill.EdgesIn
                : entry.shape == TelegraphShape.Stage ? Fill.FromCenter : Fill.Forward;
            Place(m, from, to, y, seconds, m.waitForActive ? Mathf.Min(hold, maxLandingHold) : LingerSeconds, fill,
                entry.shape == TelegraphShape.Lane || entry.shape == TelegraphShape.Zone ? laneSprite : bandSprite);

            if (entry.shape == TelegraphShape.Arc) SetExtra(m, Vfx.TelArc, new Vector2(at.x, y), facing, true);
            else if (entry.shape == TelegraphShape.Landing) SetExtra(m, Vfx.TelArrow, new Vector2((from + to) * 0.5f, y + 2.4f), 1f, false);
            else if (entry.shape == TelegraphShape.Impact) SetExtra(m, Vfx.TelArrow, new Vector2((from + to) * 0.5f, y + 0.5f), 1f, false);
        }

        /// <summary>The attack is now dangerous, so a marker waiting for it has done its job.</summary>
        public void AttackActive(string attackId)
        {
            foreach (Marker m in markers)
                if (m.active && m.waitForActive && m.hazard == null && m.attackId == attackId) Hide(m);
        }

        /// <summary>Marks where falling skulls land and where rolling ones enter.</summary>
        public void HazardSpawned(BossHazard hazard, float floorY)
        {
            Prepare();
            BossHazardSpec spec = hazard.Spec;
            if (library == null || spec.ArmDelay <= 0f || spec.Harmless) return;
            // Hovering birds are their own warning.
            if (spec.Kind == BossHazardKind.Bird)
            {
                if (fx != null) fx.Play(Vfx.TelGlint, spec.Position, 1f, FxOrder.Glint);
                return;
            }
            // Her light draws its own outline first. Rays and stars get one glint, searchlights not even that.
            if (spec.Kind == BossHazardKind.Searchlight) return;
            // A quill hangs in the air and points at him; the floor under it is safe. The long arc draws its own line, like a Lane.
            if (spec.Kind == BossHazardKind.Quill || spec.Kind == BossHazardKind.ArcH || spec.Kind == BossHazardKind.Ray || spec.Kind == BossHazardKind.StarBurst)
            {
                if (sinceHazardGlint > 0.1f && fx != null) { sinceHazardGlint = 0f; fx.Play(Vfx.TelGlint, spec.Position, 1f, FxOrder.Glint); }
                return;
            }
            bool falling = spec.Velocity.y < -0.1f && Mathf.Abs(spec.Velocity.x) < 0.1f;
            if (falling)
            {
                Marker m = Rent();
                m.hazard = hazard;
                float fall = Mathf.Max(0f, spec.Position.y - floorY) / -spec.Velocity.y, half = spec.Size.x * 0.5f;
                Place(m, spec.Position.x - half, spec.Position.x + half, floorY, spec.ArmDelay, fall, Fill.EdgesIn, bandSprite);
            }
            else if (spec.Kind == BossHazardKind.Lane)
            {
                // A line across the whole screen draws its own warning; a floor band would say the floor is the danger.
                if (fx != null) fx.Play(Vfx.TelGlint, spec.Position, 1f, FxOrder.Glint);
            }
            else if (spec.Velocity == Vector2.zero)
            {
                // Spikes, fire lanes and flames strike where they stand.
                Marker m = Rent();
                m.hazard = hazard;
                float half = spec.Size.x * 0.5f, middle = spec.Position.x + spec.HitOffset.x;
                Place(m, middle - half, middle + half, floorY, spec.ArmDelay, 0f, Fill.EdgesIn, bandSprite);
            }
            else if (Mathf.Abs(spec.Velocity.y) < 0.1f && sinceHazardGlint > 0.1f && fx != null)
            {
                sinceHazardGlint = 0f;
                fx.Play(Vfx.TelGlint, spec.Position, 1f, FxOrder.Glint);
            }
        }

        /// <summary>A dash that comes later: a lane that fills towards where it ends.</summary>
        public void Dash(BossController boss, float fromX, float toX, float seconds, float height = 0f)
        {
            Prepare();
            if (library == null || seconds <= 0f) return;
            Marker m = Rent();
            m.boss = boss;
            Place(m, fromX, toX, boss.FloorY + height, seconds, LingerSeconds, Fill.Forward, laneSprite);
        }

        public void CancelAll()
        {
            foreach (Marker m in markers) if (m.active) Hide(m);
        }

        private void CancelBoss()
        {
            foreach (Marker m in markers) if (m.active && m.hazard == null) Hide(m);
        }

        // ---------------------------------------------------------------- frame

        private void LateUpdate()
        {
            float dt = Time.deltaTime; // scaled, so the fill pauses with the boss during hitstop
            sinceHazardGlint += dt;
            for (int i = 0; i < markers.Count; i++)
            {
                Marker m = markers[i];
                if (!m.active) continue;
                m.time += dt;
                bool interrupted = m.boss != null && m.boss.State != BossState.Telegraph && m.boss.State != BossState.Attacking;
                bool hazardGone = !ReferenceEquals(m.hazard, null) && (m.hazard == null || !m.hazard.InUse);
                if (interrupted || hazardGone || m.time >= m.duration + m.hold) { Hide(m); continue; }
                if (!ReferenceEquals(m.hazard, null) && m.hazard.Spec.Kind == BossHazardKind.Ring) Widen(m);
                Draw(m);
            }
        }

        /// <summary>A ring grows while its warning runs, and its band with it.</summary>
        private static void Widen(Marker m)
        {
            float half = m.hazard.Spec.Size.x * 0.5f, x = m.hazard.Position.x;
            m.left = PixelMath.Snap(x - half);
            m.right = PixelMath.Snap(x + half);
            m.band.transform.position = new Vector3(m.left, m.y, 0f);
            m.band.size = new Vector2(m.right - m.left, BandHeight);
            m.postLeft.transform.position = new Vector3(m.left, m.y, 0f);
            m.postRight.transform.position = new Vector3(m.right, m.y, 0f);
        }

        private static void Draw(Marker m)
        {
            float progress = Mathf.Clamp01(m.time / m.duration), width = m.right - m.left, filled = PixelMath.Snap(width * progress);
            switch (m.fill)
            {
                case Fill.Forward:
                    SetBar(m.fillA, m.direction > 0f ? m.left : m.right - filled, m.y, filled);
                    break;
                case Fill.FromCenter:
                    SetBar(m.fillA, PixelMath.Snap((m.left + m.right - filled) * 0.5f), m.y, filled);
                    break;
                default:
                    float side = PixelMath.Snap(filled * 0.5f);
                    SetBar(m.fillA, m.left, m.y, side);
                    SetBar(m.fillB, m.right - side, m.y, side);
                    break;
            }
            if (m.extraClip == null) return;
            int count = m.extraClip.frames.Length;
            int frame = m.extraFills ? Mathf.Min(count - 1, (int)(progress * count)) : (int)(m.time * m.extraClip.fps) % count;
            m.extra.sprite = m.extraClip.frames[frame];
        }

        private static void SetBar(SpriteRenderer bar, float left, float y, float width)
        {
            bool show = width >= Pixel;
            if (bar.enabled != show) bar.enabled = show;
            if (!show) return;
            bar.transform.position = new Vector3(left, y, 0f);
            if (bar.size.x != width) bar.size = new Vector2(width, BandHeight);
        }

        // ---------------------------------------------------------------- pool

        private void Place(Marker m, float from, float to, float y, float seconds, float hold, Fill fill, Sprite band)
        {
            m.active = true;
            m.time = 0f;
            m.duration = Mathf.Max(0.01f, seconds);
            m.hold = hold;
            m.fill = fill;
            m.direction = to >= from ? 1f : -1f;
            m.left = PixelMath.Snap(Mathf.Min(from, to));
            m.right = PixelMath.Snap(Mathf.Max(from, to));
            m.y = PixelMath.Snap(y);

            m.band.sprite = band;
            m.band.flipX = m.direction < 0f; // chevrons point the way the boss moves
            m.band.transform.position = new Vector3(m.direction > 0f ? m.left : m.right, m.y, 0f);
            m.band.size = new Vector2(m.right - m.left, BandHeight);
            m.band.enabled = true;
            m.postLeft.transform.position = new Vector3(m.left, m.y, 0f);
            m.postRight.transform.position = new Vector3(m.right, m.y, 0f);
            m.postLeft.enabled = m.postRight.enabled = true;
            Draw(m);
        }

        private void SetExtra(Marker m, string clip, Vector2 at, float facing, bool fills)
        {
            m.extraClip = library.Find(clip);
            m.extraFills = fills;
            m.extra.enabled = m.extraClip != null;
            m.extra.flipX = facing < 0f;
            m.extra.transform.position = PixelMath.Snap((Vector3)at);
            Draw(m);
        }

        private Marker Rent()
        {
            for (int i = 0; i < markers.Count; i++) if (!markers[i].active) return markers[i];
            Marker m = Create();
            markers.Add(m);
            return m;
        }

        private static void Hide(Marker m)
        {
            m.active = m.waitForActive = false;
            m.boss = null;
            m.hazard = null;
            m.extraClip = null;
            m.band.enabled = m.fillA.enabled = m.fillB.enabled = m.postLeft.enabled = m.postRight.enabled = m.extra.enabled = false;
        }

        private Marker Create()
        {
            var root = new GameObject("Telegraph").transform;
            root.SetParent(transform, false);
            var m = new Marker
            {
                band = Part(root, "Band", bandSprite, 0, true),
                fillA = Part(root, "Fill A", library.Frame(Vfx.TelFill), 1, true),
                fillB = Part(root, "Fill B", library.Frame(Vfx.TelFill), 1, true),
                postLeft = Part(root, "Post L", library.Frame(Vfx.TelPost), 1, false),
                postRight = Part(root, "Post R", library.Frame(Vfx.TelPost), 1, false),
                extra = Part(root, "Shape", null, 1, false)
            };
            m.postRight.flipX = true;
            return m;
        }

        private SpriteRenderer Part(Transform root, string label, Sprite sprite, int order, bool tiled)
        {
            var go = new GameObject(label);
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            if (library.effectMaterial != null) sr.sharedMaterial = library.effectMaterial;
            sr.sortingOrder = FxOrder.Telegraph + order;
            if (tiled) sr.drawMode = SpriteDrawMode.Tiled;
            sr.enabled = false;
            return sr;
        }

        // ---------------------------------------------------------------- lookups

        private static readonly TelegraphEntry Unknown = new TelegraphEntry("", TelegraphShape.Impact, 1.8f, 2.4f);

        private TelegraphEntry Find(string attackId)
        {
            for (int i = 0; i < table.Count; i++) if (table[i].attackId == attackId) return table[i];
            return Unknown;
        }

        private static float Facing(BossController boss, GameObject go)
        {
            if (boss != null) return boss.Facing < 0 ? -1f : 1f;
            var sr = go.GetComponentInChildren<SpriteRenderer>();
            return sr != null && sr.flipX ? -1f : 1f;
        }

        private float GroundBelow(Vector2 at)
        {
            RaycastHit2D hit = Physics2D.Raycast(at + Vector2.up * 0.5f, Vector2.down, 14f, groundMask);
            return hit.collider != null ? hit.point.y : at.y;
        }
    }
}

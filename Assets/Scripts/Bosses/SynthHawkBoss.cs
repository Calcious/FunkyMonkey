using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Synth Hawk, in five acts. He draws a line, then travels along it. 1: duel on a rainy roof. 2: Neon Grid, laser
    /// patterns from out of reach. 3: the roof gives way and the duel goes on in a glass lift. 4: a show above the clouds.
    /// 5: the same stage in a storm, with everything so far. See Docs/Production/08-synth-hawk.md.
    /// </summary>
    public class SynthHawkBoss : BossController
    {
        public const string LaserDraw = "laser_draw", NeonCross = "neon_cross", AfterimageArray = "afterimage_array",
            PrismSpiral = "prism_spiral", NeonDivebomb = "neon_divebomb", NeonGrid = "neon_grid", SkylineStrafe = "skyline_strafe",
            Arpeggio = "arpeggio", ThunderChord = "thunder_chord", FinalTransmission = "final_transmission", Hologram = "hologram";
        /// <summary>Warning id for the spot where the divebomb will land.</summary>
        public const string DivebombLanding = "neon_divebomb_land";
        public const int DuelAct = 1, GridAct = 2, LiftAct = 3, SpireAct = 4, OverloadAct = 5;
        /// <summary>How far past his own limits hazards may stand, so the corners are not safe.</summary>
        private const float EdgeReach = 1f;

        [Header("Neon Cross")]
        public float crossSpeed = 9f, crossDamage = 8f, crossHeight = 0.85f, crossRelease = 0.22f;
        public Vector2 crossSize = new Vector2(1.1f, 1.1f);

        [Header("Afterimage Array")]
        [Tooltip("Distance of the images from Funky.")] public float imageReach = 3.6f;
        [Tooltip("Seconds between dashes, and how long one takes.")] public float imageStart = 0.08f, imageBeat = 0.45f, imageDash = 0.16f;

        [Header("Prism Spiral")]
        public float spiralHeight = 2.6f, spiralDrift = 2.2f;
        public int featherCount = 8;
        public float featherSpeed = 6.5f, featherDamage = 6f, featherSize = 0.5f;

        [Header("Neon Divebomb")]
        public float diveRiseSeconds = 0.37f, diveHeight = 11f, diveAimAt = 0.42f, diveFallSeconds = 0.15f;
        public float columnDamage = 10f, rippleDamage = 6f, rippleSpeed = 8.5f, rippleLife = 1.7f, rippleWarning = 0.25f;
        public Vector2 rippleSize = new Vector2(0.8f, 0.6f);

        [Header("Neon Grid")]
        public float riseSeconds = 0.9f, dropSeconds = 0.55f;
        public float patternInterval = 2.6f, patternTail = 2.3f, laserWarning = 0.95f, laserLife = 0.45f, laserDamage = 8f;
        public float columnSpacing = 3.4f, columnWidth = 0.7f, laneThickness = 0.6f;
        [Tooltip("Heights above the floor: jump the low one, stay down for the high one.")] public float laneLow = 0.75f, laneHigh = 3.1f;

        [Header("Skyline Strafe")]
        public float strafeExitSeconds = 0.3f, strafeWarning = 0.6f, strafeInterval = 0.55f, strafePass = 0.26f, strafeDamage = 14f;

        [Header("Arpeggio")]
        public float noteSpacing = 2.1f, noteStep = 0.1f, noteWarning = 0.55f, noteSpeed = 11f, noteHeight = 9f, noteDamage = 7f, noteSize = 0.6f, noteReturn = 0.75f;
        /// <summary>When each note of the running arpeggio is marked, and where.</summary>
        private readonly System.Collections.Generic.List<Vector2> notes = new System.Collections.Generic.List<Vector2>();

        [Header("Thunder Chord")]
        public float thunderSpacing = 4.2f, thunderWarning = 0.85f, thunderLife = 0.45f, thunderDamage = 10f;
        public Vector2 thunderSize = new Vector2(1.2f, 11.2f);

        [Header("Final Transmission")]
        public float beamHeight = 1.15f, beamThickness = 1.9f, beamStart = 2.8f, beamLength = 30f, beamDelay = 0.15f, beamLife = 1f, beamDamage = 26f, edgeSeconds = 0.35f;

        [Header("Sequencer")]
        [Tooltip("From the spire on a line keeps falling on Funky while they fight.")] public float sequencerEvery = 5.2f, sequencerLast = 4.2f, sequencerWarning = 1.1f;
        [Tooltip("How far behind Funky he appears when he has taken enough.")] public float blinkReach = 2.6f;

        [Header("Growth")]
        [Tooltip("The line of the Laser Draw stays lit this long, then he comes back along it.")] public float lineLag = 0.45f;
        [Tooltip("Seconds the picture of one Laser Draw takes.")] public float lineClip = 0.35f;
        [Tooltip("A shorter line than this is not worth coming back for.")] public float shortestLine = 2f;
        [Tooltip("Hologram: seconds until the first shift and between them.")] public float hologramStart = 0.1f, hologramBeat = 0.5f;
        public float hologramReach = 2f, hologramWarning = 0.7f, hologramLife = 0.3f;
        [Tooltip("Tempo: every attack of a chain is wound up this much faster than the last, up to the most.")] public float tempoStep = 0.1f, tempoMost = 0.3f;

        public int PatternsFired { get; private set; }

        public override bool IsInvulnerable => base.IsInvulnerable || Act == GridAct;
        protected override float Overreach => State == BossState.Attacking && CurrentAttackId == SkylineStrafe ? 7f : 0f;

        private Vector2 moveFrom, landing;
        private readonly Vector2[] images = new Vector2[4];
        private float nextPatternAt;
        private int fired;
        private bool aimed, stageAsked;
        private int strafeSide;

        // ---------------------------------------------------------------- pressure

        private float nextLineAt;

        protected override void OnTick(float dt)
        {
            if (GrowthLevel >= BossGrowth.Ability && IsStaggered) GrownAttacks.Drop(hazards, Hologram);
            if (Act < SpireAct || !CanAct || State == BossState.Staggered) return;
            // His attacks made of light are puzzles of their own.
            if ((State == BossState.Telegraph || State == BossState.Attacking) && (CurrentAttackId == Arpeggio || CurrentAttackId == ThunderChord || CurrentAttackId == SkylineStrafe || CurrentAttackId == FinalTransmission || CurrentAttackId == Hologram)) return;
            nextLineAt -= dt;
            BossAttackDefinition source = definition.FindAttack(NeonGrid);
            if (nextLineAt > 0f || source == null || TargetIsDown) return;
            nextLineAt = Act == OverloadAct ? sequencerLast : sequencerEvery;
            Column(source, TargetPosition.x, laserDamage, sequencerWarning, laserLife);
        }

        /// <summary>Phase Shift, used the way Funky uses it: he is suddenly on the other side.</summary>
        protected override void OnAnswering()
        {
            float side = TargetPosition.x >= Position.x ? 1f : -1f, x = TargetPosition.x + side * blinkReach;
            if (x < MinX || x > MaxX) x = TargetPosition.x - side * blinkReach;
            Shift(x);
        }

        private void Shift(float x)
        {
            Vector2 from = Position;
            Position = Spot(x);
            transform.position = Position;
            GameEvents.BossBlinked?.Invoke(gameObject, from, Position);
        }

        // ---------------------------------------------------------------- growth

        private readonly HashSet<IDamageable> struckBack = new HashSet<IDamageable>();
        private float returnAt;

        protected override void OnGrown(int level) => SynthHawkContent.Grow(definition, level);

        /// <summary>How much faster this attack is wound up than the first of its chain, 0 to tempoMost.</summary>
        public float Tempo => GrowthLevel < BossGrowth.Passive || Act == GridAct ? 0f : Mathf.Clamp(tempoStep * (ChainLength - 1), 0f, tempoMost);

        protected override float TelegraphSeconds(BossAttackDefinition attack, float usual) =>
            Tempo <= 0f ? usual : Mathf.Max(definition.minTelegraphSeconds, usual * (1f - Tempo));

        protected override void Play(string clip, float duration = 0f) => base.Play(GrownAttacks.Clip(animator, clip, Hologram, AfterimageArray), duration);

        /// <summary>The line stays lit, and he comes back along it.</summary>
        /// <returns>True when he is back.</returns>
        private bool TickReturn(BossAttackDefinition attack, float time, float dt)
        {
            BossHitWindow blade = attack.windows[0];
            if (time <= blade.end) return false;
            if (fired == 0)
            {
                fired = 1;
                landing = moveFrom;
                returnAt = time + lineLag;
                if (Mathf.Abs(landing.x - Position.x) < shortestLine) returnAt = float.MaxValue;
                else GameEvents.BossDashMarked?.Invoke(gameObject, Position, landing, lineLag);
            }
            if (returnAt == float.MaxValue) return time >= lineClip;
            if (time < returnAt) return false;
            if (fired == 1)
            {
                fired = 2;
                struckBack.Clear();
                Face(landing.x >= Position.x ? 1 : -1);
                Play(AttackClip(attack), lineClip);
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, WorldPoint(blade.offset), Facing);
            }
            float left = Mathf.Abs(landing.x - Position.x), step = attack.moveSpeed * dt;
            Advance(Mathf.Min(left, step));
            BossHits.Strike(WorldPoint(blade.offset), blade.size, MakeHit(attack, attack.damage * blade.damageScale), Position, struckBack);
            return State == BossState.Attacking && left <= step;   // the blow may have ended the fight
        }

        /// <summary>He is gone, and light goes off where he was. The last time he stands beside Funky, on the far side of it.</summary>
        private void Vanish(BossAttackDefinition attack, int index)
        {
            Column(attack, Position.x, attack.damage, hologramWarning, hologramLife);
            bool last = index == 2;
            float side = TargetPosition.x >= Position.x ? 1f : -1f, reach = last ? blinkReach : hologramReach, x = TargetPosition.x + side * reach;
            // At a wall he stays on the open side, but never twice on the same spot.
            if (x < MinX || x > MaxX) x = TargetPosition.x - side * (last ? reach : reach + 1f + index * 1.2f);
            Shift(x);
            FaceTarget();
        }

        // ---------------------------------------------------------------- telegraphs

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            moveFrom = Position;
            if (attack.id == AfterimageArray)
            {
                // Past Funky, back through him, and past him once more. Each dash is marked when he commits.
                float side = Facing, x = CommittedTarget.x;
                images[0] = Position;
                images[1] = Spot(x + side * imageReach);
                images[2] = Spot(x - side * imageReach);
                images[3] = Spot(x + side * imageReach * 0.6f);
                for (int i = 0; i < 3; i++) GameEvents.BossDashMarked?.Invoke(gameObject, images[i], images[i + 1], seconds + imageStart + i * imageBeat);
            }
            else if (attack.id == FinalTransmission)
            {
                // To the edge farther from Funky, then along the whole floor.
                float middle = (MinX + MaxX) * 0.5f;
                landing = new Vector2(CommittedTarget.x > middle ? MinX : MaxX, FloorY);
                Face(landing.x < middle ? 1 : -1);
                Hazard(BossHazardKind.Beam, attack, beamDamage, new Vector2(landing.x + Facing * (beamStart + beamLength * 0.5f), FloorY + beamHeight),
                    Vector2.zero, new Vector2(beamLength, beamThickness), seconds + beamDelay, beamLife, true);
            }
        }

        protected override void OnTelegraphTick(BossAttackDefinition attack, float time, float seconds, float dt)
        {
            if (attack.id == FinalTransmission) Position = Arc(moveFrom, landing, 1.6f, time / Mathf.Max(0.01f, edgeSeconds));
            else if (Act != GridAct) FallToFloor(dt);
        }

        private Vector2 Spot(float x) => new Vector2(Mathf.Clamp(x, MinX, MaxX), FloorY);

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            moveFrom = Position;
            landing = CommittedTarget;
            nextPatternAt = 0f;
            fired = 0;
            aimed = false;
            PatternsFired = 0;
            strafeSide = Facing;
            // Attacks made only of light have no swing of their own to announce them.
            if (attack.windows.Count == 0 && attack.id != NeonGrid)
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(Facing * 0.8f, 1.2f), Facing);
            if (attack.id == Arpeggio) PlanNotes();
            else if (attack.id == LaserDraw && GrowthLevel >= BossGrowth.Twist) Play(AttackClip(attack), lineClip);   // not stretched over the way back
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case LaserDraw:
                    if (time <= attack.windows[0].end) Advance(attack.moveSpeed * dt);
                    return GrowthLevel >= BossGrowth.Twist && TickReturn(attack, time, dt);
                case Hologram:
                    if (fired < 3 && time >= hologramStart + fired * hologramBeat) Vanish(attack, fired++);
                    return false;
                case AfterimageArray:
                    float beat = Mathf.Max(0f, time - imageStart);
                    int dash = Mathf.Min(2, Mathf.FloorToInt(beat / imageBeat));
                    Face(images[dash + 1].x >= images[dash].x ? 1 : -1);
                    Position = Vector2.Lerp(images[dash], images[dash + 1], (beat - dash * imageBeat) / Mathf.Max(0.01f, imageDash));
                    return false;
                case NeonCross:
                    if (fired > 0 || time < crossRelease) return false;
                    fired++;
                    Hazard(BossHazardKind.Cross, attack, crossDamage, new Vector2(Position.x + Facing * 1.8f, FloorY + crossHeight), new Vector2(Facing * crossSpeed, 0f), crossSize, 0f, 4f);
                    return false;
                case PrismSpiral:
                    Position = Arc(moveFrom, new Vector2(Mathf.Clamp(moveFrom.x + Facing * spiralDrift, MinX, MaxX), FloorY), spiralHeight, time / attack.active);
                    return false;
                case Arpeggio:
                    for (; fired < notes.Count && notes[fired].x <= time; fired++)
                        Hazard(BossHazardKind.Bolt, attack, noteDamage, new Vector2(notes[fired].y, FloorY + noteHeight), Vector2.down * noteSpeed, Vector2.one * noteSize, noteWarning, 3f);
                    return fired == notes.Count;
                case NeonDivebomb: TickDive(attack, time); return false;
                case SkylineStrafe: return TickStrafe(attack, time);
                case ThunderChord:
                    // The second set is only marked once the first strikes: whatever is unmarked is safe right now.
                    if (fired < 2 && time >= fired * thunderWarning) Thunder(attack, fired++);
                    return false;
                case NeonGrid:
                    Position = Hover(Time.fixedTime);
                    if (time < nextPatternAt || time > attack.active - patternTail) return false;
                    nextPatternAt += patternInterval;
                    FirePattern(attack);
                    return false;
                default: return false;
            }
        }

        private void Advance(float distance) => Position = new Vector2(Mathf.Clamp(Position.x + Facing * distance, MinX, MaxX), Position.y);

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == PrismSpiral && index > 0) Feathers(attack, index);
            else if (attack.id == NeonDivebomb)
                for (int side = -1; side <= 1; side += 2)
                    Hazard(BossHazardKind.Ripple, attack, rippleDamage, new Vector2(Position.x, FloorY + rippleSize.y * 0.5f), new Vector2(side * rippleSpeed, 0f), rippleSize, rippleWarning, rippleLife);
        }

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id != NeonGrid) return false;
            BeginNextAct();
            return true;
        }

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == NeonGrid;

        /// <summary>Off the top, a line locks on, and he comes down it.</summary>
        private void TickDive(BossAttackDefinition attack, float time)
        {
            float slam = attack.windows[0].start;
            if (time < diveRiseSeconds)
            {
                Position = Vector2.Lerp(moveFrom, new Vector2(moveFrom.x, FloorY + diveHeight), time / diveRiseSeconds);
                return;
            }
            if (!aimed && time >= diveAimAt)
            {
                aimed = true;
                landing = Spot(TargetPosition.x);
                GameEvents.BossTelegraph?.Invoke(gameObject, DivebombLanding, slam - time);
                Column(attack, landing.x, columnDamage, slam - time, 0.15f);
            }
            Position = Vector2.Lerp(new Vector2(landing.x, FloorY + diveHeight), landing, (time - (slam - diveFallSeconds)) / Mathf.Max(0.01f, diveFallSeconds));
        }

        /// <summary>He leaves by one side and crosses the screen three times. Each lane lights up before he uses it.</summary>
        private bool TickStrafe(BossAttackDefinition attack, float time)
        {
            float left = MinX - 6f, right = MaxX + 6f;
            float Side(int s) => s > 0 ? right : left;
            if (time < strafeExitSeconds)
            {
                Position = Vector2.Lerp(moveFrom, new Vector2(Side(strafeSide), FloorY + 3f), time / strafeExitSeconds);
                return false;
            }
            float t = time - strafeExitSeconds;
            if (fired < 3 && t >= fired * strafeInterval)
            {
                Lane(attack, StrafeHeight(fired), strafeDamage, strafeWarning, strafePass * 0.8f);
                fired++;
            }
            int pass = Mathf.FloorToInt((t - strafeWarning) / strafeInterval);
            if (t < strafeWarning || pass > 2)
            {
                if (pass <= 2) return false;
                // Back down inside the arena, on the side where he ended.
                float end = t - strafeWarning - 3f * strafeInterval, at = strafeSide > 0 ? MinX + 2.5f : MaxX - 2.5f;
                Face(at < TargetPosition.x ? 1 : -1);
                Position = Vector2.Lerp(new Vector2(at, FloorY + 8f), new Vector2(at, FloorY), end / 0.25f);
                return end >= 0.25f;
            }
            int from = pass % 2 == 0 ? strafeSide : -strafeSide;
            Face(-from);
            float x = Mathf.Lerp(Side(from), Side(-from), (t - strafeWarning - pass * strafeInterval) / strafePass);
            Position = new Vector2(x, FloorY + Mathf.Max(0f, StrafeHeight(pass) - 1.1f));
            return false;
        }

        private float StrafeHeight(int pass) => pass == 1 ? laneHigh : laneLow;

        /// <summary>A sweep of falling notes that runs away from him, then one that comes back through the gaps. Only the next few are marked at a time.</summary>
        private void PlanNotes()
        {
            notes.Clear();
            float left = MinX - EdgeReach, right = MaxX + EdgeReach;
            for (int sweep = 0; sweep < 2; sweep++)
                for (int i = 0; ; i++)
                {
                    float x = left + (i + sweep * 0.5f) * noteSpacing;
                    if (x > right) break;
                    float along = Mathf.Abs(x - Position.x) / noteSpacing, last = Mathf.Max(right - Position.x, Position.x - left) / noteSpacing;
                    float delay = (sweep == 0 ? along : noteReturn / noteStep + last - along) * noteStep;
                    notes.Add(new Vector2(delay, x));
                }
            notes.Sort((a, b) => a.x.CompareTo(b.x));
        }

        /// <summary>First an even row, then a set of three around wherever Funky went.</summary>
        private void Thunder(BossAttackDefinition attack, int set)
        {
            if (set == 0)
            {
                int gaps = Mathf.Max(1, Mathf.RoundToInt((MaxX - MinX) / thunderSpacing));
                float step = (MaxX - MinX) / gaps;
                for (int i = 0; i <= gaps; i++) Strike(MinX + i * step, thunderWarning);
            }
            else
                for (int i = -1; i <= 1; i++) Strike(TargetPosition.x + i * thunderSpacing * 0.8f, thunderWarning);

            void Strike(float x, float warning) =>
                Hazard(BossHazardKind.Thunder, attack, thunderDamage, new Vector2(x, FloorY + thunderSize.y * 0.5f), Vector2.zero, thunderSize, warning, thunderLife);
        }

        private void Feathers(BossAttackDefinition attack, int ring)
        {
            Vector2 from = Position + new Vector2(0f, 1.3f);
            for (int i = 0; i < featherCount; i++)
            {
                float angle = (i + (ring % 2) * 0.5f) / featherCount * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Hazard(BossHazardKind.Feather, attack, featherDamage, from + dir * 1.1f, dir * featherSpeed, Vector2.one * featherSize, 0f, 3f);
            }
        }

        // ---------------------------------------------------------------- Neon Grid

        private Vector2 Hover(float at) => RaisedStage + new Vector2(Mathf.Sin(at * 0.7f) * 1.6f, Mathf.Sin(at * 2.1f) * 0.2f);

        private void FirePattern(BossAttackDefinition attack)
        {
            int pattern = PatternsFired++ % 4;
            GameEvents.BossTelegraph?.Invoke(gameObject, attack.id, laserWarning);
            GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(0f, 1.2f), Facing);
            switch (pattern)
            {
                case 0:   // upright lines, then their gaps
                    Columns(attack, 0f, columnSpacing, laserWarning);
                    Columns(attack, 0.5f, columnSpacing, laserWarning * 2f);
                    break;
                case 1:   // jump the low one, then stay down
                    Lane(attack, laneLow, laserDamage, laserWarning, laserLife);
                    Lane(attack, laneHigh, laserDamage, laserWarning * 2f, laserLife);
                    break;
                case 2:   // a fan of feathers at Funky, twice
                    Fan(attack, 0.6f);
                    Fan(attack, 1.3f);
                    break;
                default:  // the grid closes: stand in a square and jump
                    Columns(attack, 0.25f, columnSpacing * 1.4f, laserWarning);
                    Lane(attack, laneLow, laserDamage, laserWarning * 1.9f, laserLife);
                    break;
            }
        }

        private void Columns(BossAttackDefinition attack, float shift, float spacing, float warning)
        {
            for (float x = MinX - EdgeReach + shift * spacing; x <= MaxX + EdgeReach; x += spacing) Column(attack, x, laserDamage, warning, laserLife);
        }

        private void Fan(BossAttackDefinition attack, float warning)
        {
            Vector2 from = Position + new Vector2(0f, 1.2f), aim = TargetPosition + new Vector2(0f, 0.7f) - from;
            float center = Mathf.Atan2(aim.y, aim.x);
            for (int i = -2; i <= 2; i++)
            {
                float angle = center + i * 17f * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Hazard(BossHazardKind.Feather, attack, featherDamage, from + dir * 1.3f, dir * (featherSpeed + 1f), Vector2.one * featherSize, warning, 4f);
            }
        }

        private void Column(BossAttackDefinition attack, float x, float damage, float warning, float life) =>
            Hazard(BossHazardKind.Column, attack, damage, new Vector2(x, FloorY + 5.6f), Vector2.zero, new Vector2(columnWidth, 11.2f), warning, life);

        private void Lane(BossAttackDefinition attack, float height, float damage, float warning, float life) =>
            Hazard(BossHazardKind.Lane, attack, damage, new Vector2((MinX + MaxX) * 0.5f, FloorY + height), Vector2.zero, new Vector2(MaxX - MinX + 6f, laneThickness), warning, life);

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            moveFrom = Position;
            stageAsked = false;
            nextLineAt = sequencerEvery;
        }

        protected override bool TickTransition(float dt)
        {
            if (Act == GridAct)
            {
                float t = (StateTime - StateDuration) / Mathf.Max(0.01f, riseSeconds);
                Position = Vector2.Lerp(moveFrom, Hover(Time.fixedTime), Mathf.SmoothStep(0f, 1f, t));
                return t >= 1f;
            }
            if (!stageAsked)
            {
                float t = StateTime / Mathf.Max(0.01f, dropSeconds);
                // He comes down hard enough to break the roof.
                if (Act == LiftAct) Position = Vector2.Lerp(moveFrom, new Vector2(moveFrom.x, FloorY), t * t);
                else FallToFloor(dt);
                if (StateTime < StateDuration) return false;
                stageAsked = true;
                if (stages != null) stages.Enter(Act, this);
            }
            return stages == null || !stages.Busy;
        }

        protected override void OnActStarted()
        {
            BossAttackDefinition grid = definition.FindAttack(NeonGrid);
            if (Act != GridAct) base.OnActStarted();
            else if (grid != null) BeginTelegraph(grid);
            else BeginNextAct();
        }

        // ---------------------------------------------------------------- hazards

        private void Hazard(BossHazardKind kind, BossAttackDefinition attack, float damage, Vector2 position, Vector2 velocity, Vector2 size, float warning, float life, bool keepWeight = false)
        {
            if (hazards == null || position.x < MinX - EdgeReach - 0.01f || position.x > MaxX + EdgeReach + 0.01f) return;
            DamageInfo hit = MakeHit(attack, damage);
            hit.FromStage = true;
            hit.AttackId = attack.id + "_" + kind.ToString().ToLowerInvariant();
            hit.Floors = BossBlows.Floors(hit.AttackId);
            hit.Heavy = keepWeight && attack.heavy;
            hit.Knockback = Mathf.Min(hit.Knockback, 6f);
            hazards.Spawn(new BossHazardSpec
            {
                Kind = kind, Position = position, Velocity = velocity, Size = size, ArmDelay = warning, Life = life,
                Bounds = Rect.MinMaxRect(MinX - 1.5f, FloorY + 0.2f, MaxX + 1.5f, FloorY + 20f), Hit = hit
            });
        }
    }
}

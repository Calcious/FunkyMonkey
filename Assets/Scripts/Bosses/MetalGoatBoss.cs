using System.Collections.Generic;
using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Metal Goat, in five acts. 1: deliberate duel. 2: Infernal Solo from the raised stage, out of reach.
    /// 3: the Stampede, a chase down the hallway. 4: a giant concert with a new set of attacks.
    /// 5: the same concert in flames, where everything so far comes back.
    /// </summary>
    public class MetalGoatBoss : BossController
    {
        public const string HornRush = "horn_rush", IronCleave = "iron_cleave", ForgeHammer = "forge_hammer",
            SteelTempest = "steel_tempest", Apocalypse = "apocalypse", InfernalSolo = "infernal_solo",
            Stampede = "stampede", SpikeRiff = "spike_riff", PowerChord = "power_chord", StageDive = "stage_dive",
            SkullRiff = "skull_riff", Hellgate = "hellgate", Brimstone = "brimstone", WallOfDeath = "wall_of_death";
        /// <summary>The second pair of shockwaves of a hammer that has practiced.</summary>
        public const string HammerAnswer = "forge_hammer_answer";
        /// <summary>How far past his own limits hazards may stand, so the corners are not safe.</summary>
        private const float EdgeReach = 1f;
        /// <summary>Warning id for the spot where the stage dive will land.</summary>
        public const string StageDiveLanding = "stage_dive_land";
        public const int DuelAct = 1, SoloAct = 2, ChaseAct = 3, ConcertAct = 4, InfernoAct = 5;

        [Header("Horn Rush")]
        public float wallHitExtraRecovery = 0.9f;

        [Header("Shockwaves")]
        public Vector2 shockwaveSize = new Vector2(0.9f, 0.8f);
        public float shockwaveSpeed = 8f;
        public float shockwaveDamage = 5f;
        public float shockwaveLife = 1.6f;
        [Tooltip("Visible but harmless this long, so stepping out of the marked zone is not punished at once.")]
        public float shockwaveWarning = 0.3f;

        [Header("Apocalypse")]
        public float slamLeapHeight = 4f;

        [Header("Infernal Solo")]
        public float stageLeapSeconds = 0.8f;
        public float stageLeapHeight = 2.5f;
        public float stageDropSeconds = 0.6f;
        public float volleyInterval = 2.6f;
        [Tooltip("No new volley starts this close to the end of the solo.")]
        public float volleyTail = 2.3f;
        public float skullSize = 0.8f;
        public float rainWarning = 0.9f, rainSpeed = 7f, rainSpacing = 1.6f, rainHeight = 8f;
        [Tooltip("Neighbouring columns left empty: the safe spot.")]
        public int rainGapColumns = 2;
        public float rollerWarning = 0.8f, rollerSpeed = 7f, rollerSpacingSeconds = 1.2f;
        public float fanWarning = 0.7f, fanSpeed = 6.5f, fanStepDegrees = 16f;
        public int fanCount = 5;

        [Header("Stampede")]
        public ChaseCourse chase;
        [Tooltip("The goat speeds up when Funky is this far ahead...")] public float chaseComfortGap = 6f;
        [Tooltip("...and holds this speed at that distance.")] public float chaseSpeed = 6.8f;
        public float chaseSpeedPerUnit = 0.55f, chaseMinSpeed = 4.6f, chaseMaxSpeed = 11f;
        public float chaseDamage = 15f, chaseHitPause = 1.3f, chasePauseSpeed = 2.5f;
        public float chaseOpeningStagger = 3.8f;

        [Header("Spike Riff")]
        public int spikeCount = 9;
        public float spikeSpacing = 1.15f, spikeWarning = 0.45f, spikeStep = 0.09f, spikeLife = 0.45f, spikeDamage = 7f;
        public Vector2 spikeSize = new Vector2(0.8f, 1.6f);

        [Header("Power Chord")]
        public float waveSpeed = 9f, waveDamage = 6f, waveInterval = 0.5f;
        public Vector2 waveSize = new Vector2(0.8f, 1.3f);
        [Tooltip("Center heights above the floor: jump the low one, stay down for the high one.")] public float waveLow = 0.65f, waveHigh = 2.7f;

        [Header("Stage Dive")]
        public float diveLeapSeconds = 0.45f, diveHeight = 11f;
        [Tooltip("He picks his landing spot this late, and it is marked from then on.")] public float diveAimAt = 0.6f, diveFallSeconds = 0.3f;

        [Header("Hellgate")]
        public float pillarSpacing = 3.4f, pillarWarning = 0.8f, pillarInterval = 1.15f, pillarLife = 0.6f, pillarDamage = 9f;
        public Vector2 pillarSize = new Vector2(1.3f, 8f);

        [Header("Brimstone")]
        public int meteorCount = 7;
        public float meteorWarning = 0.7f, meteorStep = 0.16f, meteorSpeed = 12f, meteorHeight = 9.5f, meteorSpacing = 2.4f;
        public Vector2 meteorSize = new Vector2(0.9f, 1.1f);
        public float flameLife = 2.4f, flameDamage = 4f;
        public Vector2 flameSize = new Vector2(1.1f, 0.8f);
        [Tooltip("Act 5: Horn Rush leaves a flame this often.")] public float rushFlameSpacing = 2.6f;

        [Header("Growth")]
        [Tooltip("Seconds after the hammer until the ground answers.")] public float answerDelay = 0.55f;
        public float wallSpeed = 9f;
        [Tooltip("Share of a blow that goes through his thick hide.")] public float hideShare = 0.85f;
        [Tooltip("Shortest time between two signs that his hide took some of a blow.")] public float hideSignEvery = 0.5f;

        public int VolleysFired { get; private set; }

        // Out of reach during the solo and unstoppable during the chase; both end by script.
        public override bool ShowsBarrier => Act != ChaseAct;
        public override bool IsInvulnerable => base.IsInvulnerable || Act == SoloAct || Act == ChaseAct;

        private Vector2 moveFrom;
        private bool hitWall;
        private float nextVolleyAt;
        private int fired;
        private bool aimed;
        private Vector2 landing;
        private float flameAt;
        private float ranDistance, pauseLeft;
        private int dropIndex, rollIndex;
        private bool stageAsked;
        private readonly HashSet<IDamageable> trampled = new HashSet<IDamageable>();

        private void OnDisable()
        {
            if (hazards != null) hazards.Ended -= OnHazardEnded;
        }

        // ---------------------------------------------------------------- growth

        private float untilAnswer, answerX, untilHideSign;

        protected override void OnGrown(int level) => MetalGoatContent.Grow(definition, level);

        protected override float PassiveHide => IsStaggered ? 1f : hideShare;

        protected override void OnStruck(in DamageInfo hit)
        {
            if (GrowthLevel < BossGrowth.Passive || IsStaggered || untilHideSign > 0f) return;
            untilHideSign = hideSignEvery;
            GameEvents.BossAbsorbed?.Invoke(gameObject, hit.Point);
        }

        protected override void OnTick(float dt)
        {
            if (GrowthLevel < BossGrowth.Twist) return;
            untilHideSign -= dt;
            if (IsStaggered)
            {
                untilAnswer = 0f;
                GrownAttacks.Drop(hazards, HammerAnswer);
                GrownAttacks.Drop(hazards, WallOfDeath);
                return;
            }
            if (untilAnswer <= 0f) return;
            untilAnswer -= dt;
            BossAttackDefinition hammer = definition.FindAttack(ForgeHammer);
            if (untilAnswer <= 0f && hammer != null && CanAct) Shockwaves(hammer, answerX, HammerAnswer);
        }

        protected override void OnTelegraphStarted(BossAttackDefinition attack, float seconds)
        {
            if (attack.id != WallOfDeath) return;
            // They burn at both ends while he raises his horns, and run when he strikes.
            for (int side = -1; side <= 1; side += 2)
                Hazard(BossHazardKind.Wave, attack, attack.damage, new Vector2(side < 0 ? MinX - EdgeReach : MaxX + EdgeReach, FloorY + waveLow),
                    new Vector2(-side * wallSpeed, 0f), waveSize, seconds, 5f);
        }

        protected override void Play(string clip, float duration = 0f) => base.Play(GrownAttacks.Clip(animator, clip, WallOfDeath, Hellgate), duration);

        // ---------------------------------------------------------------- attacks


        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            moveFrom = Position;
            hitWall = false;
            VolleysFired = 0;
            if (hazards != null) { hazards.Ended -= OnHazardEnded; hazards.Ended += OnHazardEnded; }
            nextVolleyAt = 0f;
            fired = 0;
            aimed = false;
            landing = CommittedTarget;
            flameAt = Position.x;
            // Attacks made only of projectiles have no swing of their own to announce them.
            if (attack.windows.Count == 0 && attack.id != InfernalSolo)
                GameEvents.AttackActive?.Invoke(gameObject, attack.id, Position + new Vector2(Facing, 1.2f), Facing);
            switch (attack.id)
            {
                case Stampede: BeginChase(); break;
                case SpikeRiff: Spikes(attack); break;
                case SkullRiff: Fan(attack); break;
                case Brimstone: Meteors(attack); break;
            }
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case HornRush:
                    Advance(attack.moveSpeed * dt);
                    if (Act == InfernoAct && Mathf.Abs(Position.x - flameAt) >= rushFlameSpacing)
                    {
                        Flame(attack, flameAt);
                        flameAt = Position.x;
                    }
                    hitWall = Facing > 0 ? Position.x >= MaxX : Position.x <= MinX;
                    return hitWall;
                case Stampede: return TickChase(attack, dt);
                case PowerChord:
                    int waves = Act == InfernoAct ? 3 : 2;
                    if (fired < waves && time >= fired * waveInterval) SoundWave(attack, fired++ % 2 == 1);
                    return false;
                case Hellgate:
                    // The second set is only marked once the first erupts: whatever is unmarked is safe right now.
                    if (fired < 2 && time >= fired * pillarWarning) Pillars(attack, fired++);
                    return false;
                case StageDive:
                    TickDive(attack, time);
                    return false;
                case SteelTempest:
                    Advance(attack.moveSpeed * dt);
                    return false;
                case Apocalypse:
                    float land = attack.windows.Count > 0 ? attack.windows[0].start : attack.active;
                    var to = new Vector2(Mathf.Clamp(CommittedTarget.x, MinX, MaxX), FloorY);
                    Position = Arc(moveFrom, to, slamLeapHeight, land > 0f ? time / land : 1f);
                    return false;
                case InfernalSolo:
                    if (time >= nextVolleyAt && time <= attack.active - volleyTail)
                    {
                        nextVolleyAt += volleyInterval;
                        FireVolley(attack);
                    }
                    return false;
                default:
                    return false;
            }
        }

        private void Advance(float distance) =>
            Position = new Vector2(Mathf.Clamp(Position.x + Facing * distance, MinX, MaxX), Position.y);

        protected override void OnHitWindowOpened(BossAttackDefinition attack, int index)
        {
            if (attack.id == ForgeHammer)
            {
                float x = WorldPoint(attack.windows[index].offset).x;
                Shockwaves(attack, x);
                if (GrowthLevel < BossGrowth.Twist) return;
                answerX = Mathf.Clamp(x, MinX, MaxX);
                untilAnswer = answerDelay;
            }
            else if (attack.id == Apocalypse || attack.id == StageDive) Shockwaves(attack, Position.x);
        }

        protected override float ExtraRecovery(BossAttackDefinition attack) =>
            attack.id == HornRush && hitWall ? wallHitExtraRecovery : 0f;

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id != InfernalSolo && attack.id != Stampede) return false;
            BeginNextAct();
            return true;
        }

        protected override string AttackClip(BossAttackDefinition attack) =>
            attack.id == InfernalSolo ? "solo" : base.AttackClip(attack);

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == InfernalSolo || attack.id == Stampede;

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted()
        {
            moveFrom = Position;
            stageAsked = false;
            untilAnswer = 0f;
        }

        protected override bool TickTransition(float dt)
        {
            if (Act == SoloAct)
            {
                float t = (StateTime - StateDuration) / Mathf.Max(0.01f, stageLeapSeconds);
                Position = Arc(moveFrom, RaisedStage, stageLeapHeight, t);
                return t >= 1f;
            }
            if (!stageAsked)
            {
                // Down from the raised stage first, then the roar, then the fight moves on.
                float t = StateTime / Mathf.Max(0.01f, stageDropSeconds);
                float centerX = (MinX + MaxX) * 0.5f;
                if (Act == ChaseAct) Position = Arc(moveFrom, new Vector2(Mathf.MoveTowards(moveFrom.x, centerX, 3f), FloorY), 0.8f, t);
                else FallToFloor(dt);
                if (StateTime < StateDuration) return false;
                stageAsked = true;
                if (stages != null) stages.Enter(Act, this);
            }
            return stages == null || !stages.Busy;
        }

        protected override void OnActStarted()
        {
            switch (Act)
            {
                case SoloAct: BeginScripted(InfernalSolo); break;
                case ChaseAct:
                    if (chase != null) BeginScripted(Stampede);
                    else BeginNextAct();   // a scene without the hallway goes straight to the concert
                    break;
                case ConcertAct: EnterStagger(chaseOpeningStagger); break;   // he came through the wall head first
                default: base.OnActStarted(); break;
            }
        }

        private void BeginScripted(string attackId)
        {
            BossAttackDefinition attack = definition.FindAttack(attackId);
            if (attack != null) BeginTelegraph(attack);
            else BeginNextAct();
        }

        // ---------------------------------------------------------------- the chase

        private void BeginChase()
        {
            ranDistance = chase != null ? chase.Along(Position.x) : 0f;
            dropIndex = rollIndex = 0;
            pauseLeft = 0f;
            if (chase != null) Face(chase.direction);
        }

        /// <summary>Speed for a gap to the player: he closes in on the slow and hangs back a little from the fast.</summary>
        public float ChaseSpeed(float gap) => Mathf.Clamp(chaseSpeed + (gap - chaseComfortGap) * chaseSpeedPerUnit, chaseMinSpeed, chaseMaxSpeed);

        private bool TickChase(BossAttackDefinition attack, float dt)
        {
            if (chase == null) return true;
            if (!CanAct) return false;
            float ahead = chase.Along(TargetPosition.x);
            if (ahead >= chase.length) return true;

            pauseLeft -= dt;
            float half = definition.bodySize.x * 0.5f, speed = pauseLeft > 0f ? chasePauseSpeed : ChaseSpeed(ahead - ranDistance);
            ranDistance = Mathf.Min(ranDistance + speed * dt, Mathf.Max(ranDistance, ahead - 0.4f));
            Position = new Vector2(chase.WorldX(ranDistance), FloorY);
            chase.Tick(dt, ranDistance + half + 0.6f, gameObject);
            chase.PlaceBackstop(ranDistance - half - 0.6f);

            if (pauseLeft <= 0f)
            {
                trampled.Clear();
                // Tall on purpose: nobody jumps over an avalanche.
                // It reaches back to the wall behind him, so there is no safe spot at his heels.
                var center = new Vector2(Position.x + chase.direction * 0.05f, FloorY + 4f);
                HitOutcome outcome = BossHits.Strike(center, new Vector2(3.1f, 8f), MakeHit(attack, chaseDamage), Position - new Vector2(chase.direction * 100f, 0f), trampled);
                if (outcome == HitOutcome.Hit || outcome == HitOutcome.Guarded || outcome == HitOutcome.Parried) pauseLeft = chaseHitPause;
            }

            if (dropIndex < chase.skullDrops.Count && ahead >= chase.skullDrops[dropIndex])
            {
                dropIndex++;
                for (int i = 0; i < 2; i++)
                    Skull(attack, new Vector2(chase.WorldX(ahead + 6f + i * 3.2f), FloorY + rainHeight), Vector2.down * rainSpeed * 1.3f, 0.35f + i * 0.2f);
            }
            if (rollIndex < chase.skullRolls.Count && ahead >= chase.skullRolls[rollIndex])
            {
                rollIndex++;
                Skull(attack, new Vector2(chase.WorldX(ahead + 12.5f), FloorY + skullSize * 0.5f), new Vector2(-chase.direction * 4f, 0f), 0.4f);
            }
            return false;
        }

        // ---------------------------------------------------------------- concert attacks

        /// <summary>Spikes run along the floor towards the player; in the finale also behind him.</summary>
        private void Spikes(BossAttackDefinition attack)
        {
            for (int side = 1; side >= (Act == InfernoAct ? -1 : 1); side -= 2)
                for (int i = 0; i < spikeCount; i++)
                    Hazard(BossHazardKind.Spike, attack, spikeDamage, new Vector2(Position.x + side * Facing * (1.7f + i * spikeSpacing), FloorY + spikeSize.y * 0.5f),
                        Vector2.zero, spikeSize, spikeWarning + i * spikeStep, spikeLife);
        }

        private void SoundWave(BossAttackDefinition attack, bool high)
        {
            for (int side = -1; side <= 1; side += 2)
                Hazard(BossHazardKind.Wave, attack, waveDamage, new Vector2(Position.x + side * 1.2f, FloorY + (high ? waveHigh : waveLow)),
                    new Vector2(side * waveSpeed, 0f), waveSize, 0f, 4f);
        }

        /// <summary>Up and out of sight, then down on the marked spot.</summary>
        private void TickDive(BossAttackDefinition attack, float time)
        {
            float slam = attack.windows.Count > 0 ? attack.windows[0].start : attack.active;
            var top = new Vector2(landing.x, FloorY + diveHeight);
            if (time < diveLeapSeconds)
            {
                Position = Vector2.Lerp(moveFrom, new Vector2(moveFrom.x + Facing * 2f, FloorY + diveHeight), time / diveLeapSeconds);
                return;
            }
            if (!aimed && time >= diveAimAt)
            {
                aimed = true;
                landing = new Vector2(Mathf.Clamp(TargetPosition.x, MinX, MaxX), FloorY);
                GameEvents.BossTelegraph?.Invoke(gameObject, StageDiveLanding, slam - time);
            }
            float fall = (time - (slam - diveFallSeconds)) / Mathf.Max(0.01f, diveFallSeconds);
            Position = Vector2.Lerp(top, new Vector2(landing.x, FloorY), fall);
        }

        // ---------------------------------------------------------------- finale attacks

        /// <summary>Two sets of fire lanes, one after the other. The gaps of the first are the lanes of the second.</summary>
        private void Pillars(BossAttackDefinition attack, int set)
        {
            float width = MaxX - MinX + EdgeReach * 2f;
            int gaps = Mathf.Max(1, Mathf.RoundToInt(width / pillarSpacing));
            float step = width / gaps;
            for (int i = 0; i <= gaps - set; i++)
            {
                float x = MinX - EdgeReach + (i + set * 0.5f) * step;
                Hazard(BossHazardKind.Pillar, attack, pillarDamage, new Vector2(x, FloorY + pillarSize.y * 0.5f), Vector2.zero, pillarSize,
                    set == 0 ? pillarWarning : pillarInterval, pillarLife);
            }
        }

        /// <summary>One rock for where the player stands, the rest spread across the stage.</summary>
        private void Meteors(BossAttackDefinition attack)
        {
            var spots = new List<float>();
            for (float x = MinX - EdgeReach; x <= MaxX + EdgeReach; x += meteorSpacing) spots.Add(x);
            float aim = Mathf.Clamp(TargetPosition.x, MinX - EdgeReach, MaxX + EdgeReach);
            spots.RemoveAll(x => Mathf.Abs(x - aim) < meteorSpacing * 0.75f);
            for (int i = 0; i < meteorCount; i++)
            {
                float x = aim;
                if (i > 0)
                {
                    if (spots.Count == 0) return;
                    int pick = Rng.Next(spots.Count);
                    x = spots[pick];
                    spots.RemoveAt(pick);
                }
                Hazard(BossHazardKind.Meteor, attack, attack.damage, new Vector2(x, FloorY + meteorHeight), Vector2.down * meteorSpeed, meteorSize, meteorWarning + i * meteorStep, 4f);
            }
        }

        private void OnHazardEnded(BossHazard hazard)
        {
            // A rock that reached the floor leaves a fire; one that hit Funky or was cleared does not.
            if (hazard.Spec.Kind != BossHazardKind.Meteor || hazards.Clearing || !IsFighting || hazard.Position.y > FloorY + 0.5f) return;
            BossAttackDefinition attack = definition.FindAttack(Brimstone);
            if (attack != null) Flame(attack, hazard.Position.x);
        }

        private void Flame(BossAttackDefinition attack, float x) =>
            Hazard(BossHazardKind.Flame, attack, flameDamage, new Vector2(x, FloorY + flameSize.y * 0.5f), Vector2.zero, flameSize, 0.15f, flameLife);

        private void Hazard(BossHazardKind kind, BossAttackDefinition attack, float damage, Vector2 position, Vector2 velocity, Vector2 size, float warning, float life)
        {
            if (hazards == null || position.x < MinX - EdgeReach - 0.01f || position.x > MaxX + EdgeReach + 0.01f) return;
            DamageInfo hit = MakeHit(attack, damage);
            hit.FromStage = true;
            hit.AttackId = attack.id + "_" + kind.ToString().ToLowerInvariant();
            hit.Floors = BossBlows.Floors(hit.AttackId);
            hit.Heavy = false;
            hit.Knockback = Mathf.Min(hit.Knockback, 6f);
            hazards.Spawn(new BossHazardSpec { Kind = kind, Position = position, Velocity = velocity, Size = size, ArmDelay = warning, Life = life, Bounds = HazardBounds, Hit = hit });
        }

        // ---------------------------------------------------------------- hazards

        private void Shockwaves(BossAttackDefinition attack, float x, string blowId = null)
        {
            if (hazards == null) return;
            DamageInfo hit = MakeHit(attack, shockwaveDamage);
            hit.FromStage = true;
            hit.AttackId = blowId ?? attack.id + "_wave";
            hit.Heavy = false;
            for (int side = -1; side <= 1; side += 2)
                hazards.Spawn(new BossHazardSpec
                {
                    Kind = BossHazardKind.Shockwave,
                    Position = new Vector2(x, FloorY + shockwaveSize.y * 0.5f),
                    Velocity = new Vector2(side * shockwaveSpeed, 0f),
                    Size = shockwaveSize, ArmDelay = shockwaveWarning, Life = shockwaveLife, Bounds = HazardBounds, Hit = hit
                });
        }

        private void FireVolley(BossAttackDefinition solo)
        {
            int pattern = VolleysFired++ % 3;
            float warning = pattern == 0 ? rainWarning : pattern == 1 ? rollerWarning : fanWarning;
            GameEvents.BossTelegraph?.Invoke(gameObject, solo.id, warning);
            if (hazards == null) return;
            if (pattern == 0) Rain(solo);
            else if (pattern == 1) Rollers(solo);
            else Fan(solo);
        }

        /// <summary>A curtain of skulls with one safe gap a short run from where the player stands.</summary>
        private void Rain(BossAttackDefinition solo)
        {
            float left = MinX, width = MaxX - MinX;
            int columns = Mathf.Max(rainGapColumns + 1, Mathf.FloorToInt(width / rainSpacing) + 1);
            float step = width / (columns - 1);
            int playerColumn = Mathf.RoundToInt((TargetPosition.x - left) / step);
            int offset = (Rng.Next(2) == 0 ? -1 : 1) * Rng.Next(1, 4);
            int gap = Mathf.Clamp(playerColumn + offset, 0, columns - rainGapColumns);
            for (int i = 0; i < columns; i++)
                if (i < gap || i >= gap + rainGapColumns)
                    Skull(solo, new Vector2(left + i * step, FloorY + rainHeight), Vector2.down * rainSpeed, rainWarning);
        }

        /// <summary>Two skulls roll along the floor from the side farther from the player. Jump each one.</summary>
        private void Rollers(BossAttackDefinition solo)
        {
            bool fromLeft = TargetPosition.x > (MinX + MaxX) * 0.5f;
            var start = new Vector2(fromLeft ? MinX : MaxX, FloorY + skullSize * 0.5f);
            Vector2 velocity = (fromLeft ? Vector2.right : Vector2.left) * rollerSpeed;
            Skull(solo, start, velocity, rollerWarning);
            Skull(solo, start, velocity, rollerWarning + rollerSpacingSeconds);
        }

        /// <summary>A fan from the guitar, centered on where the player is now. Move into a gap.</summary>
        private void Fan(BossAttackDefinition solo)
        {
            Vector2 origin = Position + new Vector2(0f, 1.6f);
            Vector2 aim = TargetPosition + new Vector2(0f, 0.75f) - origin;
            float center = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
            for (int i = 0; i < fanCount; i++)
            {
                float angle = (center + (i - (fanCount - 1) * 0.5f) * fanStepDegrees) * Mathf.Deg2Rad;
                var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Skull(solo, origin + dir * 1.4f, dir * fanSpeed, fanWarning);
            }
        }

        private void Skull(BossAttackDefinition solo, Vector2 position, Vector2 velocity, float warning)
        {
            if (hazards == null) return;
            DamageInfo hit = MakeHit(solo, solo.damage);
            hit.FromStage = true;
            if (solo.id == Stampede) hit.Knockback = 0f; // never push a runner back towards the goat
            hazards.Spawn(new BossHazardSpec
            {
                Kind = BossHazardKind.Skull, Position = position, Velocity = velocity,
                Size = Vector2.one * skullSize, ArmDelay = warning, Life = 5f, Bounds = HazardBounds,
                Hit = hit
            });
        }

        private Rect HazardBounds => Rect.MinMaxRect(MinX - 1f, FloorY + 0.2f, MaxX + 1f, FloorY + 20f);
    }
}

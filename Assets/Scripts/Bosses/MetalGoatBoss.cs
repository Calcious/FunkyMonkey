using UnityEngine;

namespace FunkyMonkey
{
    /// <summary>
    /// Metal Goat. Act 1: deliberate duel. Act 2: Infernal Solo from the raised stage, out of reach.
    /// Act 3: the full set, faster, with short combos.
    /// </summary>
    public class MetalGoatBoss : BossController
    {
        public const string HornRush = "horn_rush", IronCleave = "iron_cleave", ForgeHammer = "forge_hammer",
            SteelTempest = "steel_tempest", Apocalypse = "apocalypse", InfernalSolo = "infernal_solo";

        [Header("Horn Rush")]
        public float wallHitExtraRecovery = 0.9f;

        [Header("Shockwaves")]
        public Vector2 shockwaveSize = new Vector2(0.9f, 0.8f);
        public float shockwaveSpeed = 8f;
        public float shockwaveDamage = 10f;
        public float shockwaveLife = 1.6f;
        [Tooltip("Visible but harmless this long, so stepping out of the marked zone is not punished at once.")]
        public float shockwaveWarning = 0.3f;

        [Header("Apocalypse")]
        public float slamLeapHeight = 4f;

        [Header("Infernal Solo")]
        public float stageLeapSeconds = 0.8f;
        public float stageLeapHeight = 2.5f;
        public float stageDropSeconds = 0.6f;
        public float soloStaggerSeconds = 3.5f;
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

        public int VolleysFired { get; private set; }

        // He plays out of reach, and only the end of the solo ends act 2.
        public override bool IsInvulnerable => base.IsInvulnerable || Act == 2;

        private Vector2 moveFrom;
        private bool hitWall;
        private float nextVolleyAt;

        // ---------------------------------------------------------------- attacks

        protected override void OnAttackStarted(BossAttackDefinition attack)
        {
            moveFrom = Position;
            hitWall = false;
            VolleysFired = 0;
            nextVolleyAt = 0f;
        }

        protected override bool OnAttackTick(BossAttackDefinition attack, float time, float dt)
        {
            switch (attack.id)
            {
                case HornRush:
                    Advance(attack.moveSpeed * dt);
                    hitWall = Facing > 0 ? Position.x >= MaxX : Position.x <= MinX;
                    return hitWall;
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
            if (attack.id == ForgeHammer) Shockwaves(attack, WorldPoint(attack.windows[index].offset).x);
            else if (attack.id == Apocalypse) Shockwaves(attack, Position.x);
        }

        protected override float ExtraRecovery(BossAttackDefinition attack) =>
            attack.id == HornRush && hitWall ? wallHitExtraRecovery : 0f;

        protected override bool OnAttackEnded(BossAttackDefinition attack)
        {
            if (attack.id != InfernalSolo) return false;
            BeginNextAct();
            return true;
        }

        protected override string AttackClip(BossAttackDefinition attack) =>
            attack.id == InfernalSolo ? "solo" : base.AttackClip(attack);

        protected override bool LoopsWhileActive(BossAttackDefinition attack) => attack.id == InfernalSolo;

        // ---------------------------------------------------------------- acts

        protected override void OnTransitionStarted() => moveFrom = Position;

        protected override bool TickTransition(float dt)
        {
            if (Act == 2)
            {
                float t = (StateTime - StateDuration) / Mathf.Max(0.01f, stageLeapSeconds);
                Position = Arc(moveFrom, RaisedStage, stageLeapHeight, t);
                return t >= 1f;
            }
            if (Act == 3)
            {
                float t = StateTime / Mathf.Max(0.01f, stageDropSeconds);
                float centerX = (MinX + MaxX) * 0.5f;
                var landing = new Vector2(Mathf.MoveTowards(moveFrom.x, centerX, 3f), FloorY);
                Position = Arc(moveFrom, landing, 0.8f, t);
                return t >= 1f;
            }
            return base.TickTransition(dt);
        }

        protected override void OnActStarted()
        {
            if (Act == 2)
            {
                BossAttackDefinition solo = definition.FindAttack(InfernalSolo);
                if (solo != null) BeginTelegraph(solo);
                else BeginNextAct();
            }
            else if (Act == 3) EnterStagger(soloStaggerSeconds);
            else base.OnActStarted();
        }

        // ---------------------------------------------------------------- hazards

        private void Shockwaves(BossAttackDefinition attack, float x)
        {
            if (hazards == null) return;
            DamageInfo hit = MakeHit(attack, shockwaveDamage);
            hit.AttackId = attack.id + "_wave";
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

        private void Skull(BossAttackDefinition solo, Vector2 position, Vector2 velocity, float warning) =>
            hazards.Spawn(new BossHazardSpec
            {
                Kind = BossHazardKind.Skull, Position = position, Velocity = velocity,
                Size = Vector2.one * skullSize, ArmDelay = warning, Life = 5f, Bounds = HazardBounds,
                Hit = MakeHit(solo, solo.damage)
            });

        private Rect HazardBounds => Rect.MinMaxRect(MinX - 1f, FloorY + 0.2f, MaxX + 1f, FloorY + 20f);
    }
}
